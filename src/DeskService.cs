using System;
using System.Windows;
using System.Windows.Threading;
using Forms=System.Windows.Forms;

sealed partial class PetWindow {
    readonly Routine routine;
    readonly AutoLaunch startup;
    readonly DispatcherTimer pulse=new DispatcherTimer(DispatcherPriority.Background);
    Desk desk;
    bool autoHidden,overrideFull;
    Bell deferred;
    double savedAt;
    string tooltip;
    void OpenDesk() {
        Reveal();
        if(desk!=null){desk.Activate();return;}
        desk=new Desk(this,routine,delegate(Action command) {
            Pulse();command();Save();UpdateDesk();
        });
        desk.Closed+=delegate {desk=null;};
        UpdateDesk();desk.Show();
    }
    void FollowDisplay(bool full) {
        if(!full)overrideFull=false;
        if(full && !overrideFull && IsVisible && drag==null && openMenu==null) {
            autoHidden=true;Hide();
        } else if(!full && autoHidden) {
            autoHidden=false;
            // The pet is a non-activating window. Do not move keyboard focus.
            Show();
        }
    }
    void Pulse() {
        double now=clock.Elapsed.TotalSeconds;
        bool full=false;
#if !TEST
        if(prefs.HideOnFull && (IsVisible || autoHidden))full=FullScreen.Active(handle);
#endif
        FollowDisplay(full);
        if(awake.HasValue && pose.Dock>=1)MoveForNap(true);
        var bell=routine.Advance(now,DateTime.Now);
        DispatchBell(bell);
        if(routine.Dirty && (now-savedAt>=30 || (bell&Bell.Focus)!=0)) {
            Save();savedAt=now;routine.Dirty=false;
        }
        UpdateDesk();
    }
    void DispatchBell(Bell bell) {
        if((bell&Bell.Rest)!=0)deferred&=~Bell.Focus;
        deferred|=bell;
        if(!autoHidden && deferred!=Bell.None) {
            Notify(deferred);deferred=Bell.None;
        }
    }
    void Notify(Bell bell) {
        string message="";
        if((bell&Bell.Focus)!=0)message="完成一颗番茄，休息 "+Routine.RestMinutes[prefs.Plan]+" 分钟吧。";
        if((bell&Bell.Rest)!=0)message="休息结束，准备好就开始下一轮吧。";
        if((bell&Bell.Water)!=0)message+="该喝水啦！";
        if(IsVisible && !paused && pose.Chat) {
            pose.Say((bell&Bell.Water)!=0?"喝口水吧！":(bell&Bell.Focus)!=0?"完成啦，歇一歇":"休息结束啦");
            Wake();
        }
#if !TEST
        tray.ShowBalloonTip(6000,"PawPaw · 陪伴提醒",message,Forms.ToolTipIcon.Info);
#endif
    }
    void UpdateDesk() {
        if(desk!=null)desk.Refresh(listening && !paused && IsVisible);
        string stamp=routine.Stage==Phase.Ready?null:routine.Display;
        string tip=Title+"  ·  "+(stamp==null?"右键设置，左键取消穿透":
            (routine.Paused?"已暂停":routine.Stage==Phase.Work?"专注":"休息")+" "+stamp);
        if(tooltip!=tip){tray.Text=tooltip=tip;}
        bool rest=routine.Stage==Phase.Break;
        if(pose.Stamp!=stamp || pose.Resting!=rest || pose.TimerPaused!=routine.Paused) {
            pose.Stamp=stamp;pose.Resting=rest;pose.TimerPaused=routine.Paused;
            scene.InvalidateVisual();
        }
    }
#if TEST
    internal Routine TestRoutine {get{return routine;}}
    internal Desk TestDesk {get{return desk;}}
    internal void TestOpenDesk(){OpenDesk();}
    internal void TestDisplay(bool value){FollowDisplay(value);}
    internal void TestBell(Bell bell){DispatchBell(bell);}
    internal bool TestStartup {get{return startup.Enabled;}}
#endif
}

sealed partial class Motion {
    public string Stamp;
    public bool Resting,TimerPaused;
}
sealed partial class Ink {
    void TimerStamp() {
        if(m.Stamp==null || m.Bubble!=null)return;
        At(84,34);
        Box(-71,-24,142,48,23,"#FFFEF3",3);
        string color=m.TimerPaused?"#9E7054":m.Resting?"#24856F":"#E35936";
        if(m.TimerPaused) {
            Line(-51,-7,-51,7,color,5);Line(-42,-7,-42,7,color,5);
        } else {At(-46,-1,0,0.81,0.81);Print(color);End();}
        Letter(m.Stamp,14,-1,29,Cocoa);
        End();
    }
}
