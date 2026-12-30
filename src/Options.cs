using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Controls;
using System.Windows.Media;

sealed class Options : Window {
    readonly CheckBox keys,top,economy,full,stats,launch,dockNap,roam,chase;
    readonly ComboBox size;
    readonly Image picture;
    int breed=-1,outfit=-1;
    bool previewKeys,updating;
    static TextBlock Text(string text,int size,string color,bool heavy=false) {
        return new TextBlock {Text=text,FontSize=size,Foreground=Ink.B(color),TextWrapping=TextWrapping.Wrap,
            FontWeight=heavy?FontWeights.Bold:FontWeights.Normal,LineHeight=size*1.55};
    }
    static StackPanel Card(Panel body) {
        var panel=new StackPanel();
        body.Children.Add(new Border {Child=panel,Background=Ink.B("#FFFEFA"),CornerRadius=new CornerRadius(15),
            Padding=new Thickness(18,12,18,14),Margin=new Thickness(0,10,0,0),BorderBrush=Ink.B("#EDDCC8"),BorderThickness=new Thickness(1)});
        return panel;
    }
    static CheckBox Choice(Panel panel,string title,Action toggle) {
        var option=new CheckBox {Content=title,FontSize=15,FontWeight=FontWeights.SemiBold,Cursor=Cursors.Hand,
            Padding=new Thickness(7,0,0,0),VerticalContentAlignment=VerticalAlignment.Center,
            Foreground=Ink.B("#43251E"),Margin=new Thickness(0,5,0,6)};
        option.Click+=delegate {toggle();};
        panel.Children.Add(option);return option;
    }
    public Options(Window owner,Preferences prefs,string[] sizes,Action onKeys,Action onTop,Action onEconomy,Action<int> resize,
        Action onFull,Action onStats,AutoLaunch startup,Action onDockNap,Action onRoam,Action onChase) {
        Owner=owner;Icon=owner.Icon;Title="PawPaw  ·  设置与隐私";
        WindowStartupLocation=WindowStartupLocation.CenterScreen;SizeToContent=SizeToContent.WidthAndHeight;
        ResizeMode=ResizeMode.NoResize;Background=Ink.B("#FFF6E7");FontFamily=new FontFamily("Microsoft YaHei UI");
        var body=new StackPanel {Width=378,Margin=new Thickness(20,9,20,18)};
        Content=new ScrollViewer {Content=body,Background=Background,MaxHeight=SystemParameters.WorkArea.Height-64,
            VerticalScrollBarVisibility=ScrollBarVisibility.Auto,HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled};
        var header=new DockPanel {LastChildFill=true,Margin=new Thickness(6,0,3,0)};
        picture=new Image {Width=118,Height=112};RenderOptions.SetBitmapScalingMode(picture,BitmapScalingMode.HighQuality);
        DockPanel.SetDock(picture,Dock.Right);header.Children.Add(picture);
        var title=new StackPanel {VerticalAlignment=VerticalAlignment.Center};
        title.Children.Add(Text("PawPaw",28,"#48271F",true));
        title.Children.Add(Text("1.5.5   /   设置会自动保存",13,"#855B45"));
        header.Children.Add(title);body.Children.Add(header);
        var activity=Card(body);
        roam=Choice(activity,"自由活动",onRoam);
        activity.Children.Add(Text("闲下来沿任务栏散步，打字时回到原位。关闭后固定在你拖放的位置，打盹设置单独生效。",13,"#725142"));
        chase=Choice(activity,"快速移动鼠标时追着跑",onChase);
        var sync=Card(body);
        keys=Choice(sync,"按键浮字",onKeys);
        sync.Children.Add(Text("开启时，狗爪拍向对应按键，键名短暂浮起。关闭后双爪交替轻拍，隐藏键名和实际键位。",13,"#725142"));
        sync.Children.Add(new Border {Child=Text("输密码或共享屏幕前请关闭浮字。网页和部分应用的密码框可能仍会显示按键。",13,"#923E1C",true),
            Margin=new Thickness(0,9,0,0),CornerRadius=new CornerRadius(8),Padding=new Thickness(10,7,10,7),Background=Ink.B("#FFEDDA")});
        stats=Choice(sync,"统计每日键鼠次数",onStats);
        stats.Margin=new Thickness(0,13,0,5);
        sync.Children.Add(Text("本机只保留近七天的每日次数和完成的番茄数。暂停互动或隐藏时停止键鼠统计。",13,"#725142"));
        var display=Card(body);
        var row=new DockPanel {LastChildFill=true,Margin=new Thickness(0,1,0,7)};
        size=new ComboBox {ItemsSource=sizes,Width=110,FontSize=14,Padding=new Thickness(9,4,6,4)};
        size.SelectionChanged+=delegate {if(!updating && size.SelectedIndex>=0)resize(size.SelectedIndex);};
        DockPanel.SetDock(size,Dock.Right);row.Children.Add(size);
        var label=Text("桌宠大小",15,"#43251E",true);label.VerticalAlignment=VerticalAlignment.Center;
        row.Children.Add(label);display.Children.Add(row);
        top=Choice(display,"始终置顶",onTop);
        full=Choice(display,"全屏时自动隐藏",onFull);
        launch=Choice(display,"开机自启（登录 Windows 后）",delegate {
            if(!startup.Set(launch.IsChecked==true)){
                launch.IsChecked=startup.Enabled;
                MessageBox.Show(this,"无法更改登录启动项，请检查启动文件夹权限或是否有同名快捷方式。","PawPaw");
            }
        });
        launch.IsChecked=startup.Enabled;
        economy=Choice(display,"省电模式",onEconomy);
        display.Children.Add(Text("降低互动时的刷新频率。",13,"#725142"));
        dockNap=Choice(display,"趴在任务栏上打盹",onDockNap);
        display.Children.Add(Text("闲置 45 秒后，小狗会趴到当前屏幕的任务栏上沿。移动鼠标或敲键盘，它就回到原位。",13,"#725142"));
        var help=Text("拖动可移动，双击换狗狗，摸头冒爱心。点击托盘图标可取消鼠标穿透。暂停或隐藏会停止互动。\n\n程序不联网，不保存按键内容或鼠标轨迹。音乐耳机只读取播放音量，不录音。",12,"#795544");
        help.Margin=new Thickness(5,14,5,2);body.Children.Add(help);
        PreviewKeyDown+=delegate(object sender,KeyEventArgs e){if(e.Key==Key.Escape && !size.IsDropDownOpen)Close();};
        Refresh(prefs);
    }
    public void Refresh(Preferences prefs) {
        updating=true;
        keys.IsChecked=prefs.ShowKeys;top.IsChecked=prefs.Top;economy.IsChecked=prefs.Economy;
        full.IsChecked=prefs.HideOnFull;stats.IsChecked=prefs.CountInput;
        dockNap.IsChecked=prefs.DockNap;
        roam.IsChecked=prefs.Roam;chase.IsEnabled=prefs.Roam;chase.IsChecked=prefs.Chase;
        size.SelectedIndex=prefs.Size;updating=false;
        if(breed==prefs.Breed && previewKeys==prefs.ShowKeys && outfit==prefs.Dogs[prefs.Breed].Outfit)return;
        breed=prefs.Breed;previewKeys=prefs.ShowKeys;outfit=prefs.Dogs[breed].Outfit;
        var pose=new Motion {Dog=(Pup)breed,ShowKeys=previewKeys,Gear=(Wear)outfit};
        pose.Type(KeyFace.Locate(30));pose.Step(0.09,0,0,0,0,false,0);
        picture.Source=Ink.Image(540,510,1,delegate(DrawingContext dc){new Ink(dc,pose).Draw();});
    }
#if TEST
    public void TestToggle(){keys.RaiseEvent(new RoutedEventArgs(CheckBox.ClickEvent));}
    public void TestFull(){full.RaiseEvent(new RoutedEventArgs(CheckBox.ClickEvent));}
    public void TestStats(){stats.RaiseEvent(new RoutedEventArgs(CheckBox.ClickEvent));}
    public void TestDock(){dockNap.RaiseEvent(new RoutedEventArgs(CheckBox.ClickEvent));}
    public void TestRoam(){roam.RaiseEvent(new RoutedEventArgs(CheckBox.ClickEvent));}
    public void TestChase(){chase.RaiseEvent(new RoutedEventArgs(CheckBox.ClickEvent));}
    public void TestLaunch(bool on){launch.IsChecked=on;launch.RaiseEvent(new RoutedEventArgs(CheckBox.ClickEvent));}
#endif
}
