using System;
using System.Globalization;

// Persist only totals per local calendar date, shared across breeds.
public sealed class DayTotals {
    public string Date;
    public long Keys,Clicks,Tomatoes;
}

[Flags]
enum Bell { None=0, Focus=1, Rest=2, Water=4 }
enum Phase { Ready, Work, Break }

sealed class Routine {
    public static readonly int[] WorkMinutes={15,25,45,50},RestMinutes={3,5,10,10},WaterMinutes={15,30,45,60,90};
    public readonly Preferences Prefs;
    public Phase Stage {get;private set;}
    public bool Paused {get;private set;}
    public bool Dirty {get;set;}
    public DateTime Today {get;private set;}
    public DayTotals[] Week {get{return Prefs.Week;}}
    public DayTotals Current {get{return Week[6];}}
    public int Length {get{return 60*(Stage==Phase.Break?RestMinutes[Prefs.Plan]:WorkMinutes[Prefs.Plan]);}}
    public int Remaining {get{return Stage==Phase.Ready?Length:(int)Math.Ceiling(left);}}
    public string Display {get{return (Remaining/60).ToString("00")+":"+(Remaining%60).ToString("00");}}
    public int DrinkIn {get{return (int)Math.Ceiling(waterLeft/60);}}
    double left,waterLeft,previous;
    // Only depressed positions are flagged, for ignoring typematic repeats.
    readonly bool[] held=new bool[512];
    public Routine(Preferences prefs,DateTime day,double now) {
        Prefs=prefs;
        if(prefs.Plan<0 || prefs.Plan>=WorkMinutes.Length)prefs.Plan=1;
        if(prefs.Interval<0 || prefs.Interval>=WaterMinutes.Length)prefs.Interval=1;
        previous=now;SetDay(day);RestartWater();
    }
    public void SetDay(DateTime date) {
        if(Today==date.Date && Week!=null && Week.Length==7)return;
        Today=date.Date;
        var week=new DayTotals[7];
        for(int i=0;i<7;i++) {
            string id=Today.AddDays(i-6).ToString("yyyy-MM-dd",CultureInfo.InvariantCulture);
            if(Week!=null)foreach(var old in Week) {
                if(old!=null && old.Date==id && old.Keys>=0 && old.Clicks>=0 && old.Tomatoes>=0){week[i]=old;break;}
            }
            if(week[i]==null)week[i]=new DayTotals { Date=id };
        }
        Prefs.Week=week;Dirty=true;
    }
    public void Release() {Array.Clear(held,0,held.Length);}
    public void Key(int scan,int flags,DateTime day) {
        if(!Prefs.CountInput || scan<1 || scan>255)return;
        int index=scan+((flags&2)!=0?256:0);
        bool down=(flags&1)==0,repeat=held[index];
        held[index]=down;
        if(!down || repeat)return;
        SetDay(day);Current.Keys++;Dirty=true;
    }
    public void Mouse(int buttons,DateTime day) {
        if(!Prefs.CountInput)return;
        int presses=buttons&0x155;
        if(presses==0)return;
        SetDay(day);
        while(presses!=0){Current.Clicks++;presses&=presses-1;}
        Dirty=true;
    }
    public void Toggle() {
        if(Stage==Phase.Ready){Stage=Phase.Work;left=Length;Paused=false;}
        else Paused=!Paused;
    }
    public void Stop(){Stage=Phase.Ready;Paused=false;left=0;}
    public void RestartWater(){waterLeft=WaterMinutes[Prefs.Interval]*60;}
    public Bell Advance(double now,DateTime local) {
        double dt=Math.Max(0,now-previous);previous=now;
        SetDay(local);
        Bell signal=Bell.None;
        // A suspended PC should not complete a focus session or queue up alerts.
        if(dt>10)return signal;
        if(Prefs.Water && (waterLeft-=dt)<=0) {
            RestartWater();signal|=Bell.Water;
        }
        if(Stage!=Phase.Ready && !Paused && (left-=dt)<=0) {
            if(Stage==Phase.Work) {
                Stage=Phase.Break;left+=Length;
                Current.Tomatoes++;Dirty=true;
                signal|=Bell.Focus;
            } else {Stop();signal|=Bell.Rest;}
        }
        return signal;
    }
}
