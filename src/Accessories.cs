using System;
using System.Windows;
using System.Windows.Media;
using System.Globalization;
using System.Collections.Generic;

sealed partial class Ink {
    bool Wearing(Wear item) {return (m.Gear & item)!=0;}
    void Shades() {
        Line(-123,-21,123,-21,"#2F2028",9);
        Stroke("M-24 -8 Q0 -29 24 -8","#402732",10);
        for(int side=-1;side<=1;side+=2) {
            At(side*63,-1,side*3,-side,1);
            string lens="M-51 -25 Q-48 -34 0 -33 Q47 -32 48 -20 C43 19 31 37 -3 36 Q-49 36 -51 -25Z";
            Shape(lens,"#203040/#33465E/#54878B",8,"#2C2028");
            Stroke(lens,"#95E3D2",2.1);
            Shape("M-42 -22 L-16 -25 L-35 9 Q-41 0 -42 -22","#7752CEED");
            Shape("M-7 -25 L3 -25 L-23 23 L-29 18Z","#65FCFFF1");
            O(-43,-20,3,3,"#FFCA70");End();
        }
        Star(93,-23,0.75,"#FFFAD4");
    }
    void Beret() {
        At(-35,-104,-14);
        Shape("M-83 15 Q-83 28 -66 29 Q6 14 66 33 Q86 30 85 14Z","#589DB0/#1F586D",4);
        Stroke("M-3 -37 Q-8 -56 7 -59",Cocoa,14);
        Stroke("M-3 -37 Q-8 -56 7 -59","#57A799",7);
        Shape("M-83 21 C-124 17 -106 -25 -58 -39 Q-6 -59 42 -39 C97 -22 110 21 78 23 Q0 0 -83 21Z","#7EDFC6/#43B8A8/#238886",4.4);
        Stroke("M-87 -4 Q-76 -22 -49 -27","#B9F8D8",6);
        Stroke("M-2 -42 Q28 -31 39 6","#47FBFFF3",3);
        At(-34,-8,-10);Print("#FFF6CE");End();
        End();
    }
    void Print(string color) {
        Shape("M-12 7 Q0 -13 12 7 Q17 18 5 15 L-5 15 Q-17 18 -12 7Z",color);
        O(0,-10,4.2,6,color);O(-12,-6,4.1,5.6,color);O(12,-6,4.1,5.6,color);
    }
    void Ribbon() {
        At(109,dog==Pup.Golden?-79:-92,19+m.Flick*7);
        for(int i=-1;i<=1;i+=2) {
            At(0,0,0,i,1);
            Shape("M3 1 Q19 3 40 38 L20 32 L13 44 Q0 26 3 1Z","#F87685/#CF3857",3.5);
            Shape("M3 0 Q58 -66 52 5 Q53 53 2 12Z","#FFB6AE/#FF6882/#DF3D67",4);
            Stroke("M11 4 Q26 1 35 -6","#B52E4F",3);
            O(39,-15,4,4,"#FFF6D7");O(42,14,4,4,"#FFF6D7");O(26,-5,3,3,"#FFF6D7");End();
        }
        O(0,4,15,16,"#FFF6B2/#FFAF37",3.6);O(-4,0,5,4,White);End();
    }
    void Scarf() {
        At(0,4);
        At(52,-2,-22+Math.Sin(m.Phase)*4);
        Shape("M-11 -2 Q-24 28 -14 67 L18 67 Q9 21 25 1Z","#F54A34/#B5332F",4);
        Line(-12,45,12,45,"#FFD688",8);
        for(int i=-1;i<=1;i++)Line(i*10+2,68,i*10+3,74,"#B5332F",4);
        End();
        Shape("M-98 -34 Q-114 -15 -93 4 Q-8 47 95 4 Q113 -14 97 -36 Q5 -3 -98 -34Z","#FF9D47/#ED5035/#AF3428",4);
        Stroke("M-94 -9 Q-5 31 94 -11","#FFCF74",6);
        O(70,-9,20,20,"#FF9E43/#D8432D",3);
        Stroke("M61 -18 L76 1","#FFE99E",5);
        End();
    }
    void Bone() {
        double t=m.ActionAge;
        if(m.Action!=Trick.Snack || t>1.67)return;
        double fly=1-Ease(t/0.54),bite=Ease((t-0.88)/0.45);
        double size=(1-bite)*(1+0.07*Math.Sin(t*24));
        if(size>0.01) {
            At(138*fly,56+73*fly-68*Math.Sin(fly*Math.PI),-4-50*fly+Math.Sin(t*22)*5,size,size);
            Shape("M-42 -13 C-50 -48 -88 -20 -68 0 C-89 22 -50 44 -42 13 H42 C50 44 89 22 68 0 C88 -20 50 -48 42 -13Z","#FFF8BF/#FFC768/#C57735",4);
            Line(-37,-7,36,-7,"#FFFFD4",3);
            At(0,0,0,0.54,0.54);Print("#B76932");End();
            O(-25,2,2.8,2.8,"#C17A36");O(25,2,2.8,2.8,"#C17A36");End();
        }
        double u=(t-1.01)/0.65;
        if(u>0 && u<1) {
            g.PushOpacity(1-u);
            for(int i=0;i<7;i++)O((i-3)*(13+12*u),54+71*u*u+16*Math.Sin(4*i),4,4,"#FFC557",1.5);
            End();
        }
    }
    static readonly Dictionary<string,DrawingGroup> notes=new Dictionary<string,DrawingGroup>();
    void Note(string message) {
        var font=new Typeface(new FontFamily("Microsoft YaHei UI"),FontStyles.Normal,FontWeights.Bold,FontStretches.Normal);
        var label=new FormattedText(message,CultureInfo.GetCultureInfo("zh-CN"),FlowDirection.LeftToRight,font,29,B(Cocoa),1);
        double w=label.Width+76;
        Box(-w/2,-26,w,60,27,"#44311A11");
        Box(-w/2,-30,w,59,27,"#FFFFF7/#FFF3CD",4);
        Shape("M-14 26 Q-13 39 -22 46 Q0 42 8 26","#FFF3CD");
        Stroke("M-14 29 Q-13 39 -22 46 Q0 42 8 29",Cocoa,4);
        At(-w/2+29,0,-12,0.71,0.71);Print("#EE8954");End();
        g.DrawText(label,new Point(13-label.Width/2,-label.Height/2-2));
    }
    void Talk() {
        if(m.Bubble==null || !m.Chat)return;
        double u=Ease(Math.Min(m.BubbleAge/0.20,(3.8-m.BubbleAge)/0.3));
        if(u<0.01)return;
        DrawingGroup note;
        if(!notes.TryGetValue(m.Bubble,out note)) {
            note=new DrawingGroup();
            using(var dc=note.Open())new Ink(dc,m).Note(m.Bubble);
            note.Freeze();notes.Add(m.Bubble,note);
        }
        g.PushOpacity(u);At(270,39+7*(1-u),0,0.87+0.13*u,0.87+0.13*u);
        g.DrawDrawing(note);End();End();
    }
}
