using System;
using System.Windows;
using System.Windows.Media;

sealed partial class Ink {
    // The outline runs all the way from the shoulder around the toes.
    // The lighter sock is clipped to the coat so it never separates at the ankle.
    void SoftLeg(double sx,double sy,double x,double y,double bend,bool back,double radius,double scale=1,bool haunch=false) {
        At(x,y,0,scale,scale);
        double u=(sx-x)/scale,v=(sy-y)/scale,w=radius/scale;
        var shape=new StreamGeometry();
        using(var a=shape.Open()){
            a.BeginFigure(new Point(u-w,v),true,true);
            a.BezierTo(new Point(u-w,v-w),new Point(u+w,v-w),new Point(u+w,v),false,true);
            a.BezierTo(new Point(u+w+bend,v*0.60),new Point(23+bend*0.52,-40),new Point(29,-14),true,true);
            a.BezierTo(new Point(32-bend*0.26,-1),new Point(36,26),new Point(13,22),true,true);
            a.QuadraticBezierTo(new Point(1,29),new Point(-12,22),true,true);
            a.BezierTo(new Point(-36,26),new Point(-32-bend*0.26,-1),new Point(-29,-14),true,true);
            a.BezierTo(new Point(-23+bend*0.52,-40),new Point(u-w+bend,v*0.60),new Point(u-w,v),true,true);
        }
        shape.Freeze();
        string root=haunch?"#00"+b.Coat.Substring(1):b.Coat;
        g.DrawGeometry(B(root+"/"+b.Coat+"/"+b.Coat+"/"+b.Dark),null,shape);
        g.PushClip(shape);
        string fur=dog==Pup.Labrador || dog==Pup.Teddy?b.Chest+"/"+b.Coat:b.Chest+"/#EFCAA9";
        Shape("M-45 -19 Q-25 -40 -9 -32 L-12 -36 Q8 -34 13 -27 L14 -33 Q27 -32 45 -10 L45 31 L-45 31Z",fur);
        if(back)g.DrawGeometry(B("#254C2018"),null,shape);
        else Stroke("M-20 -12 Q-16 -19 -8 -18","#BFFFFFFF",4);
        End();
        g.DrawGeometry(null,P(Cocoa,4.4),shape);
        Stroke("M-12 22 Q-16 16 -12 10 M13 22 Q8 16 11 10",Cocoa,2.8);
        End();
    }
    void Tag(double x,double y,double angle,double scale) {
        At(x,y,angle,scale,scale);
        // The throat overlaps the inner shoulders and follows the base of the skull.
        Shape("M-62 -17 Q-59 15 -36 31 L-37 22 Q-26 45 -9 53 L-9 46 Q2 58 13 60 L12 53 Q35 42 40 24 L41 31 Q57 17 61 -15Z",b.Chest+"/#FFF1D4/#00E5B888");
        if(Wearing(Wear.Scarf))Scarf();
        else {
            Shape("M-92 -28 Q0 0 92 -28 L87 -3 Q0 30 -87 -3Z",b.Collar,4);
            O(0,14,6,7,"#FFD275",2.6);
            Star(0,30,1.02,"#FFF3B9/#FFB433");
        }
        End();
    }
    void Suspended() {
        double t=m.Held?0:m.DropAge;
        double down=Ease(t/0.22),home=Ease((t-0.54)/0.22);
        double floating=1-down,air=m.Elevation,impact=m.Impact;
        double sway=-m.Swing*0.58*floating,drift=(m.FeetLag-m.Swing*0.48)*floating;
        double extension=m.Stretch*floating;
        double breath=Math.Sin(m.Time*2.6)*1.7;
        O(271,490-18*home,151-air+80*home,12+6*home-air/9,"#332E1A15");
        At(270,506-air,0,1+impact*0.24,1-impact*0.68);
        At(0,-302,sway);At(-270,-204);
        At(4*(1-home),(7+extension*0.4)*(1-home),0,0.94+0.06*home,0.98+0.02*home);Tail();End();
        for(int side=-1;side<=1;side+=2) {
            double x=270+side*(82+40*down+25*impact)+drift*1.6;
            double y=478-8*down+extension*0.7-25*home;
            SoftLeg(270+side*66,388,x,y,side*15,true,37,1.04);
        }
        At(270,372+breath+extension*0.4,0,1+0.08*down,1.03+extension/155);
        Shape("M-102 -25 Q-92 -81 -40 -83 L40 -83 Q91 -80 101 -27 Q130 77 31 83 Q0 87 -31 83 Q-122 78 -102 -25Z",b.High+"/"+b.Coat+"/"+b.Dark,4.5);
        Shape("M-61 -58 Q-76 1 -53 41 L-53 31 Q-35 75 0 74 Q33 76 53 34 L53 45 Q72 11 63 -58Z",b.Chest+"/#EED0B0");
        End();
        Forepaws(floating,down,home,drift,extension,breath,impact);
        Tag(271+5*home,344+28*floating+extension*0.23+breath+4*home,0,0.94);
        double atDesk=Ease((home-0.75)*4);
        if(atDesk>0) {
            g.PushOpacity(atDesk);
            Chest();Paw(false,true);Paw(true,true);
            if(Wearing(Wear.Scarf)){At(276,348+m.HeadBob*0.32);Scarf();End();}
            End();
        }
        double tall=dog==Pup.Corgi?floating:0;
        double headY=228+breath+28*floating+impact*40+11*tall;
        headY+=(229+5*m.Y+m.HeadBob+3.7*Math.Sin(m.Time*2.35)+m.Beat*14-headY)*home;
        double tilt=b.Tilt*0.6-sway*0.43+home*(0.4*b.Tilt+5*m.X+Math.Sin(m.Time*1.3)*1.5+9*m.Roll+6*m.Joy);
        At(274+8*m.X*home,headY,tilt,1-0.06*tall,1-0.06*tall);
        Head();if(m.Headphones)Headset();End();
        if(home>0) {
            g.PushOpacity(home);Board();Mouse();End();
            g.PushClip(new RectangleGeometry(new Rect(0,370,540,140)));
            Forepaws(floating,down,home,drift,extension,breath,impact);
            End();
            if(atDesk>0) {
                g.PushOpacity(atDesk);
                for(int side=-1;side<=1;side+=2) {
                    double x=side<0?185:423+m.MouseX,y=side<0?363:377+m.MouseY;
                    At((270+side*58-x)*(1-home),(477-y)*(1-home));
                    Paw(side>0,false);End();
                }
                End();
            }
        }
        End();End();End();
        if(impact>0.02) {
            g.PushOpacity(Math.Min(1,impact*8));
            for(int sign=-1;sign<=1;sign+=2){
                Line(270+sign*156,477,270+sign*185,455,"#F5A450",6);
                Line(270+sign*167,488,270+sign*199,485,"#FFCB65",5);
            }
            End();
        }
    }
    void Forepaws(double floating,double down,double home,double drift,double extension,double breath,double impact) {
        for(int side=-1;side<=1;side+=2) {
            double x=270+side*(60-2*down+impact*44)+drift;
            double y=414+extension*0.53+breath+down*63+3*side*floating;
            double restX=side<0?185:423+m.MouseX;
            x+=(restX-x)*home;y+=((side<0?363:377+m.MouseY)-y)*home;
            SoftLeg(270+side*(75+11*home),336+breath-20*home,x,y,side*(13+impact*43),false,32,1.07+home*0.12);
        }
    }
}
