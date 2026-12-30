#if TEST
using System;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Input;

static class Tests {
    static int count;
    static void Check(bool ok,string subject) {
        if(!ok)throw new InvalidOperationException(subject);
        count++;
    }
    static void Step(Motion m,double secs) {
        for(int i=0;i<Math.Round(secs*50);i++)m.Step(0.02,0.6,-0.3,0,0,false,0);
    }
    static void CheckRoutine() {
        DateTime day=new DateTime(2026,12,31);
        var prefs=new Preferences();
        var r=new Routine(prefs,day,0);
        Check(r.Week.Length==7 && r.Current.Date=="2026-12-31" && r.Display=="25:00","new desk");
        r.Key(30,0,day);r.Key(30,0,day);r.Key(30,1,day);r.Key(30,0,day);
        Check(r.Current.Keys==2,"typematic dedupe");
        r.Key(30,2,day);r.Key(30,3,day);r.Key(30,1,day);r.Key(30,1,day);
        r.Mouse(0xC00,day);r.Mouse(0x155,day);r.Mouse(0x2AA,day);
        Check(r.Current.Keys==3 && r.Current.Clicks==5,"extended and mouse down only");
        prefs.CountInput=false;r.Key(30,0,day);r.Mouse(1,day);
        Check(r.Current.Keys==3 && r.Current.Clicks==5,"count disable");
        prefs.CountInput=true;r.Key(30,0,day.AddDays(1));r.Release();
        Check(r.Current.Keys==1 && r.Current.Clicks==0 && r.Week[5].Keys==3,"midnight rollover");
        var tomorrow=day.AddDays(1);
        r.Toggle();r.Advance(5,tomorrow);r.Toggle();r.Advance(10,tomorrow);
        Check(r.Paused && r.Display=="24:55","pause");
        r.Toggle();r.Advance(110,tomorrow);Check(r.Display=="24:55","sleep gap");
        for(int t=111;t<=1604;t++)r.Advance(t,tomorrow);
        Check(r.Display=="00:01" && r.Current.Tomatoes==0,"pre completion");
        Check(r.Advance(1605,tomorrow)==Bell.Focus && r.Current.Tomatoes==1 && r.Stage==Phase.Break && r.Display=="05:00","focus finish");
        for(int t=1606;t<1905;t++)r.Advance(t,tomorrow);
        Check(r.Advance(1905,tomorrow)==Bell.Rest && r.Stage==Phase.Ready && r.Current.Tomatoes==1,"rest complete");
        r.Toggle();r.Stop();Check(r.Current.Tomatoes==1 && r.Stage==Phase.Ready,"abort");
        r.Prefs.Water=true;r.RestartWater();
        for(int t=1906;t<3705;t++)r.Advance(t,tomorrow);
        Check(r.DrinkIn==1 && r.Advance(3705,tomorrow)==Bell.Water && r.DrinkIn==30,"hydration repeat");
        string f=Path.Combine("qa",Guid.NewGuid().ToString("N"),"daily.xml");
        Check(prefs.Save(f),"save daily");
        var next=new Routine(Preferences.Load(f),tomorrow,0);
        Check(next.Current.Keys==1 && next.Current.Tomatoes==1 && next.Week[5].Clicks==5 && next.Prefs.Water,"restore daily");
        next.SetDay(tomorrow.AddDays(7));
        Check(next.Week[0].Date=="2027-01-02" && next.Current.Keys==0,"trim week");
        var monitor=new System.Drawing.Rectangle(-1920,-60,1920,1080);
        Check(FullScreen.Covers(monitor,-1920,-60,1920,1080),"fullscreen left display");
        Check(!FullScreen.Covers(monitor,0,0,1920,1080) && !FullScreen.Covers(monitor,-1920,-60,1920,1040),"separate monitor or maximized");
        for(int i=0;i<Routine.WorkMinutes.Length;i++) {
            r.Prefs.Plan=i;r.Toggle();Check(r.Remaining==60*Routine.WorkMinutes[i],"plan");r.Stop();
        }
    }
    static void VerifyAtlas() {
        Check(Breed.All.Length==10 && Breed.All.Length==Enum.GetValues(typeof(Pup)).Length,"atlas size");
        for(int i=0;i<10;i++){
            int n=(i+1)%10;
            Check(Picker.Digit((Key)((int)Key.D0+n))==i && Picker.Digit((Key)((int)Key.NumPad0+n))==i,"shortcut");
            Check(Breed.Next((Pup)i)==(Pup)n,"next dog");
            var m=new Motion {Dog=(Pup)i,Time=42};
            m.Step(0.02,0,0,0,0,false,0);
            Check(m.Bubble!=null,"breed quip");
        }
        Check(Picker.Digit(Key.Escape)==-1,"ignore non digit");
        string file=Path.Combine("qa",Guid.NewGuid().ToString("N"),"pack.xml");
        var old=new Preferences {Breed=5,Size=2,Dogs=new Buddy[6]};
        for(int i=0;i<6;i++)old.Dogs[i]=new Buddy {Outfit=i,Seconds=i*420.5,Affection=i*9};
        Check(old.Save(file),"make legacy fixture");
        var migrated=Preferences.Load(file);
        Check(migrated.Dogs.Length==10 && migrated.Breed==5 && migrated.Size==2,"grow legacy pack");
        for(int i=0;i<6;i++)Check(migrated.Dogs[i].Seconds==i*420.5 && migrated.Dogs[i].Outfit==i && migrated.Dogs[i].Affection==i*9,"legacy profile");
        var code=Coffee.Code();
        Check(code.PixelWidth>0 && code.PixelWidth==code.PixelHeight && code.IsFrozen,"embedded support image");
        for(int i=6;i<10;i++) {
            var buddy=migrated.Dogs[i];
            Check(buddy.Affection==0 && buddy.Seconds==0 && buddy.Outfit==0,"new profile");
            buddy.Outfit=i;buddy.Affection=2*i;buddy.Seconds=i*37.25;migrated.Breed=i;
            Check(migrated.Save(file),"save new dog");
            migrated=Preferences.Load(file);
            Check(migrated.Breed==i && migrated.Dogs[i].Affection==i*2 && migrated.Dogs[i].Outfit==i && migrated.Dogs[i].Seconds==i*37.25,"restore new dog");
        }
    }
    static void VerifyWalk() {
        // Observe contacts on the monitor, including the return pass. Test
        // multiple frame intervals so dropped frames can't hide skating.
        foreach(double zoom in new[]{0.32,0.48,0.65,0.82})
        foreach(int fps in new[]{60,30,20})
        foreach(int direction in new[]{-1,1}) {
            double w=540*zoom,h=510*zoom;
            var walk=new Outing(new Point(-990,1000-h),new Rect(-1920,0,1920,1000),w,h,false,direction);
            var last=new double[4];
            var contact=new bool[4];
            var starts=new int[4];
            int facing=direction,turns=0,checkedFrames=0;
            double drift=0;
            for(int i=0;i<fps*5 && !walk.Finished;i++) {
                walk.Advance(1.0/fps,new Point(),false);
                if(facing!=walk.Facing) {
                    turns++;
                    Check(walk.Air>0.5,"turn off the ground");
                    facing=walk.Facing;
                }
                if(walk.Air>0.00001) {Array.Clear(contact,0,4);continue;}
                checkedFrames++;
                int count=0;
                for(int j=0;j<4;j++) {
                    var paw=Footfall.At(walk.Steps,j%2==0,j>=2);
                    double screenX=walk.Position.X+zoom*(270+facing*(paw.X-270));
                    if(paw.Planted) {
                        count++;
                        if(contact[j])drift=Math.Max(drift,Math.Abs(screenX-last[j]));
                        else starts[j]++;
                    }
                    last[j]=screenX;contact[j]=paw.Planted;
                }
                if(count<2 || !(contact[0]||contact[1]) || !(contact[2]||contact[3]))
                    throw new Exception("unbalanced support");
            }
            Check(walk.Finished && turns==1 && checkedFrames>fps*3,"two grounded passes");
            Check(drift<0.0001,"stationary contact "+drift);
            foreach(int steps in starts)Check(steps>=6,"each paw touches down");
        }
    }
    static void VerifyGames() {
        var traits=new System.Collections.Generic.HashSet<string>();
        foreach(Pup dog in Enum.GetValues(typeof(Pup))) {
            var nature=Nature.Of(dog);
            Check(traits.Add(nature.Name) && nature.Favorite>=Trick.Tumble,"distinct breed");
            foreach(var mode in new[]{Game.Fetch,Game.Butterfly})foreach(int dir in new[]{-1,1}){
                var home=new Point(-1250,320);
                var path=new Outing(home,new Rect(-1920,0,1920,1040),270,255,false,dir){Tempo=nature.Tempo,GameMode=mode};
                var pup=new Motion{Dog=dog,Trip=path};
                bool carried=false,dropped=false;
                for(int i=0;i<300 && !path.Finished;i++){
                    pup.Step(.02,.5,-.4,0,0,false,0);
                    path.Advance(.02,new Point(),false);path.Track(.02,true);
                    double time=path.Clock;
                    if(mode==Game.Fetch) {
                        if(time>0.40 && time<0.47)Check(pup.X*dir>0.7 && pup.Y< -0.4,"watch throw");
                        if(time>1.3 && time<1.45)Check(pup.Y>0.8,"look at landing");
                        if(time>2.5 && time<2.65)Check(Math.Abs(pup.X)+Math.Abs(pup.Y)<0.01,"relax during carry");
                    } else {
                        if(time>0.7 && time<0.83)Check(pup.X*dir>0.6 && pup.Y< -0.45,"look toward wings");
                        if(time>2.5 && time<2.6)Check(pup.X*dir< -0.4,"follow butterfly around");
                    }
                    carried|=path.GrabAmount==1 && path.Facing!=dir;
                    dropped|=carried && path.GrabAmount==0;
                    if(i%5==0 && path.Clock>0 && !path.Returning) {
                        var art=new DrawingVisual();
                        using(var dc=art.RenderOpen())new Ink(dc,pup).PlayField();
                        if(!art.ContentBounds.IsEmpty)Check(new Rect(-1,-1,path.Span/path.Scale+2,512).Contains(art.ContentBounds),"toy bounds "+dog);
                    }
                }
                Check(path.Finished && path.Position==home && path.MarkCount>2,"play area "+mode+" "+dog);
                Check(carried && dropped,"fetch timing");
                pup.Trip=null;pup.Idle=0;
                for(int j=0;j<20;j++)pup.Step(0.02,-0.8,0.7,0,0,true,0);
                Check(pup.X< -0.74 && pup.Y>0.65,"mouse resumes");
            }
            var m=new Motion{Dog=dog};m.Play(Trick.Lick);Step(m,0.7);m.Type();
            Check(m.Action==Trick.None,"typing stops lick");
            m.Idle=48;m.Nap=1;
            for(int i=0;i<5;i++) {
                var dream=new DrawingVisual();
                using(var dc=dream.RenderOpen())new Ink(dc,m).Draw();
                Check(!dream.ContentBounds.IsEmpty,"dream");m.Idle+=8;
            }
        }
    }
    static void VerifyOutings() {
        VerifyGames();
        var screen=new Rect(-1920,0,1920,1032);
        var home=new Point(-285,447);
        foreach(double zoom in new[]{0.32,0.48,0.65,0.82}) {
            double w=540*zoom,h=510*zoom;
            Point anchor=Outing.Clamp(home,screen,w,h);
            foreach(bool chase in new[]{false,true}) {
                var path=new Outing(anchor,screen,w,h,chase,1);
                bool inside=true,ground=false,ran=false;
                for(int i=0;i<270;i++) {
                    path.Advance(0.02,new Point(-1635,260),false);
                    var p=path.Position;
                    inside&=p.X>=screen.Left-0.01 && p.X+w<0.01 && p.Y>=-0.01 && p.Y+h<=1032.01;
                    ground|=Math.Abs(p.Y+h-1032)<0.01;
                    ran|=p.X<anchor.X-135;
                    if(path.Finished)break;
                }
                Check(inside && ran,"travel on secondary monitor");
                Check(chase || ground,"walk on work area edge");
                Check(path.Finished && path.Position==anchor && path.Steps>0,"return on all sizes");
            }
        }
        VerifyWalk();
        var slow=new Motion();var fast=new Motion();
        slow.LiftPet();fast.LiftPet();
        for(int i=0;i<8;i++)slow.Step(1.0/30,0,0,20,-10,true,0);
        for(int i=0;i<16;i++)fast.Step(1.0/60,0,0,10,-5,true,0);
        Check(slow.Stretch>0 && slow.FeetLag<0 && Math.Abs(slow.FeetLag-fast.FeetLag)<0.01 &&
            Math.Abs(slow.Swing-fast.Swing)<0.01 && Math.Abs(slow.Stretch-fast.Stretch)<0.01,"drag across frame rates");
        Step(slow,1);
        Check(Math.Abs(slow.Swing)+Math.Abs(slow.FeetLag)+Math.Abs(slow.Stretch)<0.01,"still when held");
        var lift=new Motion();lift.LiftPet();
        lift.Step(0.04,0,0,30,0,true,0);
        Check(lift.Held && lift.Swing<0 && lift.Elevation>50,"swing");
        double swing=lift.Swing,lag=lift.FeetLag;
        lift.Land();
        Check(lift.Swing==swing && lift.FeetLag==lag && lift.Elevation==61,"release preserves pose");
        Step(lift,0.22);
        Check(lift.Elevation<0.1 && lift.Impact>0.14,"landing");
        Step(lift,0.16);Check(lift.Elevation>19,"rebound");
        Step(lift,0.5);Check(!lift.InMotion && lift.Impact==0,"settled");
        var idle=new Motion();Step(idle,13);
        var first=idle.Action;Check(first>=Trick.Tumble,"random idle");
        Step(idle,19.5);Check(idle.Action>=Trick.Tumble && idle.Action!=first,"different random idle");
        Step(idle,15);Check(idle.Nap>0.95 && idle.Dock==1,"nap after play");
        for(int i=0;i<Breed.All.Length;i++) {
            var carried=new Motion {Dog=(Pup)i,Gear=(Wear)15,Headphones=true};
            carried.LiftPet();
            var bounds=new Rect(0,0,540,510);
            var walker=new Motion {Dog=(Pup)i,Gear=(Wear)15,Headphones=true};
            walker.Trip=new Outing(new Point(120,90),new Rect(0,0,1280,600),540,510,false,1);
            for(int frame=0;frame<90;frame++) {
                walker.Trip.Advance(0.05,new Point(),false);
                var walking=new DrawingVisual();
                using(var dc=walking.RenderOpen())new Ink(dc,walker).Draw();
                Check(bounds.Contains(walking.ContentBounds),"walk bounds "+walker.Dog+" "+frame+" "+walking.ContentBounds);
            }
            for(int frame=0;frame<87;frame++) {
                if(frame==50)carried.Land();
                double shift=frame<25?24:-24;
                carried.Step(0.02,0,0,shift,-shift,true,0);
                var pose=new DrawingVisual();
                using(var dc=pose.RenderOpen())new Ink(dc,carried).Draw();
                Check(bounds.Contains(pose.ContentBounds),"drag bounds "+carried.Dog+" "+frame);
            }
            foreach(Trick trick in new[]{Trick.Tumble,Trick.Scratch,Trick.Spin,Trick.Cuddle}) {
                var pet=new Motion {Dog=(Pup)i,Gear=(Wear)15};
                pet.Play(trick);
                for(int j=0;j<8;j++) {
                    Step(pet,0.26);
                    var visual=new DrawingVisual();
                    using(var dc=visual.RenderOpen())new Ink(dc,pet).Draw();
                    if(visual.ContentBounds.IsEmpty)throw new InvalidOperationException("missing action");
                }
                Step(pet,0.22);
                Check(pet.Action==Trick.None && Buddy.Need(trick)==0,"free trick finishes");
            }
        }
    }
    static void Verify() {
        VerifyOutings();
        VerifyAtlas();
        var secondary=new Rect(-1920,0,1920,1032);
        var bed=PetWindow.TestSpot(new Point(-1324,440),secondary,259,245);
        Check(bed.X==-1324 && bed.Y==787,"secondary screen work area");
        Check(PetWindow.TestSpot(new Point(-144,300),secondary,259,245).X==-259,"keep paws on display");
        var sleep=new Motion();Step(sleep,44.96);Check(sleep.Dock==0,"not before 45s");
        Step(sleep,0.48);Check(sleep.Dock>0 && sleep.Dock<1,"settling");
        Step(sleep,2);Check(sleep.Dock==1,"settled");
        sleep.Step(0.1,0,0,6,0,true,0);Step(sleep,0.38);Check(sleep.Dock==0,"mouse wakes");
        sleep.DockNap=false;Step(sleep,48);Check(sleep.Dock==0 && sleep.Nap>0.98,"nap in place");
        CheckRoutine();
        var friend=new Buddy();
        Check(!friend.Elapse(59.5) && friend.Elapse(0.5) && friend.Affection==1,"minute");
        for(int i=0;i<4;i++) {
            friend.Affection=Buddy.Goals[i];
            Check(friend.Level==i && (i==0 || Buddy.Need((Trick)(i+3))==friend.Affection),"unlock");
        }
        for(int i=0;i<Breed.All.Length;i++){
            var pup=new Motion {Dog=(Pup)i,Gear=(Wear)15};
            Step(pup,9.5);Check(pup.Action==Trick.Lick,"idle lick");
            Step(pup,13);Check(pup.Action==Trick.Stretch,"idle stretch");
            Step(pup,16);Check(pup.Action==Trick.Yawn,"idle yawn");
            pup.Type();Step(pup,0.08);Check(pup.Action==Trick.None,"wake from idle");
            pup.Play(Trick.Snack);Step(pup,1);
            Check(pup.Bubble!=null && pup.Joy>0.5 && pup.Action==Trick.Snack,"snack");
            Step(pup,3);Check(pup.Action==Trick.None && pup.Bubble==null,"clear");
            pup.Play(Trick.Jump);Step(pup,0.54);Check(pup.Bounce>0.9,"jump");
            pup.Change((Pup)((i+1)%Breed.All.Length),true);
            Check(pup.Action==Trick.None && pup.Previous.Gear==(Wear)15,"outgoing style");
            Step(pup,46);for(int n=0;n<9;n++){pup.Type();Step(pup,0.08);}
            Check(pup.Bubble!=null,"typing quip");
            pup.Chat=false;Step(pup,0.02);pup.Play(Trick.Snack);Check(pup.Bubble==null,"quiet");
        }
        Check(KeyFace.Locate(30).Name=="A" && !KeyFace.Locate(30).Right,"letter A");
        Check(KeyFace.Locate(25).Name=="P" && KeyFace.Locate(25).Right,"letter P");
        Check(KeyFace.Locate(28,true).Name=="Enter" && KeyFace.Locate(57).Name=="Space","special caps");
        Check(KeyFace.Locate(72,true).Name=="↑" && KeyFace.Locate(72).Name=="8","extended scan");
        Check(KeyFace.Locate(0)==null && KeyFace.Locate(255)==null,"unknown key");
        foreach(var k in KeyFace.Board) {
            Check(k.X-k.Width/2>=44 && k.X+k.Width/2<=394 && k.Y<=474,"in board");
        }
        var keys=new Motion();
        keys.Type(KeyFace.Locate(30));Step(keys,0.08);
        Check(Math.Abs(keys.LeftX-keys.LeftKey.X)<2 && keys.Pops[0].Face.Name=="A","A reach");
        keys.Type(KeyFace.Locate(25));Step(keys,0.08);
        Check(Math.Abs(keys.RightX-keys.RightKey.X)<2 && keys.Pops[1].Face.Name=="A","P reach");
        keys.Type(KeyFace.Locate(25));Check(keys.Pops[2].Face==null,"auto repeat");
        Step(keys,0.5);
        Check(keys.Pops[0].Face==null && keys.LeftKey==null && keys.RightKey==null,"expiry");
        keys.Type(KeyFace.Locate(30));keys.ShowKeys=false;
        keys.Type(KeyFace.Locate(25));
        Check(keys.Pops[0].Face==null && keys.LeftKey==null && keys.RightKey==null,"conceal");
        keys.ShowKeys=true;keys.Type(KeyFace.Locate(25));keys.Change(Pup.Golden,true);
        Check(keys.Pops[0].Face==null,"no carry on breed change");
        keys.Scroll(true);Step(keys,0.08);Check(keys.Roll<0,"scroll down");
        using(var field=new System.Windows.Forms.TextBox()) {
            Check(!TapInput.IsPassword(field.Handle),"plain edit");
            field.UseSystemPasswordChar=true;
            Check(TapInput.IsPassword(field.Handle),"password edit");
        }
        for(int i=0;i<Breed.All.Length;i++) {
            var m=new Motion();m.Change((Pup)i);Step(m,1);
            m.Type();Step(m,0.04);Check(m.LeftAge<0.08 && m.RightAge>1,"left");
            m.Type();Step(m,0.12);Check(m.RightAge<0.16 && m.MouseMix<0.1,"right");
            for(int n=0;n<12;n++){m.Type();Step(m,0.06);}
            Check(m.Speed>0.75,"fast");
            m.Step(0.08,-1,1,63,-32,true,0);Check(m.X<0 && m.Y>0 && m.MouseX>0 && m.MouseY<0,"follow");
            m.Click(true);Step(m,0.04);Check(m.RightButton && m.MousePress>0.5,"mouse");
            m.Scroll();Step(m,0.08);Check(m.Roll>0.25,"scroll");
            m.Stroke();Step(m,0.4);Check(m.Joy>0.9,"love");
            Step(m,48);Check(m.Nap>0.97 && m.Dock==1,"sleep");
            m.Type();Step(m,0.35);Check(m.Nap<0.02 && m.Dock==0,"wake");
            m.Headphones=true;m.Step(0.1,0,0,0,0,false,0.4);
            Check(m.Beat>0.6,"audio motion");
            m.Change((Pup)((i+1)%Breed.All.Length),true);Step(m,0.55);
            Check(m.Previous!=null && m.Previous.Dog==(Pup)i,"handover");
            Step(m,0.8);Check(m.Previous==null,"handover end");
        }
        string temp=Path.Combine("qa",Guid.NewGuid().ToString("N"),"settings.xml");
        var prefs=new Preferences {Breed=4,Moved=true,Left=-1254,TopEdge=450,Size=3};
        Check(prefs.Save(temp),"initial save");prefs.Breed=5;Check(prefs.Save(temp),"second save");
        var p=Preferences.Load(temp);Check(p.Breed==5 && p.Left==-1254 && p.Size==3,"restore");
        File.WriteAllText(temp,"<Preferences><Breed>2</Breed><Left>120</Left><TopEdge>92</TopEdge><Moved>true</Moved></Preferences>");
        p=Preferences.Load(temp);
        Check(p.Breed==2 && p.Left==120 && p.TopEdge==92 && p.Moved && p.ShowKeys && p.DockNap,"upgrade");
        Check(p.Dogs.Length==Breed.All.Length && p.Chat && p.Dogs[2].Outfit==0,"default companions");
        p.Dogs[2].Outfit=12;p.Dogs[2].Affection=18;p.Dogs[2].Seconds=319;p.Chat=false;
        p.ShowKeys=false;p.Economy=true;p.Save(temp);p=Preferences.Load(temp);
        Check(!p.ShowKeys && p.Economy,"key privacy preference");
        Check(!p.Chat && p.Dogs[2].Outfit==12 && p.Dogs[2].Affection==18 && p.Dogs[2].Seconds==319 && p.Dogs[1].Affection==0,"per dog save");
        File.WriteAllText(temp,"<Preferences><Dogs><Buddy><Outfit>31</Outfit></Buddy></Dogs></Preferences>");
        p=Preferences.Load(temp);
        Check(p.Dogs.Length==Breed.All.Length && p.Dogs[0].Outfit==15 && p.Dogs[5]!=null,"recover partial wardrobe");
        File.WriteAllText(temp,"invalid configuration");
        Check(Preferences.Load(temp).Breed==0,"safe defaults");
        using(var music=new Volume()){
            if(music.Start()){var peak=music.Read();Check(peak>=0 && peak<=1,"meter");Console.WriteLine("Playback meter OK");}
            else Console.WriteLine("No playback meter");
        }
    }
    static int TestUI() {
        string file=Path.Combine("qa",Guid.NewGuid().ToString("N"),"pet.xml");
        var app=new Application();
        var window=new PetWindow(file);
        var timer=new System.Windows.Threading.DispatcherTimer {Interval=TimeSpan.FromMilliseconds(390)};
        int stage=0,chosen=0;
        int status=0;
        timer.Tick+=delegate {
            try {
                if(stage==0) {Check(window.TestListening,"raw input registered");window.TestPick();}
                if(stage==1) {
                    var view=(FrameworkElement)window.TestPicker.Content;
                    var image=new RenderTargetBitmap((int)view.ActualWidth,(int)view.ActualHeight,96,96,PixelFormats.Pbgra32);
                    image.Render(view);Save(image,"picker");
                }
                if(stage>=1 && stage<=6) {
                    int i=++chosen%Breed.All.Length;
                    window.TestPicker.Choose(i);
                    Check(window.Title=="PawPaw · "+Breed.All[i].Name && window.TestPicker.Title.StartsWith("PawPaw"),"display name");
                    Check(window.TestMotion.Dog==(Pup)i && Preferences.Load(file).Breed==i,"selection");
                    Console.WriteLine("Active "+window.TestMotion.Dog);
                    if(stage==6 && chosen<Breed.All.Length)return;
                }
                if(stage==7){
                    window.TestPicker.Close();window.TestMotion.Type(KeyFace.Locate(30));window.TestPause();
                    Check(!window.TestListening && window.TestMotion.Pops[0].Face==null,"pause");
                }
                if(stage==8){window.TestPause();Check(window.TestListening,"resume");window.TestMotion.Type(KeyFace.Locate(30));window.Hide();}
                if(stage==9){Check(!window.TestListening && window.TestMotion.Pops[0].Face==null,"hidden");window.Show();}
                if(stage==10){
                    Check(window.TestListening,"visible");
                    Check(window.TestMenuRequest(),"context menu request");
                }
                if(stage==11){
                    Check(window.TestMenu!=null && window.TestMenu.IsOpen,"menu opened");
                    Check(window.TestMenu.PlacementTarget!=null && window.TestMenu.Items.Count>5,"menu attached");
                    window.TestMenu.IsOpen=false;
                    window.TestPause();
                }
                if(stage==12)Check(window.TestMenuRequest(),"context menu while paused");
                if(stage==13){
                    Check(window.TestMenu!=null && window.TestMenu.IsOpen,"paused menu opened");
                    window.TestMenu.IsOpen=false;
                }
                if(stage==14) {
                    Check(window.TestMenu==null,"menu released after close");
                    window.TestSettings();
                }
                if(stage==15) {
                    var opts=window.TestOptions;
                    Check(opts!=null && opts.IsVisible,"settings shown");
                    var view=(FrameworkElement)opts.Content;
                    var image=new RenderTargetBitmap((int)view.ActualWidth,(int)view.ActualHeight,96,96,PixelFormats.Pbgra32);
                    image.Render(view);Save(image,"settings");
                    opts.TestToggle();
                    opts.TestRoam();Check(!Preferences.Load(file).Roam,"fixed setting");
                    opts.TestRoam();opts.TestChase();Check(!Preferences.Load(file).Chase && Preferences.Load(file).Roam,"chase setting");
                    opts.TestChase();
                    Check(!window.TestMotion.ShowKeys && !Preferences.Load(file).ShowKeys,"settings toggle");
                    opts.TestFull();opts.TestStats();
                    opts.TestDock();Check(!window.TestMotion.DockNap && !Preferences.Load(file).DockNap,"disable docking");
                    opts.TestDock();Check(window.TestMotion.DockNap && Preferences.Load(file).DockNap,"enable docking");
                    Check(!Preferences.Load(file).HideOnFull && !Preferences.Load(file).CountInput,"privacy and full screen");
                    opts.TestFull();opts.TestStats();
                    opts.TestLaunch(true);Check(window.TestStartup,"test shortcut created");
                    opts.TestLaunch(false);Check(!window.TestStartup,"test shortcut removed");
                    opts.Close();
                    window.TestMenuRequest();
                }
                if(stage==16) {
                    var menu=window.TestMenu;
                    var item=(System.Windows.Controls.MenuItem)menu.Items[2];
                    Check((string)item.Header=="按键浮字" && !item.IsChecked,"menu toggle off");
                    item.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.MenuItem.ClickEvent));
                    Check(window.TestMotion.ShowKeys && Preferences.Load(file).ShowKeys,"menu toggle on");
                    menu.IsOpen=false;
                }
                if(stage==17) {
                    window.TestPause();window.TestHome();
                }
                if(stage==18) {
                    var home=window.TestDen;
                    Check(home!=null && home.IsVisible,"den visible");
                    home.Click("dress",2);home.Click("dress",3);
                    Check(window.TestMotion.Gear==(Wear.Hat|Wear.Scarf),"stack gear");
                    home.Click("feed");
                    Check(window.TestMotion.Action==Trick.Snack && Preferences.Load(file).Dogs[0].Affection==3,"snack and save");
                    home.Click("feed");
                    Check(Preferences.Load(file).Dogs[0].Affection==3,"no overlap");
                    home.Click("trick",3);Check(window.TestMotion.Action==Trick.Snack,"wink locked");
                }
                if(stage==19) {
                    var home=window.TestDen;
                    var view=(FrameworkElement)home.Content;
                    var image=new RenderTargetBitmap((int)view.ActualWidth,(int)view.ActualHeight,96,96,PixelFormats.Pbgra32);
                    image.Render(view);Save(image,"den");
                    for(int j=6;j<10;j++){
                        home.Click("trick",j);
                        Check(window.TestMotion.Action==Buddy.Tricks[j],"new action button");
                    }
                    home.Click("pet");home.Click("pet");home.Click("trick",3);
                    Check(window.TestMotion.Action==Trick.Wink && Preferences.Load(file).Dogs[0].Affection==5,"wink unlocked");
                    home.ToggleChat();
                    Check(!Preferences.Load(file).Chat && window.TestMotion.Bubble==null,"toggle quips");
                    home.Click("cycle");Check(window.TestMotion.Gear==Wear.None,"other wardrobe");
                    for(int i=1;i<Breed.All.Length;i++)home.Click("cycle");
                    Check(window.TestMotion.Gear==(Wear.Hat|Wear.Scarf),"recover wardrobe");
                    home.Click("reset");Check(window.TestMotion.Gear==Wear.None,"clear wardrobe");
                    window.TestPause();home.Click("feed");
                    Check(Preferences.Load(file).Dogs[0].Affection==5,"paused no reward");
                    home.Close();
                }
                if(stage==20) {
                    window.TestPause();
                    IntPtr pet=new System.Windows.Interop.WindowInteropHelper(window).Handle;
                    using(var probe=new System.Windows.Forms.Form()) {
                        probe.StartPosition=System.Windows.Forms.FormStartPosition.Manual;
                        probe.FormBorderStyle=System.Windows.Forms.FormBorderStyle.None;
                        probe.ShowInTaskbar=false;probe.Opacity=0;
                        var bounds=System.Windows.Forms.Screen.FromHandle(pet).Bounds;
                        probe.Bounds=bounds;
                        Check(FullScreen.CoversMonitor(probe.Handle,pet),"native borderless fullscreen");
                        probe.Width=bounds.Width/2;
                        Check(!FullScreen.CoversMonitor(probe.Handle,pet),"native partial screen");
                    }
                    window.TestMotion.Chat=true;
                    window.TestDisplay(true);
                    Check(!window.IsVisible && !window.TestListening,"full screen hide");
                    window.TestBell(Bell.Water);
                    Check(window.TestMotion.Bubble==null,"defer while fullscreen");
                    window.TestDisplay(false);
                    window.TestBell(Bell.None);
                    Check(window.TestMotion.Bubble=="喝口水吧！","deliver after fullscreen");
                    Check(window.IsVisible && window.TestListening,"full screen restore");
                    window.Hide();window.TestDisplay(true);window.TestDisplay(false);
                    Check(!window.IsVisible,"preserve tray hide");
                    window.Show();
                    for(int i=0;i<7;i++){
                        var record=window.TestRoutine.Week[i];
                        record.Keys=new[]{1460,2681,1890,3264,1374,2194,1582}[i];
                        record.Clicks=290+i*97;record.Tomatoes=i/2;
                    }
                    window.TestOpenDesk();
                }
                if(stage==21) {
                    var panel=window.TestDesk;
                    Check(panel.IsVisible && window.TestRoutine.Stage==Phase.Ready,"desk ready");
                    panel.TestPick(1);Check(panel.TestKeys==2681.ToString("N0"),"select day");panel.TestPick(6);
                    panel.TestStart();panel.TestWater(true);
                    Check(window.TestRoutine.Stage==Phase.Work && Preferences.Load(file).Water,"desk actions");
                }
                if(stage==22) {
                    var panel=window.TestDesk;
                    var view=(FrameworkElement)panel.Content;
                    var image=new RenderTargetBitmap((int)view.ActualWidth,(int)view.ActualHeight,96,96,PixelFormats.Pbgra32);
                    image.Render(view);Save(image,"desk");
                    panel.TestStart();Check(window.TestRoutine.Paused && window.TestMotion.TimerPaused,"desk pause");
                    panel.TestStart();panel.Close();
                    Check(window.TestRoutine.Stage==Phase.Work && !window.TestRoutine.Paused && window.TestMotion.Stamp!=null,"timer survives closing");
                }
                if(stage==23) {
                    window.TestOpenDesk();window.TestDesk.TestStop();window.TestDesk.TestWater(false);
                    Check(window.TestRoutine.Stage==Phase.Ready && !Preferences.Load(file).Water && window.TestMotion.Stamp==null,"desk stop");
                    window.TestDesk.Close();
                }
                if(stage==24) {
                    var origin=new Point(window.Left,window.Top);
                    var area=window.TestArea;
                    window.TestNap();Check(window.TestMotion.Idle==45,"nap shortcut");
                    window.TestDock(0.5);
                    Check(window.Top>origin.Y && window.Top+window.Height<area.Bottom,"glide to edge");
                    window.TestDock(1);
                    Check(Math.Abs(window.Top+window.Height-area.Bottom)<1.1,"physical taskbar boundary");
                    window.TestDock(0);
                    Check(window.Left==origin.X && window.Top==origin.Y,"restore exact position");
                    window.TestDock(1);window.TestPause();
                    Check(window.Top==origin.Y && window.TestMotion.Nap==0,"pause restores position");
                    window.TestPause();window.TestDock(1);window.TestDisplay(true);
                    Check(window.Top==origin.Y && !window.IsVisible,"fullscreen while asleep");
                    window.TestDisplay(false);
                    window.TestMenuRequest();
                }
                if(stage==25) {
                    System.Windows.Controls.MenuItem support=null;
                    foreach(object entry in window.TestMenu.Items){
                        var item=entry as System.Windows.Controls.MenuItem;
                        if(item!=null && (string)item.Header=="请作者喝咖啡…")support=item;
                    }
                    Check(support!=null,"support menu entry");
                    window.TestMenu.IsOpen=false;
                    support.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.MenuItem.ClickEvent));
                }
                if(stage==26) {
                    var panel=window.TestCoffee;
                    Check(panel!=null && panel.IsVisible,"support window");
                    var view=(FrameworkElement)panel.Content;
                    var image=new RenderTargetBitmap((int)view.ActualWidth,(int)view.ActualHeight,96,96,PixelFormats.Pbgra32);
                    image.Render(view);Save(image,"coffee");
                    panel.TestToast();
                    Check(window.TestMotion.LoveAge==0 && window.TestMotion.Bubble=="碰杯，汪！","local toast");
                    panel.Close();
                }
                if(stage==27) {
                    Check(window.TestCoffee==null,"close support window");
                    window.TestWalk();
                    Check(window.TestMotion.Trip!=null,"start strolling");
                }
                if(stage==28) {
                    var m=window.TestMotion;
                    window.TestWalk();
                    var start=m.Trip.Home;
                    for(int n=0;n<65;n++)window.TestTravel(0.02,new Point(700,200),0);
                    Check(Math.Abs(window.Left-start.X)>10 && Math.Abs(window.Top+window.Height-window.TestArea.Bottom)<1,"real window on taskbar");
                    m.Type();window.TestTravel(0.02,new Point(700,200),0);
                    Check(m.Trip==null && window.Left==start.X && window.Top==start.Y,"typing restores window");
                    window.TestWalk();window.TestRoaming();window.TestWalk();
                    Check(m.Trip==null && !Preferences.Load(file).Roam,"no movement when fixed");
                    window.TestRoaming();
                    var area=window.TestArea;
                    var target=new Point(area.Right-80,area.Top+125);
                    m.Time+=15;m.Idle=0;
                    window.TestTravel(0.02,target,110);
                    Check(m.Trip!=null && m.Trip.Chase,"fast cursor starts chase");
                    window.TestPause();Check(m.Trip==null && window.Left==start.X && window.Top==start.Y,"cancel via pause");window.TestPause();
                    window.TestGrab(new Point(100,100));window.TestCarry(new Point(101,101));
                    Check(!m.Held,"click slop");
                    window.TestCarry(new Point(201,40));
                    Check(m.Held && Math.Abs(window.Left-start.X-101)<1,"carried");
                    window.TestDrop(false);
                    Check(!m.Held && window.Left==start.X && window.Top==start.Y,"capture loss");
                    window.TestGrab(new Point(100,100));window.TestCarry(new Point(210,45));window.TestDrop(true);
                    var p=Preferences.Load(file);
                    Check(m.DropAge==0 && p.Left==window.Left && p.TopEdge==window.Top,"drop saved");
                }
                if(stage==29) {
                    Check(!window.TestMotion.Held && window.TestMotion.DropAge>0,"landing progresses");
                    foreach(Game mode in new[]{Game.Fetch,Game.Butterfly}){
                        window.TestGame(mode);
                        for(int j=0;j<45;j++)window.TestTravel(.02,new Point(),0);
                        Check(window.TestField && window.TestMotion.Trip.GameMode==mode,"toy window click through");
                        window.TestMotion.Type();window.TestTravel(.02,new Point(),0);
                        Check(!window.TestField && window.TestMotion.Trip==null,"toy window cleanup");
                    }
                    timer.Stop();window.Close();
                }
                stage++;
            } catch(Exception ex) {
                Console.Error.WriteLine(ex);status=1;timer.Stop();window.Close();
            }
        };
        timer.Start();app.Run(window);Check(stage==30,"complete");return status;
    }
    static void Save(BitmapSource image,string name) {
        var encoder=new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(image));
        using(var file=File.Create(name+".png"))encoder.Save(file);
    }
    static void Samples() {
        Save(Ink.Image(2160,1530,0.54,delegate(DrawingContext dc) {
            dc.DrawRectangle(Ink.B("#FFF5E4/#F5DCBD"),null,new Rect(0,0,2160,1530));
            for(int i=0;i<12;i++) {
                dc.PushTransform(new TranslateTransform(540*(i%4),510*(i/4)));
                var m=new Motion {Dog=(Pup)new[]{9,0,1,3,4,2,7,6,8,5,9,0}[i]};
                m.Gear=(Wear)new[]{0,4,8,0,0,2,0,0,0,8,0,0}[i];
                Step(m,0.86);
                if(i<2) {
                    m.Trip=new Outing(new Point(0,0),new Rect(0,0,1920,1000),260,245,false,1);
                    m.Trip.Facing=i==0?1:-1;m.Trip.Steps=i==0?1.1:3.2;m.Trip.Speed=1;
                } else if(i<4) {
                    m.LiftPet();m.Swing=-15;
                    if(i==3){m.Land();Step(m,0.22);}
                } else {
                    m.Play(new[]{Trick.Tumble,Trick.Scratch,Trick.Spin,Trick.Cuddle,Trick.Spin,Trick.Tumble,Trick.Spin,Trick.Cuddle}[i-4]);
                    Step(m,new[]{0.91,0.69,0.87,0.65,0.69,0.53,0.5,1.77}[i-4]);
                }
                new Ink(dc,m).Draw();dc.Pop();
            }
        }),"walk");
        Save(Ink.Image(2160,1530,0.52,delegate(DrawingContext dc) {
            dc.DrawRectangle(Ink.B("#FFF6E4"),null,new Rect(0,0,2160,1530));
            for(int i=0;i<4;i++)for(int row=0;row<3;row++){
                dc.PushTransform(new TranslateTransform(540*i,510*row));
                var m=new Motion {Dog=(Pup)(6+i),Idle=2,MouseMix=1};
                if(row==1) {
                    m.Gear=(Wear)new[]{2,4,8,1}[i];
                    if(i==0){m.Play(Trick.Snack);Step(m,0.64);}
                    if(i==1){m.Type(KeyFace.Locate(30));Step(m,0.08);}
                    if(i==2){m.Play(Trick.Wave);Step(m,0.92);}
                    if(i==3){m.Play(Trick.Stretch);Step(m,0.88);}
                }
                if(row==2)Step(m,49);
                new Ink(dc,m).Draw();dc.Pop();
            }
        }),"newcomers");
        Save(Ink.Image(2700,1000,0.53,delegate(DrawingContext dc) {
            dc.DrawRectangle(Ink.B("#ACCAD8/#F7DEB8"),null,new Rect(0,0,2700,1000));
            for(int i=0;i<Breed.All.Length;i++) {
                dc.PushTransform(new TranslateTransform(540*(i%5),500*(i/5)-78));
                var m=new Motion {Dog=(Pup)i,Gear=(Wear)new[]{0,2,0,8,4,0,2,0,4,0}[i],MouseMix=1};
                Step(m,49);new Ink(dc,m).Draw();
                dc.DrawRectangle(Ink.B("#EAEFF6"),null,new Rect(0,510,540,68));
                dc.DrawRectangle(Ink.B("#FFFCFF"),null,new Rect(0,510,540,2));
                dc.Pop();
            }
        }),"nap");
        Save(Ink.Image(1620,1020,0.72,delegate(DrawingContext dc) {
            dc.DrawRectangle(Ink.B("#FDF1DE"),null,new Rect(0,0,1620,1020));
            for(int i=0;i<6;i++) {
                dc.PushTransform(new TranslateTransform(540*(i%3),510*(i/3)));
                var m=new Motion {Dog=(Pup)i,Gear=(Wear)new[]{1,2,4,8,15,6}[i],MouseMix=1};
                m.Play(new[]{Trick.Wave,Trick.Wink,Trick.Snack,Trick.Lick,Trick.Stretch,Trick.Yawn}[i]);
                Step(m,i==2?0.68:0.94);new Ink(dc,m).Draw();dc.Pop();
            }
        }),"companions");
        Save(Ink.Image(1620,1020,0.68,delegate(DrawingContext dc) {
            dc.DrawRectangle(Ink.B("#FFF8EE"),null,new Rect(0,0,1620,1020));
            for(int i=0;i<6;i++) {
                dc.PushTransform(new TranslateTransform(540*(i%3),510*(i/3)));
                var m=new Motion {Dog=(Pup)i,Idle=2,MouseMix=1};
                if(i==2 || i==5) {m.Type(KeyFace.Locate(30));Step(m,0.14);}
                m.Type(KeyFace.Locate(new[]{30,28,25,57,2,38}[i]));Step(m,0.08);
                new Ink(dc,m).Draw();dc.Pop();
            }
        }),"typing");
        Save(Ink.Image(2700,1020,0.6,delegate(DrawingContext dc) {
            dc.DrawRectangle(Ink.B("#FFF8EE"),null,new Rect(0,0,2700,1020));
            for(int i=0;i<Breed.All.Length;i++) {
                dc.PushTransform(new TranslateTransform(540*(i%5),510*(i/5)));
                var m=new Motion {Dog=(Pup)i,Idle=2,MouseMix=1,X=i==5?0.76:i==3?0.59:0.28,Y=i==5?0.8:-0.1};
                new Ink(dc,m).Draw();
                dc.Pop();
            }
        }),"preview");
        Save(Ink.Image(1620,1020,0.65,delegate(DrawingContext dc) {
            dc.DrawRectangle(Ink.B("#7F9CB8"),null,new Rect(0,0,1620,1020));
            for(int i=0;i<6;i++) {
                dc.PushTransform(new TranslateTransform(540*(i%3),510*(i/3)));
                var m=new Motion {Dog=(Pup)i,Idle=2,MouseMix=1,X=0.4,Y=-0.25};
                if(i==0){m.Type();Step(m,0.04);}
                if(i==1){m.Stroke();Step(m,0.34);}
                if(i==2)Step(m,48);
                if(i==3){for(int k=0;k<12;k++){m.Type();Step(m,0.06);}}
                if(i==4){m.Headphones=true;m.Beat=0.8;}
                if(i==5){m.Click(false);Step(m,0.04);}
                new Ink(dc,m).Draw();dc.Pop();
            }
        }),"actions");
        Save(Ink.Image(1620,510,0.65,delegate(DrawingContext dc) {
            dc.DrawRectangle(Ink.B("#FFF8EE"),null,new Rect(0,0,1620,510));
            for(int i=0;i<3;i++) {
                dc.PushTransform(new TranslateTransform(540*i,0));
                var m=new Motion {Dog=(Pup)(2*i),Idle=1,MouseMix=1};
                m.Change((Pup)(2*i+1),true);Step(m,0.58);
                new Ink(dc,m).Draw();dc.Pop();
            }
        }),"meet");
        var icon=Ink.Image(64,64,4,delegate(DrawingContext dc){
            dc.PushTransform(new TranslateTransform(32,39));
            dc.PushTransform(new ScaleTransform(0.17,0.17));
            new Ink(dc,new Motion()).Head();dc.Pop();dc.Pop();
        });
        var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(icon));
        using(var data=new MemoryStream()) {
            png.Save(data);
            using(var writer=new BinaryWriter(File.Create("PawPaw.ico"))) {
                writer.Write(new byte[]{0,0,1,0,1,0,0,0,0,0,1,0,32,0});
                writer.Write((int)data.Length);writer.Write(22);writer.Write(data.ToArray());
            }
        }
    }
    [STAThread]
    public static int Main(string[] args) {
        try {
            if(args.Length>0 && args[0]=="--ui") {
                int status=TestUI();Console.WriteLine("UI checks "+count);return status;
            }
            Verify();Samples();Console.WriteLine("Motion and settings checks "+count);return 0;
        }
        catch(Exception ex){Console.Error.WriteLine(ex);return 1;}
    }
}
#endif
