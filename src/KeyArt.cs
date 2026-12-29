using System;
using System.Globalization;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Collections.Generic;

sealed partial class Ink {
    static readonly Typeface keyFont=new Typeface(new FontFamily("Segoe UI"),FontStyles.Normal,FontWeights.Bold,FontStretches.Normal);
    static readonly Dictionary<string,DrawingGroup> badges=new Dictionary<string,DrawingGroup>();
    static BitmapSource keyboard;

    void Letter(string text,double x,double y,double size,string color) {
        var label=new FormattedText(text,CultureInfo.InvariantCulture,FlowDirection.LeftToRight,keyFont,size,B(color),1.0);
        g.DrawText(label,new Point(x-label.Width/2,y-label.Height/2));
    }
    void Cap(KeyFace key,bool on) {
        double w=key.Width,x=key.X-w/2,y=key.Y-9;
        string fill=key.Name=="Enter"?"#FFCE8F/#FF945F":key.Accent?"#D7EED3/#99CEB8":"#FFFFF1/#FFDFB6";
        if(on) {
            Box(x-4,y-4,w+8,27,8,"#FFFFA1");
            fill="#FFF886/#FF923E";
        }
        Box(x,y+1,w,18,4,on?"#E66532":"#C09166",1.7);
        Box(x,y,w,16,4,fill,1.35);
        string legend=on && key.Name.Length<=1?key.Name:key.Legend;
        Letter(legend,key.X,y+7.4,legend.Length==1?14:Math.Min(12,w*1.52/legend.Length),on?"#922D12":"#553126");
    }
    void DrawBoard() {
        Shape("M57 392 Q59 378 74 378 L364 378 Q379 378 381 392 L403 475 L403 484 Q403 499 387 499 H51 Q35 499 35 484 L35 475Z","#A5D5B4/#689678",5);
        Shape("M58 392 Q60 379 74 379 H364 Q378 379 380 392 L401 474 Q404 489 386 489 H52 Q34 489 37 474Z","#92C2A8/#DAE7C7",2.4);
        foreach(var key in KeyFace.Board)Cap(key,false);
        Line(63,492,374,492,"#78FFF9CF",2.4);
    }
    void Board() {
        if(keyboard==null) {
            keyboard=Image(380,130,2,delegate(DrawingContext dc) {
                dc.PushTransform(new TranslateTransform(-29,-374));
                new Ink(dc,m).DrawBoard();dc.Pop();
            });
        }
        g.DrawImage(keyboard,new Rect(29,374,380,130));
        foreach(KeyPop pop in m.Pops)if(pop.Face!=null && pop.Age<0.28) {
            g.PushOpacity(Motion.Limit((0.28-pop.Age)/0.12,0,1));
            Cap(pop.Face,true);End();
        }
    }
    static double BadgeWidth(string name) {return name.Length==1?58:32+name.Length*16;}
    void Badge(string name) {
        double w=BadgeWidth(name);
        Box(-w/2+1,-20,w,53,14,"#382C150E");
        Box(-w/2,-26,w,55,14,"#FCAD56/#EF8447",4);
        Box(-w/2,-28,w,49,13,"#FFFDF3/#FFECC6",3.5);
        Line(-w/2+12,-21,w/2-12,-21,"#FFFFFFFF",3);
        Letter(name,0,-4,name.Length==1?38:26,Cocoa);
    }
    void FloatingKeys() {
        for(int i=m.Pops.Length-1;i>=0;i--) {
            KeyPop pop=m.Pops[i];
            if(pop.Face==null)continue;
            var key=pop.Face;
            double t=pop.Age/KeyPop.Duration;
            double y=key.Y-68-(key.Y-348)*(1-Math.Pow(1-t,2));
            double scale=0.77+0.23*Ease(t/0.13)+0.09*Math.Sin(Math.Min(t/0.28,1)*Math.PI);
            // Avoid stacking unreadable overlapping letters during fast typing.
            bool covered=false;
            for(int j=0;j<i;j++) {
                var other=m.Pops[j].Face;
                if(other!=null && Math.Abs(key.X-other.X)<(BadgeWidth(key.Name)+BadgeWidth(other.Name))*0.53)covered=true;
            }
            if(covered)continue;
            DrawingGroup badge;
            if(!badges.TryGetValue(key.Name,out badge)) {
                badge=new DrawingGroup();
                using(var dc=badge.Open())new Ink(dc,m).Badge(key.Name);
                badge.Freeze();badges.Add(key.Name,badge);
            }
            g.PushOpacity(1-Ease((t-0.57)/0.43));
            At(key.X,y,0,scale,scale);g.DrawDrawing(badge);End();End();
        }
    }
}
