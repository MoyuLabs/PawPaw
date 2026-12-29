using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Collections.Generic;

sealed partial class Ink {
    const string Cocoa="#48271F",Dark="#301C1C",White="#FFFDF5";
    readonly DrawingContext g;
    readonly Motion m;
    readonly Breed b;
    readonly Pup dog;
    public Ink(DrawingContext dc,Motion motion) {g=dc;m=motion;dog=m.Dog;b=Breed.All[(int)dog];}
    static Dictionary<string,Geometry> paths=new Dictionary<string,Geometry>();
    static Dictionary<string,Brush> brushes=new Dictionary<string,Brush>();
    static Dictionary<string,Dictionary<double,Pen>> pens=new Dictionary<string,Dictionary<double,Pen>>();
    public static Brush B(string c) {
        if(c==null)return null;
        Brush brush;
        if(!brushes.TryGetValue(c,out brush)){
            var parts=c.Split('/');
            if(parts.Length==1)brush=new SolidColorBrush((Color)ColorConverter.ConvertFromString(c));
            else {
                var grad=new LinearGradientBrush {StartPoint=new Point(0.32,0),EndPoint=new Point(0.65,1)};
                for(int j=0;j<parts.Length;j++)grad.GradientStops.Add(new GradientStop((Color)ColorConverter.ConvertFromString(parts[j]),(double)j/(parts.Length-1)));
                brush=grad;
            }
            brush.Freeze();brushes.Add(c,brush);
        }
        return brush;
    }
    static Pen P(string c,double thickness) {
        if(thickness<=0 || c==null)return null;
        Dictionary<double,Pen> widths;
        if(!pens.TryGetValue(c,out widths))pens[c]=widths=new Dictionary<double,Pen>();
        Pen p;
        if(!widths.TryGetValue(thickness,out p)) {
            p=new Pen(B(c),thickness){LineJoin=PenLineJoin.Round,StartLineCap=PenLineCap.Round,EndLineCap=PenLineCap.Round};
            p.Freeze();widths[thickness]=p;
        }
        return p;
    }
    static Geometry Path(string s) {
        Geometry path;
        if(!paths.TryGetValue(s,out path)) {path=Geometry.Parse(s);path.Freeze();paths.Add(s,path);}
        return path;
    }
    void Shape(string d,string color,double stroke=0,string line=Cocoa) {g.DrawGeometry(B(color),P(line,stroke),Path(d));}
    void Stroke(string d,string line=Cocoa,double stroke=3) {Shape(d,null,stroke,line);}
    void O(double x,double y,double rx,double ry,string c,double w=0,string edge=Cocoa) {
        g.DrawEllipse(B(c),P(edge,w),new Point(x,y),rx,ry);
    }
    void Box(double x,double y,double w,double h,double radius,string c,double edge=0) {
        g.DrawRoundedRectangle(B(c),P(Cocoa,edge),new Rect(x,y,w,h),radius,radius);
    }
    void Line(double x,double y,double x2,double y2,string c,double w) {g.DrawLine(P(c,w),new Point(x,y),new Point(x2,y2));}
    void At(double x,double y,double degrees=0,double sx=1,double sy=1) {
        var mat=Matrix.Identity;mat.Scale(sx,sy);mat.Rotate(degrees);mat.Translate(x,y);
        g.PushTransform(new MatrixTransform(mat));
    }
    void End(){g.Pop();}
    void Star(double x,double y,double size,string color="#FFCE55") {
        At(x,y,0,size,size);
        Shape("M0 -17 Q3 -17 5 -8 L8 -5 Q17 -3 17 0 Q17 3 8 5 L5 8 Q3 17 0 17 Q-3 17 -5 8 L-8 5 Q-17 3 -17 0 Q-17 -3 -8 -5 L-5 -8 Q-3 -17 0 -17 Z",color,2.4);
        Stroke("M-8 -1 Q-2 -2 0 -9",White,2.5);End();
    }
    void Heart(double x,double y,double size) {
        At(x,y,12*Math.Sin(m.Time*2+x),size,size);
        Shape("M0 16 C-7 10 -24 0 -16 -12 Q-8 -21 0 -10 Q9 -21 16 -12 C24 0 7 10 0 16Z","#FF9693/#FF5272",2.8,"#8B3243");
        O(-10,-8,3.3,2.5,White);End();
    }
    public static BitmapSource Image(int w,int h,double zoom,Action<DrawingContext> draw) {
        var visual=new DrawingVisual();
        using(var dc=visual.RenderOpen())draw(dc);
        var result=new RenderTargetBitmap((int)(w*zoom),(int)(h*zoom),96*zoom,96*zoom,PixelFormats.Pbgra32);
        result.Render(visual);result.Freeze();return result;
    }
}
