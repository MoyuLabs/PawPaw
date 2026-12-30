using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using Forms=System.Windows.Forms;

// An outing never changes the user's chosen desk position.
sealed partial class Outing {
    public readonly Point Home;
    public Point Position;
    public readonly bool Chase;
    readonly Rect limits;
    readonly double w,h;
    readonly Point edge,turn;
    double age,backAge=-1;
    Point backFrom;
    public bool Finished,Requested;
    public double Speed,Steps,Air,Turn;
    public const double Cycle=132;
    const double Approach=0.40,PassTime=1.78,TurnTime=0.22;
    readonly int outbound;
    public int Facing;
    public static Point Clamp(Point p,Rect area,double width,double height) {
        return new Point(Math.Max(area.Left,Math.Min(area.Right-width,p.X)),
                         Math.Max(area.Top,Math.Min(area.Bottom-height,p.Y)));
    }
    public Outing(Point home,Rect area,double width,double height,bool chase,int preference) {
        Home=Position=home;limits=area;w=width;h=height;Chase=chase;
        edge=Clamp(new Point(home.X,area.Bottom-h),area,w,h);
        double reach=Math.Min(3.4*Cycle*w/540,area.Width*0.31);
        Facing=preference;
        if(edge.X+reach>area.Right-w)Facing=-1;
        if(edge.X-reach<area.Left)Facing=1;
        outbound=Facing;
        turn=Clamp(new Point(edge.X+reach*Facing,edge.Y),area,w,h);
    }
    static double Ease(double x){x=Motion.Limit(x,0,1);return x*x*(3-2*x);}
    // Short ramps at either end, constant speed through the middle of a pass.
    static double WalkDistance(double u) {
        const double ramp=0.10;
        if(u>0.5)return 1-WalkDistance(1-u);
        return (u<ramp?u*u/(2*ramp):u-ramp/2)/(1-ramp);
    }
    public void Recall() {
        if(backAge>=0)return;
        backAge=0;backFrom=Position;
    }
    public void Advance(double dt,Point pointer,bool hold) {
        if(hold){Speed=0;return;}
        var old=Position;
        dt*=Tempo;
        age+=dt;Air=Turn=0;
        if(backAge<0 && GameMode!=Game.Walk)Pursue();
        else if(backAge<0 && Chase) {
            if(age>1.9 || !limits.Contains(pointer))Recall();
            else {
                // Follow behind the pointer, leaving room to click.
                double dx=pointer.X-Position.X-w/2;
                if(Math.Abs(dx)>w*0.55)Facing=dx>0?1:-1;
                double x=pointer.X-w/2-Facing*(w/2+26);
                double y=pointer.Y+28;
                if(y+h>limits.Bottom)y=pointer.Y-h-28;
                var delta=Clamp(new Point(x,y),limits,w,h)-Position;
                double travel=Math.Min(dt*850,delta.Length*(1-Math.Exp(-dt*5)));
                if(Math.Abs(delta.X)>0.001)
                    travel=Math.Min(travel,dt*w*Cycle*3/540*delta.Length/Math.Abs(delta.X));
                if(delta.Length>0)Position+=delta*(travel/delta.Length);
                Air=0.35*Math.Abs(Math.Sin(age*11));
            }
        } else if(backAge<0) {
            double t=age-Approach;
            if(t<0) {
                Position=Home+(edge-Home)*Ease(age/Approach);
                Air=Math.Sin(age/Approach*Math.PI);
            } else if(t<PassTime) {
                Position=edge+(turn-edge)*WalkDistance(t/PassTime);
            } else if(t<PassTime+TurnTime) {
                Position=turn;
                double u=(t-PassTime)/TurnTime;
                Facing=u<0.5?outbound:-outbound;
                Turn=1-Math.Abs(Math.Cos(Math.PI*u));
                Air=0.84*Math.Sin(Math.PI*u);
            } else if(t<2*PassTime+TurnTime) {
                Position=turn+(edge-turn)*WalkDistance((t-PassTime-TurnTime)/PassTime);
            } else {Position=edge;Recall();}
        }
        if(backAge>=0) {
            backAge+=dt;
            double u=backAge/(Chase?0.48:0.28);
            Position=backFrom+(Home-backFrom)*Ease(u);
            Air=Math.Sin(Math.Min(1,u)*Math.PI);
            if(u>=1){Position=Home;Finished=true;}
        }
        var deltaX=Position.X-old.X;
        if(Math.Abs(deltaX)>0.0001)Facing=deltaX>0?1:-1;
        double distance=(Position-old).Length;
        Speed=Motion.Limit(distance/Math.Max(0.01,dt)/Math.Max(1,w),0,1);
        // The return hop has no ground contacts. Do not run the legs in mid-air.
        if(backAge<0)Steps+=Math.Abs(deltaX)*2*Math.PI*540/(w*Cycle);
    }
}

sealed partial class Motion {
    public Outing Trip;
    public bool Held;
    public double DropAge=9,Swing,FeetLag,Stretch;
    double swingVelocity,lagVelocity;
    // Both pairs follow the same suspension point. The feet trail the shoulders
    // slightly. Small integration steps also keep power-saving mode stable.
    void CarryStep(double dt,double dx,double dy) {
        if(!Held)DropAge+=dt;
        double seconds=Math.Max(0.008,dt);
        double goal=Held?Limit(-dx/seconds*0.014,-13,13):0;
        double pull=Held?Limit(-dy/seconds*0.012,-9,9):0;
        Stretch=Follow(Stretch,pull,14,dt);
        int count=Math.Max(1,(int)Math.Ceiling(dt*120));
        double h=dt/count;
        for(int i=0;i<count;i++) {
            swingVelocity+=((goal-Swing)*225-swingVelocity*21)*h;
            Swing+=swingVelocity*h;
            lagVelocity+=((Swing-FeetLag)*310-lagVelocity*23)*h;
            FeetLag+=lagVelocity*h;
        }
    }
    public bool InMotion {get{return Trip!=null || Held || DropAge<0.76;}}
    public bool Busy {get{return sinceKey<0.8 || ClickAge<0.4 || RollAge<0.4 || LoveAge<1.3;}}
    public void LiftPet() {
        Trip=null;Previous=null;ClearKeys();Rest();
        Idle=Nap=Switch=Swing=0;Held=true;DropAge=9;
        FeetLag=lagVelocity=swingVelocity=Stretch=0;
    }
    public void Land() {Held=false;DropAge=0;Idle=0;}
    public double Elevation {
        get {
            if(Held)return 61;
            if(DropAge<0.22)return 61*(1-Math.Pow(DropAge/0.22,2));
            double t=(DropAge-0.22)/0.32;
            return t>=1?0:4*21*t*(1-t);
        }
    }
    public double Impact {get{return DropAge>0.73?0:Math.Max(0,1-Math.Abs(DropAge-0.22)/0.085)*0.16+
        Math.Max(0,1-Math.Abs(DropAge-0.54)/0.075)*0.065;}}
}

sealed partial class PetWindow {
    Point grabOrigin;
    int walkSlot,travelDir=1;
    double chaseReady=2,delayWalk;
    Point returnOnCancel;
    bool carrying;
    void MoveWindow(Point p) {
        if(Left!=p.X)Left=p.X;
        if(Top!=p.Y)Top=p.Y;
    }
    Point ScreenDips(System.Drawing.Point point) {
        return HwndSource.FromHwnd(handle).CompositionTarget.TransformFromDevice.Transform(new Point(point.X,point.Y));
    }
    void FinishOuting() {
        ClearField();
        if(pose.Trip!=null)MoveWindow(pose.Trip.Home);
        pose.Trip=null;pose.DropAge=9;pose.Held=false;
    }
    void ToggleRoaming(){
        StandUp();prefs.Roam=!prefs.Roam;walkSlot=0;
        Save();scene.InvalidateVisual();
    }
    void StartWalk(bool chase,Game game=Game.Walk) {
        if(!IsVisible || paused || drag.HasValue || pose.Trip!=null)return;
        if(!prefs.Roam && game==Game.Walk)return;
        var trip=new Outing(new Point(Left,Top),MonitorWorkArea(),Width,Height,chase,travelDir);
        trip.GameMode=game;
        trip.Tempo=chase?1:Nature.Of(pose.Dog).Tempo;
        travelDir=-trip.Facing;pose.Trip=trip;
        if(chase)chaseReady=pose.Time+10;
        Wake();
    }
    void StrollNow() {
        StandUp();pose.Rest();pose.Previous=null;pose.ClearKeys();
        pose.Idle=4.55;pose.ClickAge=pose.RollAge=pose.LoveAge=9;walkSlot=1;
        StartWalk(false);
        if(pose.Trip!=null)pose.Trip.Requested=true;
    }
    void Travel(double dt,Point cursor,double distance) {
        if(pose.Idle<1)walkSlot=0;
        if((!prefs.Roam && pose.Trip==null) || drag.HasValue || openMenu!=null || pose.Held)return;
        bool hover=!pass && new Rect(Left,Top,Width,Height).Contains(cursor);
        if(pose.Trip==null) {
            if(pose.Busy || pose.Action!=Trick.None || pose.Previous!=null || pose.Nap>0.01 ||
               pose.DropAge<1 || pose.Time<delayWalk || pose.Idle>=36)return;
            int slot=pose.Idle>=26?3:pose.Idle>=16?2:pose.Idle>=4.5?1:0;
            if(slot>walkSlot) {
                walkSlot=slot;
                if(pose.Idle<(slot==1?5:slot==2?17:27))
                    StartWalk(false,slot>1 && prefs.Butterflies && pose.WantsButterfly()?Game.Butterfly:Game.Walk);
            } else if(!hover && prefs.Chase && pose.Time>=chaseReady && distance>Math.Max(32,dt*1500) &&
                Forms.Control.MouseButtons==Forms.MouseButtons.None && MonitorWorkArea().Contains(cursor))StartWalk(true);
        }
        var trip=pose.Trip;
        if(trip==null)return;
        if(pose.Busy || pose.Action!=Trick.None || pose.Idle>=43) {
            FinishOuting();return;
        }
        if(!trip.Chase && !trip.Requested && pose.Idle<1 && !hover)trip.Recall();
        trip.Advance(dt,cursor,!trip.Requested && hover && distance>0);
        MoveWindow(trip.Position);
        if(trip.Finished) {
            if(trip.Requested && trip.GameMode!=Game.Walk) {
                pose.Idle=0;pose.Say(trip.GameMode==Game.Fetch?"捡回来啦！":"差一点就抓到啦！");
            }
            pose.Trip=null;
        }
        UpdateField(dt);
    }
    void Grab(Point cursor) {
        grabOrigin=new Point(Left,Top);drag=cursor;
        returnOnCancel=pose.Trip!=null?pose.Trip.Home:(awake??grabOrigin);
    }
    void Carry(Point cursor) {
        if(!drag.HasValue)return;
        Vector offset=cursor-drag.Value;
        if(!carrying && offset.Length<4)return;
        if(!carrying) {
            carrying=true;ClearField();
            awake=null;
            if(!paused){pose.LiftPet();Wake();}
        }
        MoveWindow(grabOrigin+offset);
    }
    void EndCarry(bool commit) {
        drag=null;
        if(!carrying)return;
        carrying=false;
        if(commit) {
            MoveWindow(Outing.Clamp(new Point(Left,Top),MonitorWorkArea(),Width,Height));
            if(!paused){pose.Land();Wake();}
            RememberPosition();
        } else {
            pose.Held=false;MoveWindow(returnOnCancel);
        }
        hasCursor=false;chaseReady=pose.Time+2;
    }
#if TEST
    internal void TestWalk(){StrollNow();}
    internal void TestTravel(double dt,Point cursor,double distance){Travel(dt,cursor,distance);}
    internal void TestGrab(Point start){Grab(start);}
    internal void TestCarry(Point cursor){Carry(cursor);}
    internal void TestDrop(bool commit){EndCarry(commit);}
    internal void TestRoaming(){ToggleRoaming();}
#endif
}
