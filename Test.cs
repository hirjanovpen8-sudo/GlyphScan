using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using GlyphScan;
class Test {
    static void Check(bool ok,string name){if(!ok)throw new Exception(name);Console.WriteLine("OK: "+name);}
    static void Click(Studio s,string id){s.Get<Button>(id).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));}
    static void Paint(Grid root,string file,int width,int height){
        root.Measure(new Size(width,height));root.Arrange(new Rect(0,0,width,height));root.UpdateLayout();
        var bmp=new RenderTargetBitmap(width,height,96,96,PixelFormats.Pbgra32);
        bmp.Render(root);var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(bmp));using(var f=File.Create(file))png.Save(f);
    }
    [STAThread] static int Main(){
        try {
            var app=new Application();var s=new Studio();
            var demo=Studio.Demo();var r=Renderer.Convert(demo,168,0,1,CancellationToken.None);
            Check(r.W==168&&r.H==93&&r.Cells.Distinct().Count()>15,"embedded demo, grid and glyphs");
            s.SetLanguage(true);s.ShowResult(r,null);var root=s.Get<Grid>("Root");
            Check(s.Get<TextBlock>("TxtText").Text=="Сохранить в TXT" && s.ExportDialog(true).Filter.EndsWith("|*.txt"),"Russian TXT shortcut");
            Paint(root,"test-start.png",1150,800);
            Click(s,"Replay");s.Advance(4.55);
            var clip=(RectangleGeometry)s.Get<Image>("Art").Clip;
            Check(Math.Abs(clip.Rect.Height/s.Get<Grid>("Sheet").Height-.65)<.001 &&clip.Rect.Y==0,"65 percent revealed from top");
            Paint(root,"test-scan.png",1150,800);
            Click(s,"Play");double h=clip.Rect.Height;s.Advance(1);Check(clip.Rect.Height==h,"pause");
            Click(s,"Language");Check(s.Get<TextBlock>("TxtText").Text=="Save as TXT" && s.ExportDialog(true).DefaultExt.TrimStart('.')=="txt","English TXT shortcut");
            Check(clip.Rect.Height==h,"playback position retained");
            Click(s,"Play");s.Advance(3);Check(s.Get<Slider>("Seek").Value==10000 && s.Get<Grid>("Sheet").Children.Count==1,"completion, no overlay");
            Paint(root,"english.png",1150,800);Click(s,"Language");Paint(root,"russian.png",1150,800);
            Paint(root,"test-end.png",970,675);
            Click(s,"Replay");Check(clip.Rect.Height==0,"replay");
            s.Get<Slider>("Duration").Value=2;s.Advance(1);Check(s.Get<Slider>("Seek").Value==5000,"speed");
            s.Get<System.Windows.Controls.Primitives.ToggleButton>("Loop").IsChecked=true;s.Advance(1);s.Advance(1.5);Check(s.Get<Slider>("Seek").Value==0,"loop");
            r.Save("test.png",1,7,false,false);r.Save("test.html",2,7,false,false);r.Save("test.txt",3,7,false,true);
            var lines=File.ReadAllLines("test.txt");string html=File.ReadAllText("test.html");
            Check(lines.Length==r.H && lines.All(line=>line.Length==168) && string.Concat(lines)==new string(r.Cells),"TXT exact rows including spaces");
            Check(html.Contains("duration=7000")&&html.Contains("Click to replay")&&!html.Contains("beam")&&File.ReadAllBytes("test.png")[0]==137,"English HTML without beam and PNG");
            r.Save("ru.html",2,5,true,true);Check(File.ReadAllText("ru.html").Contains("Щелчок — повторить"),"Russian HTML");
            Click(s,"Full");Check(s.Get<Border>("Panel").Visibility==Visibility.Collapsed,"full screen");Click(s,"Full");
            foreach(int mode in new[]{1,2}){
                var gray=Renderer.Convert(File.ReadAllBytes("test-end.png"),90,mode,1.25,CancellationToken.None);
                Check(gray.W==90&&gray.H==35&&gray.Image.IsFrozen,"non-square PNG, palette "+mode);
            }
            var live=new Studio();var loop=new System.Windows.Threading.DispatcherFrame();
            var timer=new System.Windows.Threading.DispatcherTimer{Interval=TimeSpan.FromMilliseconds(40)};
            int tries=0;
            timer.Tick+=delegate{if(++tries>150 || live.Get<Image>("Art").Source!=null)loop.Continue=false;};
            timer.Start();live.Win.Dispatcher.BeginInvoke(new Action(()=>live.Start(new string[0])));
            System.Windows.Threading.Dispatcher.PushFrame(loop);timer.Stop();
            Check(live.Get<Image>("Art").Source!=null && live.Get<Button>("Save").IsEnabled && live.Get<Button>("SaveTxt").IsEnabled,"async startup and demo load");
            live.Win.Close();s.Win.Close();GC.KeepAlive(app);return 0;
        }catch(Exception ex){Console.WriteLine(ex);return 1;}
    }
}
