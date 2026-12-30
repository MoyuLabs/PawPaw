using System;
using System.Windows;

sealed partial class Ink {
    void Tennis(double angle) {
        O(0,0,34,34,"#FFF884/#C8E746/#6BA738",4);
        At(0,0,angle);
        Stroke("M-29 -14 Q0 -4 -17 26 M14 -28 Q-5 5 30 10","#FFFFDD",5);
        O(-11,-20,8,4,"#AFFFFFFF");End();
    }
    void Butterfly(double time) {
        double flap=0.32+0.68*Math.Pow(Math.Cos(time*12),2);
        for(int i=-1;i<=1;i+=2) {
            At(0,0,i*8,i*flap,1);
            Shape("M0 2 C9 -42 49 -54 48 -25 Q48 -5 29 1 C60 29 9 53 0 2Z","#89E3FF/#9480F7/#D270B9",4);
            O(31,-20,7,9,"#F6FDFF");O(21,16,5,5,"#FFEDAB");End();
        }
        Stroke("M0 -9 Q-4 -27 -13 -30 M0 -9 Q7 -25 15 -28",Cocoa,3);
        O(0,0,5,17,Cocoa);
    }
    void Dream() {
        double age=Math.Max(0,m.Idle-45),t=age%8;
        double alpha=Ease((t-1.1)/0.55)*Ease((6.6-t)/0.65)*Ease((m.Nap-0.90)*10);
        if(alpha<0.01)return;
        g.PushOpacity(alpha);At(92,73+5*Math.Sin(age*2));
        O(73,76,7,7,White,3);O(51,60,12,12,White,3);
        Shape("M-51 33 C-99 25 -84 -28 -58 -28 Q-48 -63 -12 -49 Q20 -74 42 -40 C87 -42 94 20 62 25 Q52 55 16 43 Q-22 67 -51 33Z","#FFFFFF/#FFF3D7",4);
        Wish which=Nature.Of(dog).Dream;
        if(((int)(age/8))%2==1)which=(Wish)(((int)which+1+(int)(age/16)%4)%5);
        if(which==Wish.Ball)Tennis(age*30);
        else if(which==Wish.Butterfly)Butterfly(age*0.4);
        else if(which==Wish.Heart)Heart(0,0,2.1);
        else if(which==Wish.Bone) {
            At(0,0,-20);
            Shape("M-28 -11 C-46 -38 -67 -13 -51 0 C-65 20 -39 31 -28 11 H28 C41 31 65 20 51 0 C65 -18 43 -32 28 -11Z","#FFFCBD/#FFBE58",4);End();
        } else {
            Shape("M-20 -4 L-39 8 C-55 3 -62 24 -46 24 Q-35 43 -25 21 L-4 9Z",White,4);
            Shape("M-23 4 C-19 -31 24 -46 39 -19 C61 15 7 31 -17 18Z","#FFDA75/#D96726",4);
            Stroke("M0 -12 Q9 -23 22 -19","#FFF6BD",5);
        }
        End();End();
    }
    public void PlayField() {
        var o=m.Trip;
        if(o==null || o.Clock<0 || o.Returning)return;
        double pet=(o.Position.X-o.Origin.X)/o.Scale;
        for(int i=0;i<o.MarkCount;i++){
            var p=o.Trail[i];
            double fade=Ease((1.35-p.Age)/0.9)*Ease((Math.Abs(p.X-pet-270)-179)/55);
            if(fade<0.01)continue;
            g.PushOpacity(0.7*fade);At(p.X,p.Y,90*p.Dir,1.02,1.02);
            At(0,0,0,1.22,1.22);Print("#FFFFE4");End();Print("#AC6742");End();End();
        }
        if(o.GameMode==Game.Walk)return;
        double t=o.Clock;
        var target=ToyPosition(o);
        if(o.GameMode==Game.Butterfly) {
            g.PushOpacity(Ease(t*5)*(1-Ease((t-2.3)/1.2)));
            At(target.X,target.Y,20*Math.Sin(t*4));
            Butterfly(t);End();End();return;
        }
        double x=target.X,h=target.Y;
        double hold=o.GrabAmount;
        var form=builds[dog];
        double tilt=(b.Tilt*0.55+1.8*Math.Sin(o.Steps)*(1-o.Turn))*Math.PI/180;
        double localY=10*m.Y+34+55*MuzzleScale;
        double mouthX=pet+270+o.Facing*(50+form.Front)*(1-o.Turn)
            +form.Zoom*(19*m.X*Math.Cos(tilt)-localY*Math.Sin(tilt));
        double mouthY=form.HeadY+4*Math.Cos(o.Steps*2)-31*o.Air
            +form.Zoom*(19*m.X*Math.Sin(tilt)+localY*Math.Cos(tilt));
        x+=(mouthX-x)*hold;h+=(mouthY-h)*hold;
        double opacity=Ease(t*9)*Ease((4.03-t)*9);
        g.PushOpacity(opacity);
        if(h>390)O(x,502,30,6,"#4C502E21");
        At(x,h);Tennis(o.Direction*(Motion.Limit(t/0.84,0,1)*540+t*8));End();End();
    }

    // All targets and head positions use the same unmirrored playfield.
    internal static Point ToyPosition(Outing o) {
        double t=o.Clock;
        int d=o.Direction;
        double start=d>0?0:o.Distance;
        if(o.GameMode==Game.Butterfly) {
            double leave=Ease((t-2.3)/1.2);
            // The butterfly leads, then loops over the ears before departing.
            double outbound=Ease(t/1.42),around=Ease((t-1.46)/0.82);
            double pos=start+270+d*(211+outbound*o.Distance-422*around-o.Distance*Ease((t-2.04)/1.3));
            double y=135+54*Math.Sin(5*t)+19*Math.Cos(9*t);
            y+=(51-y)*Math.Sin(around*Math.PI);
            y-=86*leave;
            return new Point(Motion.Limit(pos,56,o.Distance+484),Math.Max(54,y));
        }
        double u=Motion.Limit(t/0.84,0,1);
        double x=start+270+d*(111+(o.Distance+37)*u);
        double h=470-174*(1-u)-4*216*u*(1-u);
        if(t>0.84 && t<1.44) {
            double bounce=(t-0.84)/0.30;
            h-=Math.Abs(Math.Sin(bounce*Math.PI))*(65-30*bounce);
        }
        if(t>=3.65){x=start+270-d*145;h=470;}
        return new Point(x,h);
    }
    internal static Vector ToyLook(Outing o,Pup dog) {
        double t=o.Clock;
        if(t<0 || o.Returning)return new Vector();
        var head=builds[dog];
        var center=new Point((o.Position.X-o.Origin.X)/o.Scale+270+o.Facing*(50+head.Front)*(1-o.Turn),
            head.HeadY+4*Math.Cos(o.Steps*2)-31*o.Air);
        var delta=ToyPosition(o)-center;
        double focus=o.GameMode==Game.Fetch ? (1-o.GrabAmount)*Ease((4.03-t)*7) : 1-Ease((t-2.3)/1.2);
        // Rotation is already undone by the walking head for left-facing trips.
        double angle=(Breed.All[(int)dog].Tilt*0.55+1.8*Math.Sin(o.Steps)*(1-o.Turn))*Math.PI/180;
        double x=delta.X*Math.Cos(angle)+delta.Y*Math.Sin(angle);
        double y=delta.Y*Math.Cos(angle)-delta.X*Math.Sin(angle);
        return new Vector(Math.Tanh(x/115)*focus,Math.Tanh(y/100)*focus);
    }
}
