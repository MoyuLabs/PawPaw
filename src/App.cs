using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;
using System.Xml.Serialization;
using Forms=System.Windows.Forms;
[assembly:AssemblyTitle("PawPaw")]
[assembly:AssemblyProduct("PawPaw")]
[assembly:AssemblyVersion("1.6.1.0")]

public class Preferences {
    public int Breed,Size=1;
    public bool Top=true;
    public bool ShowKeys=true,Economy,SeenKeyNotice;
    public bool Chat=true;
    public bool CountInput=true,HideOnFull=true,Water;
    public bool DockNap=true;
    public bool Prints=true,Dreams=true,Butterflies=true;
    public bool Roam=true,Chase=true;
    public int Plan=1,Interval=1;
    public DayTotals[] Week;
    public Buddy[] Dogs=Buddy.Pack();
    public double Left,TopEdge;
    public bool Moved;
    public static Preferences Load(string file) {
        try {
            using(var s=File.OpenRead(file)) {
                var p=(Preferences)new XmlSerializer(typeof(Preferences)).Deserialize(s);
                var pack=Buddy.Pack();
                if(p.Dogs!=null)for(int i=0;i<Math.Min(p.Dogs.Length,pack.Length);i++){
                    var buddy=p.Dogs[i];
                    if(buddy==null || buddy.Seconds<0 || !(buddy.Seconds<1e10) || buddy.Affection<0 || buddy.Affection>1000000000)continue;
                    buddy.Outfit&=15;pack[i]=buddy;
                }
                p.Dogs=pack;
                if(p.Breed>=0 && p.Breed<pack.Length && p.Size>=0 && p.Size<4 &&
                    !double.IsNaN(p.TopEdge) && !double.IsNaN(p.Left))return p;
            }
        } catch(IOException){} catch(InvalidOperationException){} catch(UnauthorizedAccessException){}
        return new Preferences();
    }
    public bool Save(string file) {
        try {
            Directory.CreateDirectory(Path.GetDirectoryName(file));
            using(var s=File.Create(file+".tmp"))new XmlSerializer(typeof(Preferences)).Serialize(s,this);
            if(File.Exists(file))File.Replace(file+".tmp",file,null);else File.Move(file+".tmp",file);
            return true;
        } catch(Exception){return false;}
    }
}
sealed partial class PetWindow:Window {
    sealed class Scene : FrameworkElement {
        public Motion Pose;
        protected override void OnRender(DrawingContext dc) {new Ink(dc,Pose).Draw();}
    }
    [DllImport("user32.dll",EntryPoint="GetWindowLongW")]
    static extern int GetStyle(IntPtr hwnd,int index);
    [DllImport("user32.dll",EntryPoint="SetWindowLongW")]
    static extern int SetStyle(IntPtr hwnd,int index,int value);
    readonly string file;
    readonly Preferences prefs;
    readonly Motion pose=new Motion();
    readonly Volume music=new Volume();
    readonly Scene scene;
    readonly DispatcherTimer frames=new DispatcherTimer(DispatcherPriority.Background);
    readonly Stopwatch clock=Stopwatch.StartNew();
    readonly double[] scales={0.32,0.48,0.65,0.82};
    readonly string[] sizes={"迷你","标准","大号","特大"};
    readonly Forms.NotifyIcon tray;
    IntPtr handle;
    double last,stroke;
    Point? drag;
    bool listening,paused,pass,failed;
    bool hasCursor;
    System.Drawing.Point prev;
    Picker picker;
    Options options;
    Den den;
    Coffee coffee;
    Buddy Current {get{return prefs.Dogs[prefs.Breed];}}
    ContextMenu openMenu;
    const int WM_CONTEXTMENU=0x007B;
    public PetWindow(string path) {
        file=path;prefs=Preferences.Load(file);pose.ShowKeys=prefs.ShowKeys;pose.Chat=prefs.Chat;
        pose.DockNap=prefs.DockNap;pose.Dreams=prefs.Dreams;
        routine=new Routine(prefs,DateTime.Today,clock.Elapsed.TotalSeconds);
#if TEST
        startup=new AutoLaunch(System.IO.Path.Combine(System.IO.Path.GetDirectoryName(file),"Startup"));
#else
        startup=new AutoLaunch(Environment.GetFolderPath(Environment.SpecialFolder.Startup));
#endif
        pulse.Interval=TimeSpan.FromMilliseconds(500);
        pulse.Tick+=delegate {Pulse();};
        WindowStyle=WindowStyle.None;AllowsTransparency=true;Background=Brushes.Transparent;
        ResizeMode=ResizeMode.NoResize;Topmost=prefs.Top;ShowActivated=false;
        scene=new Scene {Width=540,Height=510,Pose=pose};
        Content=new Viewbox {Child=scene,Stretch=Stretch.Uniform};
        Resize(false);
        if(prefs.Moved && prefs.Left>=SystemParameters.VirtualScreenLeft-Width/2 &&
            prefs.TopEdge>=SystemParameters.VirtualScreenTop-Height/2 &&
            prefs.Left+Width/2<=SystemParameters.VirtualScreenLeft+SystemParameters.VirtualScreenWidth &&
            prefs.TopEdge+Height/2<=SystemParameters.VirtualScreenTop+SystemParameters.VirtualScreenHeight) {
            Left=prefs.Left;Top=prefs.TopEdge;
        }
        tray=new Forms.NotifyIcon {Icon=System.Drawing.Icon.ExtractAssociatedIcon(Assembly.GetExecutingAssembly().Location)};
        Icon=Imaging.CreateBitmapSourceFromHIcon(tray.Icon.Handle,Int32Rect.Empty,System.Windows.Media.Imaging.BitmapSizeOptions.FromEmptyOptions());
        tray.MouseClick+=delegate(object o,Forms.MouseEventArgs e) {
            if(e.Button==Forms.MouseButtons.Right)Menu();
            else {SetPass(false);Reveal();}
        };
        tray.Visible=true;
        Switch((Pup)prefs.Breed,false);
        SourceInitialized+=delegate {
            handle=new WindowInteropHelper(this).Handle;
            HwndSource.FromHwnd(handle).AddHook(Raw);
        };
        IsVisibleChanged+=delegate {if(handle!=IntPtr.Zero)Sync();};
        Loaded+=delegate{
            Sync();
            pulse.Start();
#if !TEST
            if(!prefs.SeenKeyNotice && prefs.ShowKeys) {
                tray.ShowBalloonTip(6000,"PawPaw · 已开启按键浮字","输入密码或共享屏幕前，请右键小狗取消「按键浮字」。",Forms.ToolTipIcon.Info);
                prefs.SeenKeyNotice=true;Save();
            }
#endif
        };
        StateChanged+=delegate{if(WindowState==WindowState.Minimized)Hide();};
        MouseLeftButtonDown+=delegate(object o,MouseButtonEventArgs e) {
            if(e.ClickCount==2) {NextDog();return;}
            if(CaptureMouse())Grab(ScreenDips(Forms.Cursor.Position));
        };
        MouseMove+=delegate(object o,MouseEventArgs e) {
            var p=e.GetPosition(scene);
            if(drag.HasValue){if(e.LeftButton==MouseButtonState.Pressed)Carry(ScreenDips(Forms.Cursor.Position));return;}
            if(!paused && !awake.HasValue && !pose.InMotion && p.Y<230 && Math.Abs(p.X-270)<138 && Math.Abs(p.X-stroke)>16) {
                pose.Stroke();stroke=p.X;Wake();
            }
        };
        MouseLeftButtonUp+=delegate {
            if(!drag.HasValue)return;
            bool moved=carrying;EndCarry(true);ReleaseMouseCapture();
            if(!paused && !moved)Pet();
        };
        LostMouseCapture+=delegate {EndCarry(false);};
        frames.Interval=TimeSpan.FromMilliseconds(25);
        frames.Tick+=delegate {Tick();};
        Closed+=delegate {
            frames.Stop();
            pulse.Stop();
            prefs.Save(file);
            if(openMenu!=null)openMenu.IsOpen=false;
            if(listening)TapInput.Listen(IntPtr.Zero);
            if(picker!=null)picker.Close();
            if(options!=null)options.Close();
            if(den!=null)den.Close();
            if(coffee!=null)coffee.Close();
            if(desk!=null)desk.Close();
            music.Dispose();tray.Visible=false;tray.Icon.Dispose();tray.Dispose();
        };
    }
    void Save() {
        if(picker!=null)picker.Mark(prefs.Breed);
        if(options!=null)options.Refresh(prefs);
        if(den!=null)den.Refresh(prefs,paused || !IsVisible);
        if(!prefs.Save(file) && !failed) {
            failed=true;tray.ShowBalloonTip(3000,"PawPaw","暂时无法保存偏好，本次仍可使用。",Forms.ToolTipIcon.Warning);
        }
    }
    void RememberPosition() {prefs.Left=Left;prefs.TopEdge=Top;prefs.Moved=true;Save();}
    void Resize(bool keep) {
        StandUp();
        double y=keep?Top+Height:SystemParameters.WorkArea.Bottom-8;
        if(!keep)Left=SystemParameters.WorkArea.Left+20;
        double scale=scales[prefs.Size]; Width=540*scale;Height=510*scale;
        Top=Math.Max(SystemParameters.VirtualScreenTop,y-Height);
        Left=Math.Min(Left,SystemParameters.VirtualScreenLeft+SystemParameters.VirtualScreenWidth-Width);
    }
    void Sync() {
        bool enable=!paused && IsVisible;
        if(enable!=listening) {
            if(TapInput.Listen(enable?handle:IntPtr.Zero))listening=enable;
            else {
                paused=true;enable=false;
                tray.ShowBalloonTip(3200,"PawPaw","键鼠连接失败，请右键选择继续互动。",Forms.ToolTipIcon.Warning);
            }
        }
        if(enable) {
            last=clock.Elapsed.TotalSeconds;hasCursor=false;frames.Start();
        } else {frames.Stop();hasCursor=false;EndCarry(false);if(IsMouseCaptured)ReleaseMouseCapture();StandUp();pose.ClearKeys();pose.Rest();routine.Release();}
        if(den!=null)den.Refresh(prefs,!enable);
        scene.InvalidateVisual();
    }
    void SetPass(bool value) {
        pass=value;
        int style=GetStyle(handle,-20);
        SetStyle(handle,-20,value?style|0x20:style&~0x20);
        if(value)tray.ShowBalloonTip(3200,"已开启鼠标穿透","单击任务栏通知区域的小狗图标即可取消。",Forms.ToolTipIcon.Info);
    }
    void Reveal() {
        if(autoHidden){autoHidden=false;overrideFull=true;}
        if(!IsVisible)Show();
        WindowState=WindowState.Normal;Activate();scene.InvalidateVisual();
    }
    void NextDog(){Switch(Breed.Next(pose.Dog),true);}
    void Switch(Pup dog,bool save) {
        if(coffee!=null && dog!=pose.Dog)coffee.Close();
        StandUp();
        pose.Change(dog,save && !paused && IsVisible);prefs.Breed=(int)dog;
        pose.Gear=(Wear)Current.Outfit;
        Title="PawPaw · "+Breed.All[(int)dog].Name;
        UpdateDesk();
        scene.InvalidateVisual();
        if(save)Save();
    }
    int FrameDelay {get{return prefs.Economy?33:16;}}
    void Wake() {
        if(frames.Interval.TotalMilliseconds>FrameDelay)frames.Interval=TimeSpan.FromMilliseconds(FrameDelay);
    }
    IntPtr Raw(IntPtr h,int msg,IntPtr w,IntPtr l,ref bool handled) {
        // An animated, layered window can receive WM_CONTEXTMENU even when
        // WPF does not route MouseRightButtonUp to the visual under the pointer.
        if(msg==WM_CONTEXTMENU && !pass && IsVisible) {
            handled=true;
            Dispatcher.BeginInvoke(DispatcherPriority.Input,new Action(Menu));
            return IntPtr.Zero;
        }
        if(msg==TapInput.Message && listening && !paused && IsVisible) {
            if(TapInput.Read(l,pose,routine))Wake();
        }
        return IntPtr.Zero;
    }
    void Tick() {
        double now=clock.Elapsed.TotalSeconds,elapsed=now-last,dt=Math.Min(0.1,elapsed);
        last=now;
        int level=Current.Level;
        if(Current.Elapse(Math.Min(1,elapsed))){Reward(level);Save();}
        var cursor=Forms.Cursor.Position;
        double dx=hasCursor ? cursor.X-prev.X:0,dy=hasCursor?cursor.Y-prev.Y:0;
        bool moving=dx!=0 || dy!=0;
        hasCursor=true;prev=cursor;
        Point p=PointFromScreen(new Point(cursor.X,cursor.Y));
        // Use the pointer relative to the face, including monitors left of the primary.
        double lookX=Math.Tanh((p.X-Width/2)/340),lookY=Math.Tanh((p.Y-Height*0.43)/330);
        pose.Step(dt,lookX,lookY,dx,dy,moving,pose.Headphones?music.Read():0);
        if(!drag.HasValue){
            var dips=HwndSource.FromHwnd(handle).CompositionTarget.TransformFromDevice;
            Travel(dt,dips.Transform(new Point(cursor.X,cursor.Y)),dips.Transform(new Vector(dx,dy)).Length);
            if(pose.Trip==null)MoveForNap();
        }
        double delay=pose.Active ? FrameDelay:pose.Nap>0.96 ? 120:65;
        if(frames.Interval.TotalMilliseconds!=delay)frames.Interval=TimeSpan.FromMilliseconds(delay);
        scene.InvalidateVisual();
    }
    void Pick() {
        Reveal();
        if(picker==null) {
            picker=new Picker(this,pose.Dog,delegate(Pup dog){Switch(dog,true);},prefs.Dogs,Home);
            picker.Closed+=delegate{picker=null;};
            picker.Show();
        } else picker.Activate();
    }
    void Reward(int oldLevel) {
        if(Current.Level>oldLevel)pose.Say("解锁了"+Buddy.Names[Current.Level+3]+"！");
    }
    void Pet() {
        if(paused || !IsVisible)return;
        FinishOuting();
        if(pose.Previous!=null){pose.Previous=null;pose.Switch=0;}
        pose.Stroke();Wake();
        int level=Current.Level;
        Current.Affection++;Reward(level);Save();
    }
    void Perform(Trick action) {
        if(paused || !IsVisible || Current.Affection<Buddy.Need(action))return;
        if(action==Trick.Snack && pose.Action==Trick.Snack && pose.ActionAge<1.4)return;
        FinishOuting();pose.Play(action);Wake();
        if(action==Trick.Snack) {
            int level=Current.Level;
            Current.Affection+=3;Reward(level);Save();
        }
    }
    void Dress(Wear item) {
        Current.Outfit=item==Wear.None?0:Current.Outfit^(int)item;
        pose.Gear=(Wear)Current.Outfit;
        if(picker!=null)picker.UpdateOutfit(prefs.Breed,pose.Gear);
        scene.InvalidateVisual();Save();
    }
    void Home() {
        Reveal();
        if(den!=null){den.Activate();return;}
        den=new Den(this,Dress,Perform,Pet,delegate {
            pose.Chat=prefs.Chat=!prefs.Chat;
            if(!pose.Chat)pose.Bubble=null;
            else if(!paused)pose.Say("汪！我在呢");
            scene.InvalidateVisual();Save();
        },NextDog);
        den.Closed+=delegate {den=null;};
        den.Refresh(prefs,paused);den.Show();
    }
    void Support() {
        Reveal();
        if(coffee!=null){coffee.Activate();return;}
        coffee=new Coffee(this,pose,delegate {
            if(paused || !IsVisible)return;
            pose.Stroke();pose.Say("碰杯，汪！");Wake();
        });
        coffee.Closed+=delegate {coffee=null;};
        coffee.Show();
    }
    void Music() {
        if(pose.Headphones){pose.Headphones=false;music.Dispose();}
        else if(music.Start())pose.Headphones=true;
        else MessageBox.Show(this,"没有可用的播放设备。连接扬声器或耳机后请重试。","音乐模式");
        scene.InvalidateVisual();
    }
    void ToggleKeys() {
        pose.ShowKeys=prefs.ShowKeys=!prefs.ShowKeys;
        scene.InvalidateVisual();Save();
    }
    void SetSize(int index){prefs.Size=index;Resize(true);RememberPosition();}
    void ToggleTop(){prefs.Top=Topmost=!Topmost;Save();}
    void Settings() {
        Reveal();
        if(options!=null){options.Activate();return;}
        options=new Options(this,prefs,sizes,ToggleKeys,ToggleTop,delegate {prefs.Economy=!prefs.Economy;Save();},SetSize,
            delegate {prefs.HideOnFull=!prefs.HideOnFull;Save();},
            delegate {prefs.CountInput=!prefs.CountInput;routine.Release();Save();},startup,
            delegate {StandUp();pose.DockNap=prefs.DockNap=!prefs.DockNap;Save();},ToggleRoaming,
            delegate {prefs.Chase=!prefs.Chase;if(!prefs.Chase && pose.Trip!=null && pose.Trip.Chase)FinishOuting();Save();});
        options.Closed+=delegate {options=null;};
        options.Show();
    }
    static MenuItem Entry(ItemsControl parent,string text,Action run,bool check=false) {
        var item=new MenuItem {Header=text,IsChecked=check,Padding=new Thickness(6,4,10,4)};
        if(run!=null)item.Click+=delegate {run();};
        parent.Items.Add(item);return item;
    }
    void Menu() {
        if(openMenu!=null && openMenu.IsOpen)return;
        if(IsVisible)Activate();
        var menu=new ContextMenu {Background=Ink.B("#FFFAEE"),Foreground=Ink.B("#472720"),FontSize=14,
            PlacementTarget=IsVisible?scene:null,
            Placement=System.Windows.Controls.Primitives.PlacementMode.MousePoint};
        openMenu=menu;
        menu.Closed+=delegate {if(openMenu==menu)openMenu=null;delayWalk=pose.Time+0.8;};
        if(!IsVisible)Entry(menu,"显示桌宠",Reveal);
        Entry(menu,"狗狗图鉴…    "+Breed.All[(int)pose.Dog].Name,Pick);
        Entry(menu,"换下一只",NextDog);
        Entry(menu,"按键浮字",ToggleKeys,pose.ShowKeys);
        Entry(menu,"自由活动",ToggleRoaming,prefs.Roam);
        if(IsVisible && prefs.Roam)Entry(menu,"出去散步",StrollNow).IsEnabled=!paused;
        PlayMenu(menu);
        Entry(menu,"装扮与陪伴…",Home);
        Entry(menu,"统计与番茄钟…"+(routine.Stage==Phase.Ready?"":"    "+routine.Display),OpenDesk);
        Entry(menu,"喂骨头    +3",delegate {Perform(Trick.Snack);}).IsEnabled=!paused && IsVisible;
        Entry(menu,paused?"继续互动":"暂停互动",delegate {paused=!paused;Sync();});
        Entry(menu,"音乐耳机",Music,pose.Headphones);
        if(IsVisible && prefs.DockNap)Entry(menu,"趴到任务栏打盹",TryNap).IsEnabled=!paused;
        menu.Items.Add(new Separator());
        MenuItem size=Entry(menu,"桌宠大小",null);
        for(int i=0;i<sizes.Length;i++){int index=i;Entry(size,sizes[i],delegate{SetSize(index);},prefs.Size==index);}
        Entry(menu,"始终置顶",ToggleTop,Topmost);
        Entry(menu,"鼠标穿透",delegate {SetPass(!pass);},pass);
        Entry(menu,"回到主屏左下角",delegate {Resize(false);RememberPosition();SetPass(false);Reveal();});
        menu.Items.Add(new Separator());
        Entry(menu,"设置与隐私…",Settings);
        Entry(menu,"请作者喝咖啡…",Support);
        if(IsVisible)Entry(menu,"隐藏到托盘",Hide);
        Entry(menu,"退出 PawPaw",Close);
        menu.IsOpen=true;
    }
#if TEST
    internal Motion TestMotion {get{return pose;}}
    internal Coffee TestCoffee {get{return coffee;}}
    internal void TestPick(){Pick();}
    internal void TestPause(){paused=!paused;Sync();}
    internal bool TestListening {get{return listening;}}
    internal Picker TestPicker {get{return picker;}}
    internal Options TestOptions {get{return options;}}
    internal Den TestDen {get{return den;}}
    internal void TestHome(){Home();}
    internal void TestSettings(){Settings();}
    internal bool TestMenuRequest() {
        bool handled=false;
        Raw(handle,WM_CONTEXTMENU,handle,IntPtr.Zero,ref handled);
        return handled;
    }
    internal ContextMenu TestMenu {get{return openMenu;}}
#endif
}

static class Program {
    [STAThread]
    public static int Main() {
        bool unique;
        using(var mutex=new Mutex(true,@"Local\PawPaw.Desktop.v1",out unique)) {
            if(!unique){MessageBox.Show("PawPaw 已启动。单击托盘里的小狗图标即可显示。","PawPaw");return 0;}
            var app=new Application();
            var path=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"PawPaw","settings.xml");
            return app.Run(new PetWindow(path));
        }
    }
}
