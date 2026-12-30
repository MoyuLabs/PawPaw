using System;
using System.Windows;
using System.Windows.Interop;
using Forms=System.Windows.Forms;

sealed partial class Motion {
    public bool DockNap=true;
    public double Dock {
        get {
            if(!DockNap)return 0;
            double t=Limit((Nap-0.025)/0.925,0,1);
            return t*t*(3-2*t);
        }
    }
}

sealed partial class PetWindow {
    // Only the awake location is a preference. The sleeping spot is temporary.
    Point? awake;
    Point bedside;
    static Point Spot(Point origin,Rect area,double width,double height) {
        return new Point(Math.Max(area.Left,Math.Min(origin.X,area.Right-width)),Math.Max(area.Top,area.Bottom-height));
    }
    Rect MonitorWorkArea() {
        var area=Forms.Screen.FromHandle(handle).WorkingArea;
        var dips=HwndSource.FromHwnd(handle).CompositionTarget.TransformFromDevice;
        return new Rect(dips.Transform(new Point(area.Left,area.Top)),dips.Transform(new Point(area.Right,area.Bottom)));
    }
    void MoveForNap(bool refresh=false) {
        double t=pose.Dock;
        if(t<=0) {RestoreSpot();return;}
        if(drag.HasValue || paused || !IsVisible)return;
        if(!awake.HasValue || refresh) {
            if(!awake.HasValue)awake=new Point(Left,Top);
            bedside=Spot(awake.Value,MonitorWorkArea(),Width,Height);
        }
        Point pos=awake.Value+(bedside-awake.Value)*t;
        if(Left!=pos.X)Left=pos.X;
        if(Top!=pos.Y)Top=pos.Y;
    }
    void RestoreSpot() {
        if(!awake.HasValue)return;
        Left=awake.Value.X;Top=awake.Value.Y;awake=null;
    }
    void StandUp() {
        FinishOuting();
        RestoreSpot();pose.Idle=pose.Nap=0;
    }
    void TryNap() {
        if(paused || !IsVisible)return;
        FinishOuting();
        pose.Previous=null;pose.Rest();pose.ClearKeys();
        pose.Idle=45;pose.LoveAge=9;pose.Switch=0;
        hasCursor=false;Wake();
    }
#if TEST
    internal static Point TestSpot(Point origin,Rect area,double width,double height){return Spot(origin,area,width,height);}
    internal void TestNap(){TryNap();}
    internal void TestDock(double amount){pose.Nap=amount;MoveForNap();}
    internal Rect TestArea {get{return MonitorWorkArea();}}
#endif
}
