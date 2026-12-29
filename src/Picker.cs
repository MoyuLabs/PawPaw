using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Controls.Primitives;
using System.Windows.Media.Imaging;

sealed class Picker : Window {
    readonly Button[] cards=new Button[Breed.All.Length];
    readonly Image[] portraits=new Image[Breed.All.Length];
    readonly TextBlock[] progress=new TextBlock[Breed.All.Length];
    readonly Action<Pup> pick;
    readonly TextBlock hint;
    readonly Buddy[] pack;
    int selected=-1;
    static TextBlock Label(string text,int size,bool bold,string color) {
        return new TextBlock {Text=text,FontSize=size,FontWeight=bold?FontWeights.Bold:FontWeights.Normal,
            Foreground=Ink.B(color),TextAlignment=TextAlignment.Center,VerticalAlignment=VerticalAlignment.Center,
            Margin=new Thickness(0,2,0,2)};
    }
    static BitmapSource Portrait(int i,Wear gear) {
        var m=new Motion {Dog=(Pup)i,Gear=gear,Idle=2,MouseMix=1,X=i==5?0.76:0.28,Y=i==5?0.8:-0.1};
        return Ink.Image(540,510,0.66,delegate(DrawingContext dc){new Ink(dc,m).Draw();});
    }
    public void UpdateOutfit(int i,Wear gear){portraits[i].Source=Portrait(i,gear);}
    public Picker(Window owner,Pup current,Action<Pup> request,Buddy[] dogs,Action care) {
        pack=dogs;pick=request;Owner=owner;Icon=owner.Icon;Title="PawPaw  ·  狗狗图鉴";
        WindowStartupLocation=WindowStartupLocation.CenterScreen;SizeToContent=SizeToContent.WidthAndHeight;
        ResizeMode=ResizeMode.NoResize;Background=Ink.B("#FFF7EA");FontFamily=new FontFamily("Microsoft YaHei UI");
        int columns=SystemParameters.WorkArea.Width>=945?5:SystemParameters.WorkArea.Width>=605?3:2;
        var body=new StackPanel {Width=columns*174,Margin=new Thickness(16,16,16,12)};
        Content=new ScrollViewer {Content=body,Background=Background,MaxHeight=SystemParameters.WorkArea.Height-62,
            VerticalScrollBarVisibility=ScrollBarVisibility.Auto,HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled};
        var header=new DockPanel {Margin=new Thickness(7,0,6,10)};
        var detail=Den.Tile("装扮与陪伴   ›",delegate {Close();care();});
        detail.Width=123;detail.Background=detail.BorderBrush=Ink.B("#247A68");detail.Foreground=Brushes.White;
        detail.VerticalAlignment=VerticalAlignment.Center;DockPanel.SetDock(detail,Dock.Right);header.Children.Add(detail);
        var title=new StackPanel();
        var heading=Label("狗狗图鉴",23,true,"#48271F");heading.TextAlignment=TextAlignment.Left;title.Children.Add(heading);
        hint=Label("",13,false,"#795244");hint.TextAlignment=TextAlignment.Left;hint.TextWrapping=TextWrapping.Wrap;
        title.Children.Add(hint);header.Children.Add(title);body.Children.Add(header);
        var grid=new UniformGrid {Columns=columns,Margin=new Thickness(0,0,0,7)};
        body.Children.Add(grid);
        for(int i=0;i<cards.Length;i++){
            int j=i;
            var breed=Breed.All[i];
            var stack=new StackPanel {Width=138};
            var line=new DockPanel();
            var no=Label((i+1).ToString("00"),13,true,"#9A755C");no.FontFamily=new FontFamily("Segoe UI");
            DockPanel.SetDock(no,Dock.Left);line.Children.Add(no);
            progress[i]=Label("",12,false,"#A54A37");progress[i].TextAlignment=TextAlignment.Right;
            line.Children.Add(progress[i]);stack.Children.Add(line);
            var art=portraits[i]=new Image {Source=Portrait(i,(Wear)dogs[i].Outfit),Width=138,Height=130};
            RenderOptions.SetBitmapScalingMode(art,BitmapScalingMode.HighQuality);
            stack.Children.Add(art);
            stack.Children.Add(Label(breed.Name,16,true,"#42271E"));
            stack.Children.Add(Label(breed.Blurb,12,false,"#835E52"));
            var tile=Den.Tile(stack,delegate {Choose(j);});
            tile.Height=224;tile.Margin=new Thickness(5);
            System.Windows.Automation.AutomationProperties.SetName(tile,breed.Name);
            cards[i]=tile;grid.Children.Add(tile);
        }
        var footer=Label("点击卡片切换，或按 1–9 和 0 选择第 1–10 只。双击桌宠也能换下一只。",12,false,"#765443");
        footer.TextWrapping=TextWrapping.Wrap;body.Children.Add(footer);
        PreviewKeyDown+=delegate(object o,KeyEventArgs e) {
            if(e.Key==Key.Escape){Close();return;}
            if(Keyboard.Modifiers!=ModifierKeys.None || e.IsRepeat)return;
            int n=Digit(e.Key);
            if(n>=0 && n<cards.Length){Choose(n);e.Handled=true;}
        };
        Mark((int)current);
        Loaded+=delegate {cards[selected].BringIntoView();};
    }
    internal static int Digit(Key key) {
        int n=key>=Key.NumPad0 && key<=Key.NumPad9?(int)key-(int)Key.NumPad0:(int)key-(int)Key.D0;
        return n<0 || n>9?-1:(n+9)%10;
    }
    internal void Choose(int i) {pick((Pup)i);}
    public void Mark(int i) {
        bool changed=selected!=i;selected=i;
        for(int j=0;j<cards.Length;j++){
            cards[j].BorderBrush=Ink.B(j==i?"#288477":"#EBD8C3");
            cards[j].Background=Ink.B(j==i?"#E0F5E9":"#FFFEF8");
            progress[j].Text=j==i?"陪伴中  ♥ "+pack[j].Affection:"♥ "+pack[j].Affection;
        }
        var active=pack[i];
        hint.Text=Breed.All[i].Name+"  ·  "+Buddy.Ranks[active.Level]+"  ·  已陪伴 "+(int)(active.Seconds/60)+" 分钟";
        if(changed && IsLoaded)cards[i].BringIntoView();
    }
}
