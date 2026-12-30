using System;
using System.Windows;
using System.Windows.Media;

// In the dog's forward coordinate system. One cycle is a full stride.
struct Footfall {
    public double X,Y,Lift;
    public bool Planted;
    public static Footfall At(double phase,bool front,bool far) {
        // The hind paw leaves first on each side. Two or three paws carry weight.
        const double stance=0.65;
        double t=phase/(2*Math.PI)+(front?0:0.35)+(far?0.5:0);
        t-=Math.Floor(t);
        double u=Motion.Limit((t-stance)/(1-stance),0,1);
        double reach=u*u*u*(10+u*(6*u-15));
        double lift=16*u*u*(1-u)*(1-u);
        return new Footfall {
            X=(front?344:189)-(far?29:0)+Outing.Cycle*(stance/2-t+reach),
            Y=(far?485:505)-(far?20:front?30:27)*lift,
            Lift=lift,Planted=t<=stance
        };
    }
}

sealed partial class Ink {
    // Dimensions in the 540 x 510 drawing space. Paws keep their ground
    // coordinates while the back, chest and neck follow the weight shift.
    sealed class Silhouette {
        public readonly double Front,Rear,Belly,Tuck,Back,HeadY,Zoom,Ruff;
        public Silhouette(double front,double rear,double belly,double tuck,double back,double headY,double zoom,double ruff) {
            Front=front;Rear=rear;Belly=belly;Tuck=tuck;Back=back;HeadY=headY;Zoom=zoom;Ruff=ruff;
        }
    }
    static readonly System.Collections.Generic.Dictionary<Pup,Silhouette> builds=
        new System.Collections.Generic.Dictionary<Pup,Silhouette> {
        {Pup.Corgi,      new Silhouette(21,34,449, 8, 13,251,0.92,1.03)},
        {Pup.Golden,     new Silhouette(19,25,433,16, -2,237,0.91,1.25)},
        {Pup.Samoyed,    new Silhouette(17,21,439,12,-10,240,0.94,1.39)},
        {Pup.Husky,      new Silhouette(17,22,428,22, -3,233,0.92,1.13)},
        {Pup.Shiba,      new Silhouette(15,17,436,14,  5,243,0.93,1.08)},
        {Pup.Collie,     new Silhouette(18,26,427,24,  1,235,0.91,1.31)},
        {Pup.Bichon,     new Silhouette(11,12,445, 6, -9,248,0.96,1.33)},
        {Pup.Teddy,      new Silhouette(13,15,435,15,  2,242,0.95,1.17)},
        {Pup.Labrador,   new Silhouette(20,24,434,14, -6,236,0.92,1.05)},
        {Pup.Pomeranian, new Silhouette(12,14,443, 9, -7,246,0.95,1.38)}
    };
    double ChestReach {get{return builds[dog].Front*(1-m.Trip.Turn);}}
    double HipReach {get{return builds[dog].Rear*(1-m.Trip.Turn);}}
    Footfall WalkingFoot(double phase,bool front,bool far) {
        var foot=Footfall.At(phase,front,far);
        foot.X+=front?ChestReach:-HipReach;
        return foot;
    }
    void Stroll(double phase) {
        var form=builds[dog];
        double fore=ChestReach,aft=HipReach;
        double turn=m.Trip.Turn;
        double bob=Math.Cos(phase*2)*4;
        if(turn<1){g.PushOpacity(1-turn);At(-aft-5,form.Back-20);RuffTail(1-turn,bob);End();End();}
        for(int i=0;i<2;i++) {
            var f=WalkingFoot(phase,i==0,true);
            double px=f.X+((i==0?351:186)-f.X)*turn,dx=(i==0?328+fore:199-aft)-px;
            At(px,f.Y-13*m.Trip.Air);
            var leg=new StreamGeometry();
            using(var z=leg.Open()){
                z.BeginFigure(new Point(dx-28,-106),true,true);
                z.LineTo(new Point(dx+28,-106),true,true);
                z.BezierTo(new Point(dx+26,-69),new Point(32,-48),new Point(32,-28),true,true);
                z.BezierTo(new Point(34,6),new Point(-34,9),new Point(-31,-26),true,true);
                z.BezierTo(new Point(-31,-53),new Point(dx-27,-72),new Point(dx-28,-106),true,true);
            }
            g.DrawGeometry(B(b.Dark+"/"+b.Coat+"/"+b.Chest),P(Cocoa,4),leg);
            g.DrawGeometry(B("#35401B10"),null,leg);
            Stroke("M10 -2 Q7 -8 10 -13 M-8 -2 Q-11 -8 -8 -13",Cocoa,2.8);End();
        }
        var l=WalkingFoot(phase,false,false);var r=WalkingFoot(phase,true,false);
        double x=l.X+(218-l.X)*turn,y=l.Y-10*m.Trip.Air;
        double X=r.X+(322-r.X)*turn,Y=r.Y-10*m.Trip.Air;
        double floor=form.Belly+bob,back=form.Back+bob;
        var body=new StreamGeometry();
        using(var c=body.Open()){
            c.BeginFigure(new Point(128-aft,386+bob),true,true);
            c.BezierTo(new Point(102-aft,253+back),new Point(221,331+back),new Point(298,261+back),true,true);
            c.BezierTo(new Point(353,238+back),new Point(410+fore,267+back),new Point(393+fore,382+bob),true,true);
            c.BezierTo(new Point(394+fore,415+bob),new Point(X+43,Y-67),new Point(X+35,Y-27),true,true);
            c.BezierTo(new Point(X+32,Y+8),new Point(X-29,Y+9),new Point(X-33,Y-18),true,true);
            double mid=(X+x)*0.5;
            double gap=Math.Min(0.24*(X-x-68),27);
            c.QuadraticBezierTo(new Point(X-36,floor+4),new Point(X-34-gap,floor+2),true,true);
            c.BezierTo(new Point(mid+gap*0.45,floor+4),new Point(mid-gap*0.45,floor-form.Tuck*Math.Min(1,gap/22)),new Point(x+34+gap,floor-4),true,true);
            c.BezierTo(new Point(x+30,floor),new Point(x+46,y-1),new Point(x+6,y-1),true,true);
            c.BezierTo(new Point(x-23,y+1),new Point(x-35,y-10),new Point(x-35,y-32),true,true);
            c.BezierTo(new Point(x-36,y-51),new Point(131-aft,420+bob),new Point(128-aft,386+bob),true,true);
        }
        body.Freeze();
        g.DrawGeometry(B(b.High+"/"+b.Coat+"/"+b.Coat+"/"+b.Dark),null,body);
        g.PushClip(body);
        for(int j=0;j<2;j++){
            At(j==0?x:X,j==0?y:Y);
            O(1,-4,53,39,b.Chest+"/"+(dog==Pup.Labrador || dog==Pup.Teddy?b.Coat:"#FFE5C3"));
            Stroke("M-7 -2 Q-11 -8 -7 -13 M13 -3 Q9 -8 12 -13",Cocoa,2.8);End();
        }
        At(252+fore,floor);
        Shape("M-62 -14 Q-5 -12 22 -56 L19 -46 Q54 -101 137 -105 Q143 -39 70 -26 Q55 6 -62 -14",b.Chest+"/#F3D4B3");End();End();
        g.DrawGeometry(null,P(Cocoa,5),body);
        double cx=320+fore-50*turn,cy=form.HeadY+bob;
        At(cx-16,cy+99,0,1,form.Ruff);
        Shape("M-91 -29 Q-89 31 -58 44 L-62 32 Q-46 62 -13 67 L-21 59 Q16 84 48 55 L43 65 Q89 37 78 -31Z",b.Chest+"/#FFDEA8");
        End();
        Tag(cx-18,cy+109,4,0.88);
        // Undo the body's mirror so the face, gaze and accessories stay consistent.
        double tilt=b.Tilt*0.55+1.8*Math.Sin(phase)*(1-turn);
        At(cx,cy,tilt*m.Trip.Facing,m.Trip.Facing*form.Zoom,form.Zoom);
        Head();
        if(m.Headphones)Headset();
        End();
    }
}
