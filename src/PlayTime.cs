using System;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;

enum Game { Walk, Fetch, Butterfly }
enum Wish { Bone, Ball, Butterfly, Heart, Drumstick }
sealed class Nature {
    public readonly string Name;
    public readonly Trick Favorite;
    public readonly Wish Dream;
    public readonly double Tempo,Curiosity;
    Nature(string name,Trick action,Wish dream,double tempo,double curiosity) {
        Name=name;Favorite=action;Dream=dream;Tempo=tempo;Curiosity=curiosity;
    }
    static readonly Nature[] All={
        new Nature("贪吃的小短腿",Trick.Tumble,Wish.Drumstick,0.98,0.26),
        new Nature("温柔的寻回犬",Trick.Cuddle,Wish.Ball,1.08,0.35),
        new Nature("爱撒娇的笑脸",Trick.Cuddle,Wish.Heart,0.96,0.40),
        new Nature("精力旺盛的探险家",Trick.Spin,Wish.Bone,1.22,0.78),
        new Nature("慢热的小傲娇",Trick.Scratch,Wish.Bone,0.91,0.16),
        new Nature("接球小能手",Trick.Tumble,Wish.Ball,1.25,0.56),
        new Nature("黏人的小棉花",Trick.Cuddle,Wish.Heart,1.03,0.69),
        new Nature("爱转圈的小演员",Trick.Spin,Wish.Heart,1.12,0.53),
        new Nature("热情的玩具迷",Trick.Scratch,Wish.Ball,1.16,0.42),
        new Nature("活泼的追蝶高手",Trick.Tumble,Wish.Butterfly,1.19,0.90)
    };
    public static Nature Of(Pup dog){return All[(int)dog];}
}

sealed partial class Motion {
    public bool Dreams=true;
    public bool WantsButterfly(){return dice.NextDouble()<Nature.Of(Dog).Curiosity;}
}

sealed partial class Outing {
    public Game GameMode;
    public double Tempo=1;
    public double Clock {get{return age-Approach;}}
    public double Scale {get{return w/540;}}
    public Point Origin {get{return new Point(Math.Min(edge.X,turn.X),edge.Y);}}
    public double Span {get{return Math.Abs(turn.X-edge.X)+w;}}
    public int Direction {get{return outbound;}}
    public double Distance {get{return Math.Abs(turn.X-edge.X)/Scale;}}
    public bool Returning {get{return backAge>=0;}}
    public double GrabAmount {get{return Ease((Clock-1.53)/0.28)*(1-Ease((Clock-3.65)/0.30));}}
    // Both legs of the route end on the same monitor, even on a negative-X desktop.
    void Pursue() {
        double t=Clock;
        if(t<0) {
            Position=Home+(edge-Home)*Ease(age/Approach);Air=Math.Sin(age/Approach*Math.PI);
        } else if(t<1.65) {
            Position=edge+(turn-edge)*WalkDistance(Motion.Limit((t-0.25)/1.4,0,1));
        } else if(t<2.16) {
            Position=turn;
            double u=Motion.Limit((t-1.81)/0.35,0,1);
            Turn=1-Math.Abs(Math.Cos(u*Math.PI));
            Facing=u<0.5?outbound:-outbound;
            Air=Math.Sin(u*Math.PI)*0.70;
        } else if(t<3.65)Position=turn+(edge-turn)*WalkDistance((t-2.16)/1.49);
        else {
            Position=edge;
            if(t>=4.03)Recall();
        }
        if(GameMode==Game.Butterfly && t>=0 && t<1.65)Air=0.55*Math.Pow(Math.Sin(t*5.7),4);
    }
    public struct Mark {public double X,Y,Age;public int Dir;}
    public readonly Mark[] Trail=new Mark[10];
    int mark;
    public void Track(double dt,bool enabled) {
        for(int i=0;i<mark && i<Trail.Length;i++)Trail[i].Age+=dt;
        if(!enabled || Chase || Returning || Air>0.01 || Speed<0.05)return;
        double x=(Position.X-Origin.X)/Scale+270-Facing*139;
        if(mark>0 && Math.Abs(x-Trail[(mark-1)%Trail.Length].X)<67)return;
        Trail[mark%Trail.Length]=new Mark {X=x,Y=mark%2==0?467:484,Dir=Facing};
        mark++;
    }
    public int MarkCount {get{return Math.Min(mark,Trail.Length);}}
}

sealed partial class PetWindow {
    // A separate non-activating layer keeps the ball and prints anchored to
    // the desktop while the much smaller pet window moves over them.
    sealed class Field:FrameworkElement {
        internal Motion Pose;
        protected override void OnRender(DrawingContext dc) {
            var trip=Pose.Trip;if(trip==null)return;
            dc.PushTransform(new ScaleTransform(trip.Scale,trip.Scale));
            new Ink(dc,Pose).PlayField();
            dc.Pop();
        }
    }
    Window fieldWindow;
    Field field;
    void ClearField(){
        if(fieldWindow!=null){fieldWindow.Close();fieldWindow=null;field=null;}
    }
    void UpdateField(double dt) {
        var o=pose.Trip;
        if(o==null || o.Chase || o.Returning || o.Clock<0 || (!prefs.Prints && o.GameMode==Game.Walk)){
            ClearField();return;
        }
        o.Track(dt,prefs.Prints);
        if(fieldWindow==null) {
            field=new Field{Pose=pose,IsHitTestVisible=false};
            var w=new Window {WindowStyle=WindowStyle.None,AllowsTransparency=true,Background=Brushes.Transparent,
                Owner=this,Content=field,Width=o.Span,Height=Height,Left=o.Origin.X,Top=o.Origin.Y,
                ShowInTaskbar=false,ShowActivated=false,Focusable=false,ResizeMode=ResizeMode.NoResize};
            w.SourceInitialized+=delegate {
                IntPtr h=new WindowInteropHelper(w).Handle;
                SetStyle(h,-20,GetStyle(h,-20)|0x08000020);
            };
            fieldWindow=w;w.Show();
        }
        field.InvalidateVisual();
    }
    void StartGame(Game game) {
        if(paused || !IsVisible || drag.HasValue)return;
        StandUp();pose.Rest();pose.Previous=null;pose.ClearKeys();
        pose.ClickAge=pose.RollAge=pose.LoveAge=9;pose.Switch=0;
        StartWalk(false,game);
        if(pose.Trip!=null)pose.Trip.Requested=true;
    }
    void PlayMenu(System.Windows.Controls.ContextMenu menu) {
        var toys=Entry(menu,"玩具与日常",null);
        Entry(toys,"扔球捡球",delegate{StartGame(Game.Fetch);}).IsEnabled=IsVisible && !paused;
        Entry(toys,"追蝴蝶",delegate{StartGame(Game.Butterfly);}).IsEnabled=IsVisible && !paused;
        toys.Items.Add(new System.Windows.Controls.Separator());
        Entry(toys,"散步脚印",delegate{prefs.Prints=!prefs.Prints;Save();},prefs.Prints);
        Entry(toys,"梦境气泡",delegate{pose.Dreams=prefs.Dreams=!prefs.Dreams;Save();},prefs.Dreams);
        Entry(toys,"偶遇蝴蝶",delegate{prefs.Butterflies=!prefs.Butterflies;Save();},prefs.Butterflies);
        Entry(toys,"性格 · "+Nature.Of(pose.Dog).Name,null).IsEnabled=false;
    }
#if TEST
    internal void TestGame(Game game){StartGame(game);}
    internal bool TestField {get{return fieldWindow!=null && fieldWindow.IsVisible && (GetStyle(new WindowInteropHelper(fieldWindow).Handle,-20)&0x08000020)==0x08000020;}}
#endif
}
