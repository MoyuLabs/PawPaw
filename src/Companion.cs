using System;

[Flags]
enum Wear { None=0, Glasses=1, Bow=2, Hat=4, Scarf=8 }
enum Trick { None, Lick, Stretch, Yawn, Wink, Wave, Jump, Snack, Tumble, Scratch, Spin, Cuddle }

public sealed class Buddy {
    public int Outfit,Affection;
    public double Seconds;
    internal static readonly int[] Goals={0,5,15,30};
    internal static readonly string[] Ranks={"初次见面","熟悉的朋友","默契搭档","最佳拍档"};
    internal static readonly string[] Names={"","舔爪子","伸懒腰","打哈欠","眨眼比心","挥爪","开心跳","喂骨头","打个滚","挠耳朵","追尾巴","撒个娇"};
    internal static readonly Trick[] Tricks={Trick.Lick,Trick.Stretch,Trick.Yawn,Trick.Wink,Trick.Wave,Trick.Jump,Trick.Tumble,Trick.Scratch,Trick.Spin,Trick.Cuddle};
    internal int Level {get{return Affection>=30?3:Affection>=15?2:Affection>=5?1:0;}}
    internal static int Need(Trick action) {
        return action>=Trick.Wink && action<=Trick.Jump?Goals[(int)action-3]:0;
    }
    internal bool Elapse(double dt) {
        int before=(int)(Seconds/60);
        Seconds+=dt;
        int gain=(int)(Seconds/60)-before;
        if(gain<=0)return false;
        Affection+=gain;return true;
    }
    internal static Buddy[] Pack() {
        var dogs=new Buddy[Breed.All.Length];
        for(int i=0;i<dogs.Length;i++)dogs[i]=new Buddy();
        return dogs;
    }
}

sealed partial class Motion {
    public Wear Gear;
    public Trick Action;
    public double ActionAge;
    public string Bubble;
    public double BubbleAge;
    public bool Chat=true;
    bool autoTrick;
    int idleStage;
    Trick lastPlay;
    Trick RandomPlay() {
        var favorite=Nature.Of(Dog).Favorite;
        if(lastPlay!=favorite && dice.Next(4)!=0)return lastPlay=favorite;
        Trick action;
        do {action=(Trick)dice.Next((int)Trick.Tumble,(int)Trick.Cuddle+1);}while(action==lastPlay);
        return lastPlay=action;
    }
    readonly Random dice=new Random();
    double nextChat=40,nextRush=8;
    static readonly string[][] thoughts={
        new[]{"耳朵已上线！","腿短，手速快","一起去散步？"},
        new[]{"球呢，球呢？","你忙，我陪你","今天也超棒！"},
        new[]{"送你一朵云","笑一笑嘛～","我来暖暖手"},
        new[]{"拆家？没空！","这活我熟！","嗷呜，收工没？"},
        new[]{"我才没偷懒","有空摸摸我","眯眼也能干活"},
        new[]{"检查完毕，汪","下一步我会！","该动一动啦"},
        new[]{"我刚梳好毛～","云朵来报到！","借你靠一下"},
        new[]{"卷毛也要休假","听见饼干响了","陪我跳支舞？"},
        new[]{"球丢哪儿啦？","饭盆空了哦","今天我来守夜"},
        new[]{"小个子，大嗓门","汪！我在这儿","尾巴转起来！"}
    };
    static readonly string[] rush={"爪子要冒烟啦","等等我的小爪","你打字好快！"};
    static readonly string[] late={"夜深啦，歇会儿","明天再接着忙","早点睡呀～"};
    public void Say(string message) {
        Bubble=Chat?message:null;BubbleAge=0;
        nextChat=Time+120+dice.Next(121);nextRush=Time+45;
    }
    public void Rest() {
        Action=Trick.None;ActionAge=0;autoTrick=false;idleStage=0;Bubble=null;
    }
    public void Play(Trick action,bool automatic=false) {
        Action=action;ActionAge=0;autoTrick=automatic;
        if(action==Trick.Cuddle)LoveAge=0;
        if(!automatic) {
            Previous=null;Switch=0;Idle=0;idleStage=0;Nap=0;
            if(action==Trick.Snack)Say(dice.Next(2)==0?"啊呜，真香！":"还想再来一块");
            if(action==Trick.Wink || action==Trick.Jump)LoveAge=0;
        }
    }
    public double Amount(Trick which) {
        if(Action!=which)return 0;
        double u=Limit(Math.Min(ActionAge/0.38,(2.15-ActionAge)/0.48),0,1);
        return u*u*(3-2*u);
    }
    public double Bounce {
        get {
            if(Action!=Trick.Jump)return 0;
            double u=(Math.Max(0,ActionAge-0.14)/0.83);
            if(u>=2)return 0;
            double t=u%1;
            return t*(1-t)*4*(u<1?1:0.74);
        }
    }
    void CompanionStep(double dt) {
        if(Bubble!=null && (!Chat || (BubbleAge+=dt)>3.8))Bubble=null;
        if(Action!=Trick.None) {
            ActionAge+=dt;
            if(ActionAge>=2.15 || (autoTrick && Idle<0.2))Action=Trick.None;
            if(Action==Trick.Snack && ActionAge>=0.85 && ActionAge-dt<0.85)LoveAge=0;
        }
        if(Idle<1)idleStage=0;
        if(InMotion)return;
        if(Action==Trick.None && Idle>=9 && Idle<44) {
            if(idleStage==0){Play(Trick.Lick,true);idleStage++;}
            else if(idleStage==1 && Idle>=12.5){Play(RandomPlay(),true);idleStage++;}
            else if(idleStage==2 && Idle>=22){Play(Trick.Stretch,true);idleStage++;}
            else if(idleStage==3 && Idle>=32){Play(RandomPlay(),true);idleStage++;}
            else if(idleStage==4 && Idle>=38){Play(Trick.Yawn,true);idleStage++;}
        }
        if(Chat && Bubble==null && Action==Trick.None && Previous==null && Idle<6) {
            if(Time>=nextRush && Speed>0.88)Say(rush[dice.Next(rush.Length)]);
            else if(Time>=nextChat) {
                int hour=DateTime.Now.Hour;
                var lines=(hour>=22 || hour<6) && dice.Next(2)==0?late:thoughts[(int)Dog];
                Say(lines[dice.Next(lines.Length)]);
            }
        }
    }
}
