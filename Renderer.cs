using System;
using System.IO;
using System.Text;
using System.Globalization;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Media.Imaging;

namespace GlyphScan {
sealed class Result {
    public int W, H;
    public char[] Cells;
    public int[] Colors;
    public BitmapSource Image;
    public void Save(string path, int type, int seconds, bool repeat, bool russian) {
        using (var stream = new FileStream(path,FileMode.Create,FileAccess.Write)) {
            if(type==1) {
                var png=new PngBitmapEncoder();
                png.Frames.Add(BitmapFrame.Create(Image)); png.Save(stream); return;
            }
            using(var writer=new StreamWriter(stream,new UTF8Encoding(false))) {
                if(type==2) WriteHtml(writer,seconds,repeat,russian);
                else for(int y=0;y<H;y++) writer.WriteLine(new string(Cells,W*y,W));
            }
        }
    }
    void WriteHtml(TextWriter output,int seconds,bool repeat,bool russian) {
        output.Write("<!doctype html><html lang='"+(russian?"ru":"en")+"'><meta charset='utf-8'><meta name='viewport' content='width=device-width,initial-scale=1'><title>GlyphScan | ASCII</title>");
        output.Write(@"<style>*{margin:0}body{background:#07070c;overflow:hidden}main{overflow:hidden;position:absolute;left:50%;top:50%;transform:translate(-50%,-50%)}pre{font:bold 18px/18px Consolas,'Courier New',monospace;font-variant-ligatures:none;transform-origin:0 0;position:absolute;clip-path:inset(0 0 100% 0)}</style><main title='"+(russian?"Щелчок — повторить":"Click to replay")+"'><pre>");
        for(int y=0;y<H;y++) {
            int prev=-1;
            for(int x=0;x<W;x++) {
                int n=y*W+x;
                if(Cells[n]!=' ' && Colors[n]!=prev) {
                    if(prev!=-1) output.Write("</span>");
                    prev=Colors[n]; output.Write("<span style='color:#{0:X6}'>",prev);
                }
                output.Write(Cells[n]); // the fixed ramp contains no HTML delimiters
            }
            if(prev!=-1) output.Write("</span>");
            if(y!=H-1) output.Write('\n');
        }
        output.Write("</pre></main><script>const w="+W+",h="+H+",duration="+(seconds*1000)+",loop="+(repeat?1:0)+";");
        output.Write(@"const area=document.querySelector('main'),art=document.querySelector('pre');
function fit(){const s=Math.min(innerWidth/(w*10),innerHeight/(h*18)),x=w*10*s,y=h*18*s;area.style.width=x+'px';area.style.height=y+'px';art.style.transform=`scale(${x/art.offsetWidth},${y/art.offsetHeight})`}
let start,id;function tick(t){const p=Math.min(1,Math.max(0,(t-start)/duration));art.style.clipPath='inset(0 0 '+(100-100*p)+'% 0)';if(loop&&t-start>=duration+1400)start=t;if(loop||p<1)id=requestAnimationFrame(tick)}function run(){cancelAnimationFrame(id);start=performance.now();tick(start)}onresize=fit;onclick=run;fit();run();</script></html>");
    }
}
static class Renderer {
    const string Ramp="   ..:;!i/+xvznouaewmMWW8#@@";
    static readonly string[] Texture={"   ",".:.",":;!","i!i","/x+","vzxn","noua","aewm","mMW8","W8#M","@#@M"};
    const int CW=10,CH=18;
    static readonly Lazy<byte[][]> Atlas=new Lazy<byte[][]>(MakeAtlas);
    static byte[] ReadPixels(Bitmap bmp) {
        var data=bmp.LockBits(new Rectangle(0,0,bmp.Width,bmp.Height),ImageLockMode.ReadOnly,PixelFormat.Format32bppRgb);
        try {var pixels=new byte[data.Stride*data.Height];Marshal.Copy(data.Scan0,pixels,0,pixels.Length);return pixels;}
        finally {bmp.UnlockBits(data);}
    }
    static byte[][] MakeAtlas() {
        var map=new byte[128][];
        using(var tile=new Bitmap(CW,CH,PixelFormat.Format32bppRgb))
        using(var g=Graphics.FromImage(tile))
        using(var font=new Font("Consolas",18,FontStyle.Bold,GraphicsUnit.Pixel))
        using(var fmt=(StringFormat)StringFormat.GenericTypographic.Clone()) {
            fmt.Alignment=StringAlignment.Center;fmt.LineAlignment=StringAlignment.Center;
            g.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;
            foreach(char c in Ramp+"|-\\") {
                if(map[c]!=null) continue;
                g.Clear(Color.Black);g.DrawString(c.ToString(),font,Brushes.White,new PointF(5,9),fmt);
                byte[] raw=ReadPixels(tile),mask=new byte[CW*CH];
                for(int i=0;i<mask.Length;i++) mask[i]=(byte)(255*Math.Pow(raw[i*4]/255.0,.67));
                map[c]=mask;
            }
        }
        return map;
    }
    static int Clamp(double value){return (int)Math.Min(255,Math.Max(0,value+0.5));}
    static double Lum(byte[] p,int i){return p[i]*.114+p[i+1]*.587+p[i+2]*.299;}
    public static Result Convert(byte[] bytes,int width,int mode,double exposure,CancellationToken stop) {
        byte[] sample; int height;
        using(var stream=new MemoryStream(bytes,false))
        using(var src=Image.FromStream(stream,false,false)) {
            if((long)src.Width*src.Height>80000000) throw new InvalidDataException("Max: 80 MP");
            if(Array.IndexOf(src.PropertyIdList,274)>=0) {
                var orientation=src.GetPropertyItem(274).Value[0];
                int[] rotation={0,0,4,2,6,5,1,7,3};
                if(orientation>=2 && orientation<=8) src.RotateFlip((RotateFlipType)rotation[orientation]);
            }
            double ratio=(double)src.Height/src.Width*CW/CH;
            width=Math.Min(width,Math.Max(1,(int)(360/ratio)));
            height=Math.Max(1,(int)Math.Round(width*ratio));
            using(var mini=new Bitmap(width*2,height*2,PixelFormat.Format32bppRgb)) {
                using(var g=Graphics.FromImage(mini)) using(var attr=new ImageAttributes()) {
                    g.Clear(Color.FromArgb(7,7,12)); g.PixelOffsetMode=PixelOffsetMode.HighQuality;
                    g.InterpolationMode=InterpolationMode.HighQualityBicubic;attr.SetWrapMode(WrapMode.TileFlipXY);
                    g.DrawImage(src,new Rectangle(0,0,mini.Width,mini.Height),0,0,src.Width,src.Height,GraphicsUnit.Pixel,attr);
                }
                sample=ReadPixels(mini);
            }
        }
        stop.ThrowIfCancellationRequested();
        var art=new Result{W=width,H=height,Cells=new char[width*height],Colors=new int[width*height]};
        int stride=width*CW*4,step=width*8;
        byte[] image=new byte[stride*height*CH];
        var glyphs=Atlas.Value;
        for(int y=0;y<height;y++) {
            stop.ThrowIfCancellationRequested();
            for(int x=0;x<width;x++) {
                int offset=y*2*step+x*8,cell=y*width+x;
                double tl=Lum(sample,offset),tr=Lum(sample,offset+4),bl=Lum(sample,offset+step),br=Lum(sample,offset+step+4);
                double dx=(tr+br-tl-bl)*.5,dy=(bl+br-tl-tr)*.35;
                int rgb=0;
                for(int channel=2;channel>=0;channel--) {
                    int i=offset+channel;
                    int value=(sample[i]+sample[i+4]+sample[i+step]+sample[i+step+4]+2)/4;
                    rgb=rgb*256+Clamp(value*exposure);
                }
                int r=rgb>>16,g=(rgb>>8)&255,b=rgb&255;
                double light=.65*(.34*r+.48*g+.18*b)+.35*Math.Max(r,Math.Max(g,b));
                // Vary equal-density glyphs so flat regions don't turn into a striped grid.
                int hash=unchecked(x*73856093 ^ y*19349663);hash=(hash^(hash>>13))&0x7fffffff;
                string group=Texture[(int)Math.Round(light/255*10)];
                char symbol=group[hash%group.Length];
                if(dx*dx+dy*dy>576 && light<135) symbol="|/-\\"[((int)Math.Round(Math.Atan2(dy,dx)*4/Math.PI)+4)%4];
                if(light<24)symbol=' ';
                if(mode==1) {r=g=b=Clamp(light*1.22+18);}
                else if(mode==2) {r=Clamp(light*.45);g=Clamp(light*1.3+28);b=Clamp(light*.83+20);}
                else {r=Clamp(r*1.16+6);g=Clamp(g*1.09+5);b=Clamp(b*1.09+9);}
                art.Cells[cell]=symbol;art.Colors[cell]=(r<<16)+(g<<8)+b;
                byte[] mask=glyphs[symbol];
                for(int j=0;j<CH;j++) {
                    int pos=(y*CH+j)*stride+x*CW*4;
                    for(int i=0;i<CW;i++,pos+=4) {
                        int a=mask[j*CW+i];
                        image[pos]=(byte)(12+(b-12)*a/255);image[pos+1]=(byte)(7+(g-7)*a/255);image[pos+2]=(byte)(7+(r-7)*a/255);
                    }
                }
            }
        }
        var bmp=BitmapSource.Create(width*CW,height*CH,96,96,System.Windows.Media.PixelFormats.Bgr32,null,image,stride);
        bmp.Freeze();art.Image=bmp;return art;
    }
}
}
