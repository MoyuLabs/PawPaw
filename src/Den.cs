using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

// Per-dog wardrobe, bond and unlocked activities.
sealed class Den : Window {
    readonly TextBlock name=Text("",23,true),rank=Text("",13,true,"#237969"),
        score=Text("",13,true),next=Text("",12,false,"#885D43"),status=Text("",12,false,"#7F5A46");
    readonly Border fill=new Border {Background=Ink.B("#E97945"),CornerRadius=new CornerRadius(5),HorizontalAlignment=HorizontalAlignment.Left};
    readonly Image dog=new Image {Width=156,Height=148};
    readonly Button[] outfits=new Button[4],tricks=new Button[Buddy.Tricks.Length];
    readonly Button snack,pat,reset,cycle;
    readonly CheckBox chat;
    int shown=-1,worn=-1;
    static TextBlock Text(string title,double size,bool bold=false,string color="#49291F") {
        return new TextBlock {Text=title,FontSize=size,FontWeight=bold?FontWeights.Bold:FontWeights.Normal,
            Foreground=Ink.B(color),VerticalAlignment=VerticalAlignment.Center};
    }
    internal static Button Tile(object content,Action run) {
        var border=new FrameworkElementFactory(typeof(Border));
        border.SetValue(Border.CornerRadiusProperty,new CornerRadius(11));
        border.SetValue(Border.BackgroundProperty,new TemplateBindingExtension(Button.BackgroundProperty));
        border.SetValue(Border.BorderBrushProperty,new TemplateBindingExtension(Button.BorderBrushProperty));
        border.SetValue(Border.BorderThicknessProperty,new Thickness(1.5));
        var center=new FrameworkElementFactory(typeof(ContentPresenter));
        center.SetValue(HorizontalAlignmentProperty,HorizontalAlignment.Center);
        center.SetValue(VerticalAlignmentProperty,VerticalAlignment.Center);
        border.AppendChild(center);
        var btn=new Button {Content=content,Margin=new Thickness(3),Height=38,Cursor=Cursors.Hand,FontSize=13,
            FontWeight=FontWeights.SemiBold,Foreground=Ink.B("#4F2A21"),Background=Ink.B("#FFFEF8"),
            BorderBrush=Ink.B("#EBD8C0"),Template=new ControlTemplate(typeof(Button)){VisualTree=border}};
        btn.MouseEnter+=delegate {btn.Opacity=0.76;};
        btn.MouseLeave+=delegate {btn.Opacity=1;};
        btn.Click+=delegate {run();};return btn;
    }
    static StackPanel Section(Panel body,string text,UIElement extra=null) {
        var section=new StackPanel {Margin=new Thickness(0,12,0,0)};
        var title=new DockPanel {Margin=new Thickness(5,0,3,5)};
        if(extra!=null){DockPanel.SetDock(extra,Dock.Right);title.Children.Add(extra);}
        title.Children.Add(Text(text,16,true));section.Children.Add(title);body.Children.Add(section);
        return section;
    }
    public Den(Window owner,Action<Wear> dress,Action<Trick> act,Action pet,Action talk,Action change) {
        Owner=owner;Icon=owner.Icon;Title="PawPaw  ·  装扮与陪伴";
        WindowStartupLocation=WindowStartupLocation.CenterScreen;SizeToContent=SizeToContent.WidthAndHeight;
        ResizeMode=ResizeMode.NoResize;Background=Ink.B("#FFF7EA");FontFamily=new FontFamily("Microsoft YaHei UI");
        var body=new StackPanel {Width=426,Margin=new Thickness(18,16,18,15)};
        Content=new ScrollViewer {Content=body,Background=Background,MaxHeight=SystemParameters.WorkArea.Height-62,
            VerticalScrollBarVisibility=ScrollBarVisibility.Auto,HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled};
        var hero=new DockPanel {Margin=new Thickness(6,4,17,9)};
        body.Children.Add(new Border {CornerRadius=new CornerRadius(19),Child=hero,Background=Ink.B("#FFF0CC/#FFE3B9")});
        RenderOptions.SetBitmapScalingMode(dog,BitmapScalingMode.HighQuality);
        DockPanel.SetDock(dog,Dock.Left);hero.Children.Add(dog);
        var info=new StackPanel {Margin=new Thickness(9,0,0,0),VerticalAlignment=VerticalAlignment.Center};
        hero.Children.Add(info);
        var heading=new DockPanel();
        cycle=Tile("换一只  ›",change);cycle.Width=79;cycle.Height=29;cycle.Margin=new Thickness(0);
        DockPanel.SetDock(cycle,Dock.Right);heading.Children.Add(cycle);heading.Children.Add(name);info.Children.Add(heading);
        var metrics=new DockPanel {Margin=new Thickness(0,10,0,6)};
        DockPanel.SetDock(score,Dock.Right);metrics.Children.Add(score);metrics.Children.Add(rank);info.Children.Add(metrics);
        info.Children.Add(new Border {Child=fill,Height=9,Background=Ink.B("#FFFCED"),CornerRadius=new CornerRadius(5)});
        next.Margin=new Thickness(0,6,0,0);info.Children.Add(next);
        var actions=new UniformGrid {Columns=2,Margin=new Thickness(0,7,0,0)};
        snack=Tile("喂骨头    +3",delegate{act(Trick.Snack);});snack.Background=snack.BorderBrush=Ink.B("#237C6C");snack.Foreground=Brushes.White;
        pat=Tile("摸摸头    +1",pet);actions.Children.Add(snack);actions.Children.Add(pat);body.Children.Add(actions);
        reset=Tile("卸下全部",delegate {dress(Wear.None);});reset.Width=80;reset.Height=28;reset.Margin=new Thickness(0);
        var shelf=Section(body,"小衣橱",reset);
        var wardrobe=new UniformGrid {Columns=4};shelf.Children.Add(wardrobe);
        string[] labels={"墨镜","蝴蝶结","贝雷帽","小围巾"};
        for(int i=0;i<4;i++) {
            var item=(Wear)(1<<i);
            var stack=new StackPanel();
            var pic=new Image {Source=Ink.ItemPicture(item),Width=76,Height=48};RenderOptions.SetBitmapScalingMode(pic,BitmapScalingMode.HighQuality);
            stack.Children.Add(pic);
            var caption=Text(labels[i],13,true);caption.TextAlignment=TextAlignment.Center;stack.Children.Add(caption);
            var button=outfits[i]=Tile(stack,delegate {dress(item);});button.Height=83;
            System.Windows.Automation.AutomationProperties.SetName(button,labels[i]);
            wardrobe.Children.Add(button);
        }
        var activities=Section(body,"动作",Text("好感度越高，动作越多",12,false,"#865745"));
        var grid=new UniformGrid {Columns=3};activities.Children.Add(grid);
        var extra=new UniformGrid {Columns=4};
        activities.Children.Add(extra);
        for(int i=0;i<tricks.Length;i++){
            var trick=Buddy.Tricks[i];
            tricks[i]=Tile(Buddy.Names[(int)trick],delegate {act(trick);});
            (trick>=Trick.Tumble?extra:grid).Children.Add(tricks[i]);
        }
        chat=new CheckBox {Content="随机气泡",VerticalContentAlignment=VerticalAlignment.Center,FontSize=14,FontWeight=FontWeights.SemiBold,
            Foreground=Ink.B("#48271F"),Padding=new Thickness(6,0,0,0),Cursor=Cursors.Hand};
        chat.Click+=delegate {talk();};
        var footer=new DockPanel {Margin=new Thickness(5,12,5,2)};
        DockPanel.SetDock(chat,Dock.Right);footer.Children.Add(chat);footer.Children.Add(status);body.Children.Add(footer);
        PreviewKeyDown+=delegate(object sender,KeyEventArgs e){if(e.Key==Key.Escape)Close();};
    }
    public void Refresh(Preferences prefs,bool paused) {
        int index=prefs.Breed;
        var buddy=prefs.Dogs[index];
        if(shown!=index || worn!=buddy.Outfit) {
            shown=index;worn=buddy.Outfit;name.Text=Breed.All[index].Name;
            var pose=new Motion {Dog=(Pup)index,Gear=(Wear)worn,MouseMix=1};
            dog.Source=Ink.Image(540,510,0.8,delegate(DrawingContext dc){new Ink(dc,pose).Draw();});
        }
        rank.Text=Buddy.Ranks[buddy.Level];
        score.Text="好感度 "+buddy.Affection;
        int goal=buddy.Level==3?0:Buddy.Goals[buddy.Level+1];
        fill.Width=goal==0?238:Math.Min(238,238.0*buddy.Affection/goal);
        next.Text=goal==0?"全部动作已解锁":"再攒 "+(goal-buddy.Affection)+" 点解锁「"+Buddy.Names[buddy.Level+4]+"」";
        chat.IsChecked=prefs.Chat;
        status.Text=paused?"继续互动后即可喂食和玩耍":"已陪伴 "+(int)(buddy.Seconds/60)+" 分钟   ·   每分钟好感度 +1";
        snack.IsEnabled=pat.IsEnabled=!paused;snack.Opacity=pat.Opacity=paused?0.55:1;
        reset.IsEnabled=worn!=0;reset.Foreground=Ink.B(worn==0?"#A78571":"#48271F");
        for(int i=0;i<4;i++) {
            bool on=(worn&(1<<i))!=0;
            outfits[i].Background=Ink.B(on?"#DDF5E9":"#FFFEF8");
            outfits[i].BorderBrush=Ink.B(on?"#288477":"#EBD8C0");
        }
        for(int i=0;i<tricks.Length;i++) {
            int need=Buddy.Need(Buddy.Tricks[i]);
            bool locked=buddy.Affection<need;
            tricks[i].Content=Buddy.Names[(int)Buddy.Tricks[i]]+(locked?" · "+need+" 点":"");
            tricks[i].IsEnabled=!paused && !locked;
            tricks[i].Background=Ink.B(locked?"#F4EADC":"#FFFEF8");
            tricks[i].Foreground=Ink.B(locked || paused?"#876D5B":"#4F2A21");
        }
    }
#if TEST
    internal void Click(string which,int i=0) {
        Button button=which=="feed"?snack:which=="pet"?pat:which=="dress"?outfits[i]:which=="cycle"?cycle:which=="reset"?reset:tricks[i];
        if(button.IsEnabled)button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
    }
    internal void ToggleChat(){chat.RaiseEvent(new RoutedEventArgs(CheckBox.ClickEvent));}
#endif
}
sealed partial class Ink {
    public static BitmapSource ItemPicture(Wear item) {
        return Image(152,96,1.5,delegate(DrawingContext dc) {
            var ink=new Ink(dc,new Motion());
            ink.At(76,48);
            switch(item) {
                case Wear.Glasses: ink.At(0,0,-8,0.50,0.50);ink.Shades();break;
                case Wear.Bow: ink.At(-69,94,-15,0.86,0.86);ink.Ribbon();break;
                case Wear.Hat: ink.At(20,78,0,0.62,0.62);ink.Beret();break;
                default: ink.At(0,-11,-7,0.57,0.57);ink.Scarf();break;
            }
            ink.End();ink.End();
        });
    }
}
