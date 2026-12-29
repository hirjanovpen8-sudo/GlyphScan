using System;
using System.IO;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Microsoft.Win32;
[assembly: AssemblyTitle("GlyphScan")]
[assembly: AssemblyProduct("GlyphScan — ASCII Studio")]
[assembly: AssemblyVersion("1.1.0.0")]
[assembly: System.Runtime.CompilerServices.InternalsVisibleTo("Test")]

namespace GlyphScan {
sealed partial class Studio {
    public readonly Window Win;
    public T Get<T>(string name) where T:class {return (T)Win.FindName(name);}
    Button Btn(string name){return Get<Button>(name);}
    Slider Slide(string name){return Get<Slider>(name);}
    bool On(string name){return Get<ToggleButton>(name).IsChecked==true;}
    TextBlock Label(string name){return Get<TextBlock>(name);}
    static Stream Resource(string name){return Assembly.GetExecutingAssembly().GetManifestResourceStream(name);}
    public static byte[] Demo(){using(var input=Resource("demo.jpg"))using(var ms=new MemoryStream()){input.CopyTo(ms);return ms.ToArray();}}
    readonly RectangleGeometry clip=new RectangleGeometry();
    readonly DispatcherTimer debounce=new DispatcherTimer { Interval=TimeSpan.FromMilliseconds(160) };
    readonly Stopwatch clock=new Stopwatch();
    readonly Grid sheet,preview;
    readonly Image art;
    readonly Slider seek;
    bool syncing,playing,full,dragging,resume,closed,saving;
    WindowState previous;
    byte[] source;
    string filename;
    Result result;
    CancellationTokenSource pending;
    double progress,hold;
    public Studio(){
        using(var data=Resource("Main.xaml")) Win=(Window)XamlReader.Load(data);
        using(var icon=Resource("scan.ico")) {
            var frames=BitmapDecoder.Create(icon,BitmapCreateOptions.PreservePixelFormat,BitmapCacheOption.OnLoad).Frames;
            Get<Image>("Logo").Source=Win.Icon=frames[frames.Count-1];
        }
        Win.Width=Math.Min(Win.Width,SystemParameters.WorkArea.Width);Win.Height=Math.Min(Win.Height,SystemParameters.WorkArea.Height);
        sheet=Get<Grid>("Sheet");preview=Get<Grid>("Preview");art=Get<Image>("Art");seek=Slide("Seek");
        art.Clip=clip;
        Btn("CloseBtn").Click+=delegate{Win.Close();};
        Btn("Max").Click+=delegate{Win.WindowState=Win.WindowState==WindowState.Maximized?WindowState.Normal:WindowState.Maximized;};
        Btn("Min").Click+=delegate{Win.WindowState=WindowState.Minimized;};
        Win.StateChanged+=delegate{WindowChanged();};
        Btn("Open").Click+=delegate{Open();};Btn("Save").Click+=delegate{Save();};
        Btn("SaveTxt").Click+=delegate{Save(true);};
        Btn("Play").Click+=delegate{Toggle();};Btn("Replay").Click+=delegate{Restart();};
        Btn("Full").Click+=delegate{Fullscreen();};
        Btn("Reset").Click+=delegate{
            Slide("Cols").Value=168;Slide("Light").Value=100;Slide("Duration").Value=7;
            Get<RadioButton>("ColorMode").IsChecked=true;Get<ToggleButton>("Loop").IsChecked=false;
            Changed();
        };
        foreach(string name in new[]{"Cols","Light"})Slide(name).ValueChanged+=delegate{Changed();};
        foreach(string name in new[]{"ColorMode","Matrix","Mono"})Get<RadioButton>(name).Checked+=delegate{Changed();};
        Slide("Duration").ValueChanged+=delegate{Labels();};
        Get<ToggleButton>("Loop").Checked+=delegate{if(progress>=1)Restart();};
        preview.SizeChanged+=delegate{Fit();};
        preview.MouseLeftButtonDown+=delegate(object o,MouseButtonEventArgs e){if(e.ClickCount==2)Fullscreen();};
        seek.PreviewMouseLeftButtonDown+=delegate{dragging=true;resume=playing;SetPlaying(false);};
        Win.AddHandler(UIElement.PreviewMouseLeftButtonUpEvent,new MouseButtonEventHandler(delegate{EndDrag();}),true);
        Win.Deactivated+=delegate{EndDrag();};
        seek.ValueChanged+=delegate{if(syncing||result==null)return;progress=seek.Value/10000;hold=0;Draw();};
        Win.PreviewKeyDown+=Keys;
        Win.DragOver+=delegate(object o,DragEventArgs e){bool ok=e.Data.GetDataPresent(DataFormats.FileDrop);e.Effects=ok?DragDropEffects.Copy:DragDropEffects.None;Get<Border>("DropLayer").Visibility=ok?Visibility.Visible:Visibility.Collapsed;e.Handled=true;};
        Win.DragLeave+=delegate{Get<Border>("DropLayer").Visibility=Visibility.Collapsed;};
        Win.Drop+=delegate(object o,DragEventArgs e){Get<Border>("DropLayer").Visibility=Visibility.Collapsed;var files=e.Data.GetData(DataFormats.FileDrop) as string[];if(files!=null&&files.Length>0)LoadFile(files[0]);};
        debounce.Tick+=delegate{debounce.Stop();Generate(source,filename);};
        Win.Closed+=delegate{closed=true;debounce.Stop();SetPlaying(false);if(pending!=null)pending.Cancel();};
        Btn("Language").Click+=delegate{SetLanguage(!ru);};
        SetLanguage(System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName=="ru");Enable(false);
    }
    void EndDrag(){if(!dragging)return;dragging=false;SetPlaying(resume && progress<1);}
    void Labels(){Label("WidthText").Text=Slide("Cols").Value.ToString();Label("TimeText").Text=Slide("Duration").Value+T(" с"," s");Label("LightText").Text=Slide("Light").Value+" %";}
    void Changed(){Labels();if(source==null)return;debounce.Stop();debounce.Start();}
    void WindowChanged(){
        bool max=Win.WindowState==WindowState.Maximized;
        Get<Grid>("Root").Margin=new Thickness(max&&!full?7:0);
        Btn("Max").Content=max?"\uE923":"\uE922";
    }
    void Fullscreen(){
        if(!full){previous=Win.WindowState;Win.WindowState=WindowState.Normal;}
        full=!full;
        Grid root=Get<Grid>("Root");Border stage=Get<Border>("Stage");
        var layout=(Grid)stage.Parent;var inner=(Grid)stage.Child;
        foreach(string id in new[]{"Info","Controls","Panel"})Get<FrameworkElement>(id).Visibility=full?Visibility.Collapsed:Visibility.Visible;
        ((Border)root.Children[0]).Visibility=full?Visibility.Collapsed:Visibility.Visible;
        root.RowDefinitions[0].Height=new GridLength(full?0:64);
        inner.RowDefinitions[0].Height=new GridLength(full?0:46);inner.RowDefinitions[2].Height=new GridLength(full?0:64);
        layout.Margin=full?new Thickness(0):new Thickness(20,18,20,20);Grid.SetColumnSpan(stage,full?3:1);
        stage.BorderThickness=new Thickness(full?0:1);
        System.Windows.Shell.WindowChrome.GetWindowChrome(Win).CaptionHeight=full?0:48;
        Win.ResizeMode=full?ResizeMode.NoResize:ResizeMode.CanResize;
        Win.WindowState=full?WindowState.Maximized:previous;WindowChanged();
        if(full)Restart();
    }
    void Keys(object sender,KeyEventArgs e){
        if(Keyboard.Modifiers==ModifierKeys.Control){
            switch(e.Key){case Key.O:Open();break;case Key.S:Save();break;case Key.T:Save(true);break;case Key.V:Paste();break;default:return;}
        } else if(Keyboard.Modifiers==ModifierKeys.None){
            switch(e.Key){case Key.Space:if(!e.IsRepeat)Toggle();break;case Key.R:Restart();break;case Key.F11:if(!e.IsRepeat)Fullscreen();break;case Key.Escape:if(full)Fullscreen();break;default:return;}
        }else return;
        e.Handled=true;
    }
    void Error(string info,Exception ex){if(!closed)MessageBox.Show(Win,info+"\n\n"+ex.Message,"GlyphScan",MessageBoxButton.OK,MessageBoxImage.Warning);}
    void Open(){var dlg=new OpenFileDialog{Filter=T("Изображения","Images")+"|*.png;*.jpg;*.jpeg;*.bmp;*.gif;*.tif;*.tiff|"+T("Все файлы","All files")+"|*.*",Title=T("Выберите изображение","Choose an image")};if(dlg.ShowDialog(Win)==true)LoadFile(dlg.FileName);}
    public void LoadFile(string path){
        try{
            if(new FileInfo(path).Length>100*1024*1024)throw new InvalidDataException(T("Выберите файл размером до 100 МБ.","Select a file up to 100 MB."));
            Generate(File.ReadAllBytes(path),Path.GetFileName(path));
        }catch(Exception ex){Error(T("Не удалось открыть файл.","Could not open this file."),ex);}
    }
    void Paste(){
        try{
            if(Clipboard.ContainsFileDropList() && Clipboard.GetFileDropList().Count>0){LoadFile(Clipboard.GetFileDropList()[0]);return;}
            var bmp=Clipboard.GetImage();if(bmp==null)throw new InvalidDataException(T("Скопируйте изображение и повторите попытку.","Copy an image and try again."));
            using(var ms=new MemoryStream()){var encoder=new PngBitmapEncoder();encoder.Frames.Add(BitmapFrame.Create(bmp));encoder.Save(ms);Generate(ms.ToArray(),"Clipboard.png");}
        }catch(Exception ex){Error(T("Не удалось вставить изображение.","Could not paste the image."),ex);}
    }
    internal SaveFileDialog ExportDialog(bool textOnly){
        var txt=T("Текст ASCII","ASCII text")+"|*.txt";
        return new SaveFileDialog{
            Title=textOnly?T("Сохранить ASCII-арт в TXT","Save ASCII art as TXT"):T("Сохранить ASCII-арт","Save ASCII art"),
            FileName=Path.GetFileNameWithoutExtension(filename??"Itsuki")+"-ASCII",
            Filter=textOnly?txt:T("Картинка PNG|*.png|Анимация HTML|*.html|","PNG image|*.png|Animated HTML|*.html|")+txt,
            DefaultExt=textOnly?".txt":"",AddExtension=true
        };
    }
    async void Save(bool textOnly=false){
        if(result==null||saving||pending!=null||debounce.IsEnabled)return;
        var dlg=ExportDialog(textOnly);
        if(dlg.ShowDialog(Win)!=true)return;
        int type=textOnly?3:dlg.FilterIndex,time=(int)Slide("Duration").Value;string path=dlg.FileName;
        if(!path.EndsWith(new[]{"",".png",".html",".txt"}[type],StringComparison.OrdinalIgnoreCase)){MessageBox.Show(Win,T("Расширение файла должно совпадать с выбранным форматом.","The file extension must match the selected format."),"GlyphScan");return;}
        Result item=result;bool loop=On("Loop"),russian=ru;
        saving=true;Btn("SaveTxt").IsEnabled=Btn("Save").IsEnabled=false;
        try{await Task.Run(()=>item.Save(path,type,time,loop,russian));}
        catch(Exception ex){Error(T("Ошибка сохранения.","Could not save the file."),ex);}
        finally{saving=false;Btn("SaveTxt").IsEnabled=Btn("Save").IsEnabled=pending==null;}
    }
    void Enable(bool ready){Btn("Play").IsEnabled=Btn("Replay").IsEnabled=seek.IsEnabled=ready;Btn("SaveTxt").IsEnabled=Btn("Save").IsEnabled=ready&&!saving;}
    async void Generate(byte[] data,string name){
        debounce.Stop();if(pending!=null)pending.Cancel();
        var job=pending=new CancellationTokenSource();var token=job.Token;
        int cols=(int)Slide("Cols").Value,palette=On("Matrix")?2:On("Mono")?1:0;double light=Slide("Light").Value/100;
        SetPlaying(false);Enable(false);sheet.Visibility=Visibility.Hidden;Label("Busy").Visibility=Visibility.Visible;
        try{
            var next=await Task.Run(()=>Renderer.Convert(data,cols,palette,light,token),token);
            if(token.IsCancellationRequested||closed)return;
            source=data;filename=name;ShowResult(next,name);Restart();
        }catch(OperationCanceledException){}
        catch(Exception ex){if(!token.IsCancellationRequested)Error(T("Не удалось прочитать изображение. Попробуйте PNG или JPEG.","Could not read this image. Try PNG or JPEG."),ex);}
        finally{
            if(job==pending){pending=null;Enable(result!=null);sheet.Visibility=Visibility.Visible;Label("Busy").Visibility=Visibility.Collapsed;}
            job.Dispose();
        }
    }
    public void ShowResult(Result value,string name){
        result=value;art.Source=value.Image;
        filename=name;Label("FileLabel").Text=DisplayName();Label("GridSize").Text=value.W+" × "+value.H;
        sheet.Visibility=Visibility.Visible;Label("Busy").Visibility=Visibility.Collapsed;Enable(true);Fit();
    }
    void Fit(){
        if(result==null||preview.ActualWidth<=0||preview.ActualHeight<=0)return;
        double scale=Math.Min(preview.ActualWidth/result.Image.PixelWidth,preview.ActualHeight/result.Image.PixelHeight);
        sheet.Width=result.Image.PixelWidth*scale;sheet.Height=result.Image.PixelHeight*scale;
        Draw();
    }
    void Draw(){
        if(result==null||double.IsNaN(sheet.Height))return;
        double y=sheet.Height*progress;
        clip.Rect=new Rect(0,0,sheet.Width+1,y+(progress>=1?1:0));
        syncing=true;seek.Value=progress*10000;syncing=false;
        Label("Percent").Text=((int)(progress*100))+" %";
    }
    void SetPlaying(bool value){
        if(value==playing)return;
        playing=value;
        if(value){clock.Restart();CompositionTarget.Rendering+=Frame;}
        else{clock.Stop();CompositionTarget.Rendering-=Frame;}
        Btn("Play").Content=value?"\uE769":"\uE768";
    }
    void Restart(){if(result==null)return;progress=hold=0;clock.Restart();SetPlaying(true);Draw();}
    void Toggle(){if(result==null)return;if(progress>=1)Restart();else SetPlaying(!playing);}
    void Frame(object sender,EventArgs e){double dt=clock.Elapsed.TotalSeconds;clock.Restart();Advance(dt);}
    public void Advance(double dt){
        if(!playing)return;
        if(progress<1){progress=Math.Min(1,progress+dt/Slide("Duration").Value);Draw();}
        if(progress>=1){if(!On("Loop"))SetPlaying(false);else if((hold+=dt)>=1.4)Restart();}
    }
    public void Start(string[] args){if(args.Length>0)LoadFile(args[0]);else Generate(Demo(),null);}
    [STAThread] static void Main(string[] args){
        try{var app=new Application();var studio=new Studio();bool started=false;studio.Win.ContentRendered+=delegate{if(!started){started=true;studio.Start(args);}};app.Run(studio.Win);}
        catch(Exception ex){MessageBox.Show(ex.Message,"GlyphScan",MessageBoxButton.OK,MessageBoxImage.Error);}
    }
}
}
