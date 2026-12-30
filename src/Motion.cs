using System;

// Stored in the settings file by index. Append new breeds to preserve old profiles.
enum Pup { Corgi, Golden, Samoyed, Husky, Shiba, Collie, Bichon, Teddy, Labrador, Pomeranian }

sealed class Breed {
    public readonly string Name,Coat,Dark,High,Chest,Pink,Collar,Blurb;
    public readonly double Tilt,Wag;
    Breed(string name,string coat,string dark,string high,string chest,string pink,string collar,double tilt,double wag,string blurb) {
        Name=name; Coat=coat; Dark=dark; High=high; Chest=chest;Pink=pink;Collar=collar;Tilt=tilt;Wag=wag;Blurb=blurb;
    }
    public static readonly Breed[] All={
        new Breed("柯基","#F99D49","#BD5626","#FFD492","#FFF6E8","#F89273","#CE5033",-6,1.2,"打字时竖起大耳朵"),
        new Breed("金毛","#F8B665","#BF6C33","#FFE0A6","#FFE0AA","#EE855E","#78864D",-4,1.65,"尾巴比爪子还忙"),
        new Breed("萨摩耶","#FFFAF2","#E4C5B6","#FFFFFF","#FFFFF9","#FEA084","#9078B3",-10,1.1,"歪着头，笑成一朵云"),
        new Breed("哈士奇","#66585A","#3A3036","#A0867E","#FFF5E7","#EE907F","#507BA1",5,1.32,"蓝眼睛，敲键特别用力"),
        new Breed("柴犬","#EC873F","#B75329","#FDBD6A","#FFF1D8","#F6896C","#AD4830",-4,0.9,"眯眼笑，尾巴卷成圈"),
        new Breed("边牧","#473638","#251D26","#876C64","#FFF8EB","#ED927A","#30766E",5,1.27,"一只耳朵听着鼠标"),
        new Breed("比熊","#FFFDF8","#D8C6C0","#FFFFFF","#FFFFFF","#FA948D","#F28291",-5,1.14,"一团会眨眼的棉花糖"),
        new Breed("泰迪","#C47A43","#7B3926","#FFCA84","#F1B374","#FB9576","#428E91",7,1.52,"卷卷耳朵跟着节拍抖"),
        new Breed("拉布拉多","#764639","#392329","#B27958","#A5694F","#ED947A","#51A7CE",-3,1.32,"叼着饼干也能敲键盘"),
        new Breed("博美","#FFAF4B","#C85B22","#FFE89F","#FFF9E4","#FF9480","#DD514F",6,1.82,"蓬松的小尾巴摇得飞快")
    };
    public static Pup Next(Pup dog) {return (Pup)(((int)dog+1)%All.Length);}
}

// All animation state is transient and independent of saved preferences.
sealed partial class Motion {
    public Pup Dog;
    public Motion Previous;
    public double Meeting;
    public double Time,Idle,X,Y,MouseX,MouseY,MouseMix,Speed,Nap,Joy,Beat,Phase,Switch,Typing,MousePress,HeadBob,Flick,Roll;
    public bool RightButton, Headphones,ScrollDown;
    public double LeftAge=9,RightAge=9,ClickAge=9,RollAge=9,LoveAge=9;
    public readonly KeyPop[] Pops=new KeyPop[3];
    public KeyFace LeftKey,RightKey;
    public double LeftX=185,RightX=304;
    bool showKeys=true;
    public bool ShowKeys {
        get {return showKeys;}
        set {showKeys=value;if(!value)ClearKeys();}
    }
    public void ClearKeys() {
        Array.Clear(Pops,0,Pops.Length);
        LeftKey=RightKey=null;LeftAge=RightAge=sinceKey=9;
        LeftX=185;RightX=304;Typing=HeadBob=Flick=Speed=0;
    }
    bool nextRight;
    double sinceMove=9,sinceKey=9,blinkClock=1.4,blinkAge=1,strokeGap=1;
    public double Blink {get {return blinkAge<0.16? Math.Sin(blinkAge/0.16*Math.PI):0;}}
    public bool Active {get{return InMotion || Idle<0.9 || Previous!=null || LoveAge<1.6 || Switch>0 || Headphones || Action!=Trick.None || (Idle>44 && Idle<48);}}
    public static double Limit(double n,double low,double high) {return Math.Max(low,Math.Min(high,n));}
    static double Follow(double value,double goal,double gain,double dt) {return value+(goal-value)*(1-Math.Exp(-gain*dt));}
    public void Type(KeyFace key=null) {
        if(Action==Trick.Lick)Rest();
        if(!showKeys)key=null;
        if(key!=null) {
            // Keep the newest cap on top, coalescing auto-repeat.
            int slot=Pops.Length-1;
            for(int i=0;i<Pops.Length;i++)if(Pops[i].Face==key){slot=i;break;}
            for(int i=slot;i>0;i--)Pops[i]=Pops[i-1];
            Pops[0]=new KeyPop {Face=key};
        }
        Speed=Limit(Speed+(sinceKey<0.28 ? 0.21 : 0.08),0,1);
        bool right=key==null || key.Name=="Space" ? nextRight:key.Right;
        if(right){RightAge=0;RightKey=key;} else {LeftAge=0;LeftKey=key;}
        nextRight=!right;sinceKey=0;Idle=0;
    }
    public void Click(bool right) { ClickAge=0;RightButton=right;Idle=sinceMove=0; }
    public void Scroll(bool down=false) { ScrollDown=down;RollAge=0;Idle=sinceMove=0; }
    public void Stroke() { if(strokeGap>0.25){LoveAge=0;strokeGap=0;}Idle=0; }
    public void Change(Pup dog,bool greet=false) {
        ClearKeys();
        Rest();
        Previous=greet && dog!=Dog ? new Motion {Dog=Dog,Time=Time,Phase=Phase,MouseMix=1,Gear=Gear}:null;
        Meeting=0;
        Dog=dog;Switch=1;Idle=0;Nap=0;LoveAge=9;LeftAge=RightAge=9;Speed=0;
        MouseMix=0;sinceKey=sinceMove=9;nextRight=false;
    }
    public bool Playing { get {return Trip!=null && Trip.GameMode!=Game.Walk && !Trip.Returning;} }
    public void Step(double dt,double gazeX,double gazeY,double dx,double dy,bool moving,double volume) {
        Time+=dt;Idle+=dt;sinceKey+=dt;sinceMove+=dt;LeftAge+=dt;RightAge+=dt;
        for(int i=0;i<Pops.Length;i++) {
            if(Pops[i].Face!=null && (Pops[i].Age+=dt)>=KeyPop.Duration)Pops[i]=new KeyPop();
        }
        if(LeftAge>0.24)LeftKey=null;
        if(RightAge>0.24)RightKey=null;
        double left=LeftKey!=null?LeftKey.X:LeftAge<0.24?153:185;
        double right=RightKey!=null?RightKey.X:304;
        // Keep the most recent paw on target as the other retreats.
        if(right-left<80) {
            if(LeftAge<RightAge)right=left+80;else left=right-80;
        }
        LeftX=Follow(LeftX,left,LeftAge<0.24?59:15,dt);
        RightX=Follow(RightX,right,RightAge<0.24?59:15,dt);
        ClickAge+=dt;RollAge+=dt;LoveAge+=dt;strokeGap+=dt;blinkAge+=dt;blinkClock-=dt;
        if(blinkClock<=0){blinkAge=0;blinkClock=3.55+1.16*Math.Sin(Time*7.13);}
        if(moving || Held){Idle=sinceMove=0;}
        if(Held || DropAge<1)CarryStep(dt,dx,dy);
        Switch=Math.Max(0,Switch-dt*2.25);
        if(Previous!=null) {
            Meeting+=dt/1.14;
            Previous.Time=Time;Previous.Phase+=dt*10;
            Previous.X=Math.Min(1,Meeting*4);
            Previous.Joy=Meeting>0.4?1:0;
            if(Meeting>=1)Previous=null;
        }
        Speed=Math.Max(0,Speed-dt*0.57);
        Beat=Follow(Beat,Headphones?Math.Min(1,volume*3.5):0,volume>Beat?24:7,dt);
        if(Beat>0.08 && Idle<45)Idle=0;
        CompanionStep(dt);
        Nap=Follow(Nap,Idle>=45?1:0,Idle>=45?1.8:14,Idle<45 && Nap>0.9?Math.Min(dt,0.025):dt);
        Joy=Follow(Joy,LoveAge<1?1:0,10,dt);
        if(Playing) {
            var look=Ink.ToyLook(Trip,Dog);
            X=Follow(X,look.X,22,dt);Y=Follow(Y,look.Y,22,dt);
        } else {
            X=Follow(X,Idle>6?0:gazeX,10,dt);Y=Follow(Y,Idle>6?0:gazeY,10,dt);
        }
        double rate=0.022/Math.Max(0.01,dt);
        MouseX=Follow(MouseX,Limit(dx*rate*0.46,-17,17),16,dt);
        MouseY=Follow(MouseY,Limit(dy*rate*0.35,-8,8),16,dt);
        MouseMix=Follow(MouseMix,sinceKey<0.76 && (sinceKey<=sinceMove || RightAge<0.13 && ClickAge>RightAge)?0:1,RightAge<0.13?56:21,dt);
        Typing=Math.Max(0,1-sinceKey/0.43);
        MousePress=Math.Max(0,1-ClickAge/0.22);
        HeadBob=Math.Max(0,1-sinceKey/0.18)*(Dog==Pup.Husky?11:6);
        Flick=Math.Sin(Math.Min(1,sinceKey/0.32)*Math.PI*2)*Typing;
        Roll=(ScrollDown?-1:1)*Math.Sin(Math.Min(1,RollAge/0.55)*Math.PI*3)*Math.Max(0,1-RollAge/0.55);
        Phase+=dt*(2.6+9*Speed+Joy*10+5*MousePress+4*Beat+7*Amount(Trick.Snack))*Breed.All[(int)Dog].Wag;
    }
    public static double Press(double age) {return Limit(Math.Min(age/0.055,(0.19-age)/0.10),0,1);}
    public static double Lift(double age) {return age<0.15 || age>0.42?0:Math.Sin((age-0.15)/0.27*Math.PI);}
}
