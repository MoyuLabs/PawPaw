using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Collections.Generic;

sealed partial class Ink {
    void Tail() {
        bool big=dog==Pup.Golden || dog==Pup.Samoyed;
        double wag=Math.Sin(m.Phase)*Math.Min(18,7+13*m.Speed+15*m.Joy+8*m.MousePress)*(1-m.Nap);
        double size=dog==Pup.Corgi ? 0.76:dog==Pup.Shiba?0.9:1;
        At(169,398,4+wag,size,size);
        if(dog==Pup.Bichon || dog==Pup.Teddy || dog==Pup.Labrador || dog==Pup.Pomeranian) {
            SpecialTail();End();return;
        }
        string tail="M15 -12 Q-58 56 -113 -7 L-103 -6 Q-136 -25 -125 -71 L-118 -60 Q-120 -106 -60 -141 L-64 -124 L-53 -134 C-85 -52 -21 -100 15 -69Z";
        if(big)tail="M22 -13 Q-31 54 -102 2 L-93 1 Q-146 -15 -134 -78 Q-124 -48 -104 -48 Q-119 -91 -97 -117 L-91 -105 Q-69 -151 -20 -142 Q-49 -123 -38 -110 L-23 -122 C-43 -62 -13 -81 25 -76Z";
        if(dog==Pup.Shiba)tail="M26 -15 C-18 26 -139 25 -137 -71 Q-136 -129 -89 -136 L-94 -140 C2 -173 29 -88 -5 -57 Q-21 -45 -33 -40Z";
        Shape(tail,b.High+"/"+b.Coat+"/"+b.Dark,5);
        g.PushClip(Path(tail));
        if(dog!=Pup.Golden)Shape("M-145 -123 Q-153 -70 -114 -66 L-110 -80 Q-96 -65 -77 -74 L-84 -88 Q-25 -60 16 -119 L17 -175 L-175 -186Z",b.Chest);
        Shape("M-128 -35 Q-100 1 -27 -18 Q-95 17 -130 -20","#36A14C20");
        if(dog==Pup.Shiba) {
            Stroke("M-25 -96 Q-31 -118 -59 -112 C-119 -98 -88 -27 -36 -42 Q-4 -49 -5 -71 Q-12 -94 -36 -82",b.Dark,7);
            Stroke("M-74 -112 Q-111 -90 -91 -56",b.High,5);
        } else {
            Stroke("M-106 -39 Q-89 -21 -66 -25","#54FFF1B1",4);
            Shape("M-99 -80 Q-97 -46 -56 -41 L-69 -52 Q-86 -57 -99 -80","#3DFDF4B8");
        }
        End();End();
    }
    void Chest() {
        double breath=3*Math.Sin(m.Time*2.4);
        At(276,348+m.HeadBob*0.32+breath*0.5);
        Shape("M-140 64 Q-130 -52 -68 -68 L69 -64 Q125 -44 146 65 Q71 84 -140 64Z",b.Coat+"/"+b.Dark,5);
        Shape("M-92 28 Q-65 0 -58 -40 L68 -40 Q69 15 98 26 L91 23 L115 65 L-102 68Z",b.Chest+"/#F1C8AB");
        Shape("M-86 -32 Q0 10 86 -32 L74 -6 Q-4 27 -78 -5Z",b.Collar,4);
        At(1,12,Math.Sin(m.Phase*0.8)*7);
        O(0,1,7,8,"#FFC872",2.7);Star(0,18,1.15,"#FFEFA0/#FFB433");End();
        End();
    }
    void Mouse() {
        double x=456+m.MouseX,y=436+m.MouseY+m.MousePress*4;
        At(x,y,0,1,1-m.MousePress*0.08);
        O(1,8,43,36,"#5B846F",4);
        Shape("M-38 16 C-71 -54 13 -62 37 -11 C67 44 -22 50 -38 16Z","#EDF1D5/#BBD6BB/#8EB49B",4);
        if(m.MousePress>0.12) {
            g.PushOpacity(m.MousePress);
            Shape(m.RightButton?"M-11 -34 C19 -38 27 -21 37 -6 L0 2Z":"M-11 -34 Q-43 -30 -41 3 L0 4Z","#FFB563");End();
        }
        Line(-12,-35,0,0,"#467666",2);
        At(-4,-10,-23);Box(-4,-9,8,18,4,m.RollAge<0.24?"#FFB563":"#658773",2);
        Line(-2,-m.Roll*5,2,-m.Roll*5,"#FFFAE3",2);End();
        End();
    }
    double lickX,lickY;
    void Paw(bool right,bool sleeve) {
        double age=right?m.RightAge:m.LeftAge;
        double hit=Motion.Press(age),lift=Motion.Lift(age);
        double mix=right?m.MouseMix:0;
        KeyFace target=right?m.RightKey:m.LeftKey;
        double keyX=right?m.RightX:m.LeftX;
        double x=keyX*(1-mix)+(423+m.MouseX)*mix;
        double reach=(target==null?434:target.Y)-31;
        double y=(363+(reach-363)*hit-lift*12-2*Math.Sin(m.Time*3))*(1-mix)+(377+m.MouseY+m.MousePress*14)*mix;
        double sx=right ? 361:190,sy=350+m.HeadBob*0.35;
        double angle=right?6+mix*2:-8;
        double wave=m.Amount(Trick.Wave),stretch=m.Amount(Trick.Stretch);
        if(right && wave>0) {
            x+=(441+22*Math.Sin(m.ActionAge*11)-x)*wave;
            y+=(248-y)*wave;
            angle+=wave*(161+22*Math.Sin(m.ActionAge*11));
        }
        if(stretch>0) {
            x+=((right?446:102)-x)*stretch;
            y+=(255-y)*stretch;
            angle+=(right?129:-129)*stretch;
        }
        double lick=m.Amount(Trick.Lick);
        if(!right && lick>0) {
            x+=(lickX-x)*lick;
            y+=(lickY-y)*lick;
            angle-=lick*107;
        }
        if(m.Nap>0.01) {
            x+=((right?340:200)-x)*m.Nap;
            y+=(393-y)*m.Nap;
        }
        double settle=m.Dock;
        x+=((right?377:214)-x)*settle;
        y+=(477-y)*settle;
        angle+=((right?5:-5)-angle)*settle;
        if(sleeve) {
            // Two arcing edges join a fixed shoulder to the moving wrist.
            double dir=right?1:-1;
            var arm=new StreamGeometry();
            using(var a=arm.Open()) {
                a.BeginFigure(new Point(sx-dir*36,sy+9),true,true);
                a.BezierTo(new Point(sx-dir*58,sy-51),new Point(sx+dir*24,sy-57),
                    new Point(sx+dir*39,sy-26),true,true);
                a.QuadraticBezierTo(new Point(x+dir*42,Math.Min(y,sy)-22),new Point(x+dir*36,y+9),true,true);
                a.QuadraticBezierTo(new Point(x,y+45),new Point(x-dir*33,y+17),true,true);
                a.QuadraticBezierTo(new Point(sx-dir*43,sy+36),new Point(sx-dir*36,sy+9),true,true);
            }
            g.DrawGeometry(B(b.High+"/"+b.Coat+"/"+b.Dark),P(Cocoa,4.5),arm);
            return;
        }
        if(wave>0 && right || stretch>0) {
            Line(sx,sy,x,y,Cocoa,61);
            Line(sx,sy,x,y,b.Coat,53);
        }
        if(y>406 && mix<0.2 && settle<0.1) {
            Line(x,370,x,y-12,Cocoa,59);
            Line(x,370,x,y-12,b.Coat,52);
        }
        At(x,y,angle,(right?-1:1)*(1+0.2*settle),1-0.12*hit-0.13*settle);
        string fill=dog==Pup.Golden?"#FFE1A2/#F9C886/#D49051":b.Chest+"/#FFF1D8/#E2B998";
        if(dog==Pup.Labrador || dog==Pup.Teddy)fill=b.Chest+"/"+b.Coat+"/"+b.Dark;
        Shape("M-43 6 C-44 -41 -4 -45 18 -33 C44 -21 48 22 33 28 Q25 33 13 29 Q-1 43 -14 30 C-37 35 -41 19 -43 6Z",fill,4);
        if(right && wave>0.4 || stretch>0.4) {
            At(0,0,180,1.6,1.5);Print("#EF8A83");End();
        } else {
            Stroke("M-14 30 Q-22 22 -18 10",Cocoa,2.9);
            Stroke("M13 29 Q9 21 11 12",Cocoa,2.9);
        }
        Stroke("M-31 -11 Q-20 -28 -5 -27","#9FFFFFFB",5);End();
        if(hit>0.17 && mix<0.5) {
            g.PushOpacity(hit);
            for(int i=-1;i<=1;i++)Line(x+i*38,y-35+Math.Abs(i)*8,x+i*53,y-52+Math.Abs(i)*8,"#FFB744",6);
            End();
        }
    }
    void Headset() {
        Stroke("M-153 6 C-180 -183 157 -187 154 4",Dark,21);
        Stroke("M-153 6 C-180 -183 157 -187 154 4","#69CEC1",12);
        for(int sign=-1;sign<=1;sign+=2) {
            At(sign*151,10,sign*9);
            Box(-25,-42,50,84,19,Dark,4);
            Box(-17,-33,34,66,14,"#B8F8DA/#51B1B1",4);
            Star(0,0,0.67);End();
        }
    }
    void Effects() {
        if(m.LoveAge<1.28)for(int i=0;i<3;i++) {
            double u=m.LoveAge-i*0.14;
            if(u<0 || u>1)continue;
            g.PushOpacity(Math.Min(1,(1-u)*4));
            Heart(i==1?74+8*Math.Cos(5*u):463+30*(i-1)+7*Math.Sin(5*u),178-u*119,0.6+0.52*Math.Sin(u*3));End();
        }
        if(m.Nap>0.45)for(int i=0;i<3;i++) {
            double p=(m.Time*0.39+i/3.0)%1;
            At(411+67*p+16*m.Dock,191-128*p+65*m.Dock,-11,0.5+p,0.5+p);
            g.PushOpacity(Math.Sin(p*Math.PI)*m.Nap);
            Stroke("M-10 -9 L9 -9 L-9 10 L10 10",Cocoa,9);
            Stroke("M-10 -9 L9 -9 L-9 10 L10 10","#FFF5DC",4);End();End();
        }
        if(m.Speed>0.64) {
            At(66,193+5*Math.Sin(m.Phase));
            Shape("M0 -19 Q-23 13 -1 13 Q19 13 0 -19","#DFFFF6/#66D2EB",3);End();
        }
        if(m.MousePress>0.2) {
            g.PushOpacity(m.MousePress);
            Star(m.RightButton?498:411,347,0.81);End();
        }
        if(m.RollAge<0.45 || m.Switch>0.1) {
            Star(73,200+10*m.Roll,0.95);Star(474,175-10*m.Roll,0.71);
        }
        if(m.Headphones && m.Beat>0.08) {
            At(484,163-m.Beat*47,-12);O(0,0,9,6,"#FEAC51",2);
            Stroke("M7 0 L7 -29 L22 -24","#E77F57",5);End();
        }
    }
    static double Ease(double t) {
        t=Motion.Limit(t,0,1);
        return t*t*(3-2*t);
    }
    void Guest(double x,double scale,double angle,double jump) {
        At(x,396-jump*0.36,0,scale,scale);
        At(-274,-388);
        Chest();Paw(false,true);Paw(true,true);
        if(Wearing(Wear.Scarf)){At(276,348);Scarf();End();}
        At(274,231,angle);
        Head();End();
        Paw(false,false);Paw(true,false);End();End();
    }
    void Meet() {
        double t=m.Meeting;
        double enter=Ease(t/0.34),leave=Ease((t-0.63)/0.37);
        double bump=Math.Max(0,Math.Sin((t-0.34)/0.30*Math.PI));
        double left=274-124*enter+17*bump, right=394-120*leave-17*bump;
        double leftScale=(1-0.35*enter)*(1-leave),rightScale=enter*(0.65+0.35*leave);
        O(276,472,231,18,"#32211222");
        if(leftScale>0.01)new Ink(g,m.Previous).Guest(left,leftScale,11*enter,18*bump);
        if(rightScale>0.01)Guest(right,rightScale,-12+leave*(12+b.Tilt),18*bump);
        Board();Mouse();
        if(t>0.32 && t<0.9) {
            double u=(t-0.32)/0.58;
            Heart(273,201-93*u,1.27*Math.Sin(Math.PI*u));
        }
    }
    void CurledUp() {
        double breath=Math.Sin(m.Time*2.1);
        At(0,505,0,1,1+0.022*breath);
        Shape("M86 -4 C16 -65 88 -157 199 -153 Q274 -166 367 -118 Q446 -96 456 -40 Q464 -8 435 -3 Q266 6 86 -4Z",b.High+"/"+b.Coat+"/"+b.Dark,5);
        Shape("M163 -10 Q222 -77 330 -85 Q383 -89 429 -16 Q311 0 163 -10Z",b.Chest+"/#F4C7A1");
        At(0,-1,-1+1.4*Math.Sin(m.Time*1.8));
        string tail="M208 -12 C143 8 48 -2 29 -70 Q23 -94 36 -120 L43 -103 Q57 -126 86 -132 L80 -122 Q108 -125 118 -108 Q68 -90 113 -66 Q141 -52 182 -63 Q204 -55 208 -12Z";
        Shape(tail,b.High+"/"+b.Coat+"/"+b.Dark,4.5);
        g.PushClip(Path(tail));
        if(dog!=Pup.Golden && dog!=Pup.Labrador && dog!=Pup.Teddy)Shape("M13 -137 L119 -148 L130 -94 L118 -70 L90 -81 L89 -69 L68 -81 L71 -65 L46 -76 L42 -61 L2 -77Z",b.Chest);
        Stroke("M58 -42 Q83 -9 147 -15","#55FFF6DB",6);End();End();End();
    }
    public void Draw() {
        if(m.Previous!=null){Meet();FloatingKeys();return;}
        if(m.InMotion || m.Action>=Trick.Tumble) {
            if(m.Action==Trick.Cuddle)Cuddle();else Outdoors();
            Effects();FloatingKeys();Talk();TimerStamp();return;
        }
        double lick=m.Amount(Trick.Lick);
        double nod=m.Nap*61 + m.HeadBob+3.7*Math.Sin(m.Time*2.35)+m.Beat*14;
        nod+=lick*(17+6*Math.Sin(m.ActionAge*13))-10*m.Amount(Trick.Yawn)+7*m.Amount(Trick.Stretch);
        nod+=m.Amount(Trick.Snack)*6*Math.Sin(m.ActionAge*24);
        double tilt=b.Tilt+m.X*5+Math.Sin(m.Time*1.3)*1.5+9*m.Roll+m.Joy*6+m.Nap*5;
        tilt+=lick*13-6*m.Amount(Trick.Wink);
        double hop=22*Math.Sin(m.Switch*Math.PI)+m.Bounce*(dog==Pup.Corgi?24:43);
        if(dog==Pup.Corgi)tilt=Motion.Limit(tilt,-10,10);
        double t=m.Dock;
        if(lick>0) {
            double rad=tilt*Math.PI/180;
            double mx=19*m.X,my=10*m.Y+2+72*MuzzleScale;
            lickX=274+8*m.X-16*lick+mx*Math.Cos(rad)-my*Math.Sin(rad);
            lickY=229+nod+5*m.Y+mx*Math.Sin(rad)+my*Math.Cos(rad)+43;
        }
        At(0,0,0,1,1);
        O(276-20*t,472+30*t,231,18-10*t,"#32211222");
        At(0,-hop*0.45);
        if(t<1) {
            if(t>0){g.PushOpacity(1-t);At(0,t*72);}
            Tail();Chest();
            if(t>0)End();
            Paw(false,true);Paw(true,true);
            if(t>0)End();
        }
        if(t>0) {g.PushOpacity(t);CurledUp();End();}
        if(Wearing(Wear.Scarf)){At(276+12*t,348+m.HeadBob*0.32+97*t);Scarf();End();}
        tilt+=(3*Math.Sin(m.Time*0.83)-tilt)*t;
        At(274+8*m.X-16*lick+22*t,229+nod+5*m.Y-hop*0.25+t*78,tilt,1+0.03*t,1-0.09*t);
        Head();if(m.Headphones)Headset();End();
        End();
        if(t==0){Board();Mouse();}
        else if(t<0.85) {
            g.PushOpacity(1-t/0.85);At(0,t*87);
            Board();Mouse();End();End();
        }
        At(0,-hop*0.75);Paw(false,false);Paw(true,false);End();
        if(m.Nap>0.9 && m.Dreams)Dream();
        Effects();FloatingKeys();Talk();TimerStamp();
        End();
    }
}
