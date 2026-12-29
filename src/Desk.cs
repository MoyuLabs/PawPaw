using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

sealed class Desk : Window {
    const string Cocoa="#48271F",Muted="#805D48",Green="#187262",Orange="#E66940";
    readonly Routine routine;
    readonly Action<Action> apply;
    readonly TextBlock date=Label("",13,Muted),status=Label("",12,Muted),
        face=Label("",39,Cocoa,true),state=Label("",14,Green,true),drink=Label("",12,Muted);
    readonly Button[] days=new Button[7];
    readonly Border[] keys=new Border[7],clicks=new Border[7];
    readonly TextBlock[] ticks=new TextBlock[7],metrics=new TextBlock[3];
    readonly Button start,stop;
    readonly ComboBox plan,interval;
    readonly CheckBox water;
    readonly Border elapsed;
    int selected=6;
    bool active;
    DateTime day;
    static TextBlock Label(string text,double size,string color=Cocoa,bool bold=false) {
        return new TextBlock {Text=text,FontSize=size,VerticalAlignment=VerticalAlignment.Center,
            Foreground=Ink.B(color),FontWeight=bold?FontWeights.Bold:FontWeights.Normal};
    }
    static StackPanel Card(Panel body,string color) {
        var panel=new StackPanel();
        body.Children.Add(new Border {Background=Ink.B(color),CornerRadius=new CornerRadius(18),
            Padding=new Thickness(17,14,17,14),Margin=new Thickness(0,0,0,11),Child=panel});
        return panel;
    }
    static DockPanel Row(Panel body,UIElement left,UIElement right) {
        var row=new DockPanel();DockPanel.SetDock(right,Dock.Right);
        row.Children.Add(right);row.Children.Add(left);body.Children.Add(row);return row;
    }
    static ComboBox Choices(string[] entries,int value,Action<int> change) {
        var field=new ComboBox {ItemsSource=entries,SelectedIndex=value,Width=137,FontSize=13,
            VerticalAlignment=VerticalAlignment.Center,Padding=new Thickness(8,4,4,4)};
        field.SelectionChanged+=delegate{if(field.SelectedIndex>=0)change(field.SelectedIndex);};
        return field;
    }
    static Image IconArt(bool tomato) {
        var image=new Image {Width=tomato?76:45,Height=tomato?70:43,Source=Ink.DeskIcon(tomato),
            VerticalAlignment=VerticalAlignment.Center,Margin=new Thickness(0,0,11,0)};
        RenderOptions.SetBitmapScalingMode(image,BitmapScalingMode.HighQuality);return image;
    }
    public Desk(Window owner,Routine timer,Action<Action> command) {
        routine=timer;apply=command;
        var prefs=routine.Prefs;
        Owner=owner;Icon=owner.Icon;Title="PawPaw  ·  统计与番茄钟";
        WindowStartupLocation=WindowStartupLocation.CenterScreen;SizeToContent=SizeToContent.WidthAndHeight;
        ResizeMode=ResizeMode.NoResize;Background=Ink.B("#FFF5E5");FontFamily=new FontFamily("Microsoft YaHei UI");
        var body=new StackPanel {Width=430,Margin=new Thickness(17,16,17,12)};
        Content=new ScrollViewer {Content=body,Background=Background,MaxHeight=SystemParameters.WorkArea.Height-62,
            VerticalScrollBarVisibility=ScrollBarVisibility.Auto,HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled};
        var summary=Card(body,"#FFFEF9");
        Row(summary,Label("七日足迹",19,Cocoa,true),date);
        var stats=new UniformGrid {Columns=3,Margin=new Thickness(0,13,0,10)};
        summary.Children.Add(stats);
        string[] titles={"键盘敲击","鼠标点击","完成番茄"};
        string[] accents={"#C14925",Green,"#82568C"};
        for(int i=0;i<3;i++) {
            var line=new StackPanel();
            var label=Label(titles[i],12,accents[i],true);label.TextAlignment=TextAlignment.Center;
            line.Children.Add(label);
            metrics[i]=Label("",25,accents[i],true);metrics[i].FontFamily=new FontFamily("Segoe UI");
            line.Children.Add(new Viewbox {StretchDirection=StretchDirection.DownOnly,Height=34,Child=metrics[i]});
            stats.Children.Add(line);
        }
        var week=new UniformGrid {Columns=7};
        summary.Children.Add(week);
        for(int i=0;i<7;i++) {
            int index=i;
            var block=new StackPanel();
            var bars=new StackPanel {Height=54,Orientation=Orientation.Horizontal,HorizontalAlignment=HorizontalAlignment.Center};
            keys[i]=Bar(Orange);clicks[i]=Bar("#2A9480");
            bars.Children.Add(keys[i]);bars.Children.Add(clicks[i]);
            block.Children.Add(bars);
            ticks[i]=Label("",12,Muted);ticks[i].HorizontalAlignment=HorizontalAlignment.Center;
            ticks[i].Margin=new Thickness(0,4,0,0);block.Children.Add(ticks[i]);
            var tile=Den.Tile(block,delegate {selected=index;Refresh(active);});
            tile.Height=90;tile.Margin=new Thickness(2,0,2,0);days[i]=tile;week.Children.Add(tile);
        }
        status.Margin=new Thickness(3,9,0,0);summary.Children.Add(status);
        var focus=Card(body,"#FFE9D3");
        var plans=new string[Routine.WorkMinutes.Length];
        for(int i=0;i<plans.Length;i++)plans[i]=Routine.WorkMinutes[i]+" + "+Routine.RestMinutes[i]+" 分钟";
        plan=Choices(plans,prefs.Plan,delegate(int n){if(timer.Stage==Phase.Ready)apply(delegate {prefs.Plan=n;});});
        Row(focus,Label("番茄钟",19,Cocoa,true),plan);
        var row=new DockPanel {Margin=new Thickness(0,8,0,7)};
        row.Children.Add(IconArt(true));
        var time=new StackPanel {VerticalAlignment=VerticalAlignment.Center};
        face.FontFamily=new FontFamily("Segoe UI");time.Children.Add(face);
        state.Margin=new Thickness(1,-2,0,4);time.Children.Add(state);
        var controls=new StackPanel {Width=136,VerticalAlignment=VerticalAlignment.Center};
        start=Den.Tile("",delegate{apply(timer.Toggle);});
        start.Background=start.BorderBrush=Ink.B(Green);start.Foreground=Brushes.White;
        stop=Den.Tile("结束本轮",delegate{apply(timer.Stop);});stop.Height=30;
        controls.Children.Add(start);controls.Children.Add(stop);
        DockPanel.SetDock(controls,Dock.Right);row.Children.Add(controls);row.Children.Add(time);focus.Children.Add(row);
        elapsed=new Border {HorizontalAlignment=HorizontalAlignment.Left,Background=Ink.B(Orange),CornerRadius=new CornerRadius(4)};
        focus.Children.Add(new Border {Child=elapsed,Height=7,CornerRadius=new CornerRadius(4),Background=Ink.B("#FFFEF7")});
        var waterCard=Card(body,"#E3F3EA");
        var waterRow=new DockPanel();waterRow.Children.Add(IconArt(false));
        var options=new string[Routine.WaterMinutes.Length];
        for(int i=0;i<options.Length;i++)options[i]="每 "+Routine.WaterMinutes[i]+" 分钟";
        interval=Choices(options,prefs.Interval,delegate(int n){apply(delegate {prefs.Interval=n;timer.RestartWater();});});
        DockPanel.SetDock(interval,Dock.Right);waterRow.Children.Add(interval);
        var info=new StackPanel {VerticalAlignment=VerticalAlignment.Center};
        water=new CheckBox {Content="喝水提醒",FontSize=16,FontWeight=FontWeights.Bold,Padding=new Thickness(6,0,0,0),
            VerticalContentAlignment=VerticalAlignment.Center,Foreground=Ink.B(Cocoa),IsChecked=prefs.Water,Cursor=Cursors.Hand};
        water.Click+=delegate {apply(delegate {prefs.Water=water.IsChecked==true;timer.RestartWater();});};
        drink.Margin=new Thickness(0,4,0,0);
        info.Children.Add(water);info.Children.Add(drink);waterRow.Children.Add(info);waterCard.Children.Add(waterRow);
        var note=Label("关闭面板后继续计时，退出程序后结束。全屏隐藏时提醒会延后。",12,Muted);
        note.Margin=new Thickness(3,0,0,1);body.Children.Add(note);
        PreviewKeyDown+=delegate(object sender,KeyEventArgs e){if(e.Key==Key.Escape && !plan.IsDropDownOpen && !interval.IsDropDownOpen)Close();};
    }
    static Border Bar(string color) {
        return new Border {Width=10,Margin=new Thickness(1.5,0,1.5,0),CornerRadius=new CornerRadius(4),
            Background=Ink.B(color),VerticalAlignment=VerticalAlignment.Bottom};
    }
    public void Refresh(bool enabled) {
        active=enabled;
        if(day!=routine.Today){selected=6;day=routine.Today;}
        var data=routine.Week;
        var item=data[selected];
        date.Text=(selected==6?"今天   ":"")+day.AddDays(selected-6).ToString("M 月 d 日");
        metrics[0].Text=item.Keys.ToString("N0");metrics[1].Text=item.Clicks.ToString("N0");metrics[2].Text=item.Tomatoes.ToString("N0");
        double max=1;
        foreach(var d in data)max=Math.Max(max,Math.Max(d.Keys,d.Clicks));
        for(int i=0;i<7;i++) {
            var d=data[i];bool current=selected==i;
            keys[i].Height=d.Keys==0?2:Math.Max(4,d.Keys*54.0/max);
            clicks[i].Height=d.Clicks==0?2:Math.Max(4,d.Clicks*54.0/max);
            keys[i].Opacity=d.Keys==0?0.3:1;clicks[i].Opacity=d.Clicks==0?0.3:1;
            ticks[i].Text=i==6?"今天":day.AddDays(i-6).ToString("M/d");
            days[i].Background=Ink.B(current?"#FFF0DC":"#FAF6ED");
            days[i].BorderBrush=Ink.B(current?"#E8A067":"#FAF6ED");
            string hint=d.Date+"    敲击 "+d.Keys+"    点击 "+d.Clicks+"    番茄 "+d.Tomatoes;
            days[i].ToolTip=hint;System.Windows.Automation.AutomationProperties.SetName(days[i],hint);
        }
        status.Text=!routine.Prefs.CountInput?"键鼠统计已关闭，可在「设置与隐私」开启。":!active?"互动已暂停，暂不统计键鼠。":"点选日期查看当天统计  ·  所有狗狗共用一份记录";
        plan.IsEnabled=routine.Stage==Phase.Ready;
        bool ready=routine.Stage==Phase.Ready,rest=routine.Stage==Phase.Break;
        face.Text=routine.Display;
        state.Text=ready?"专注后自动休息":(rest?"休息":"专注")+(routine.Paused?"已暂停":"中");
        start.Content=ready?"开始专注":routine.Paused?"继续":"暂停";
        stop.Visibility=ready?Visibility.Collapsed:Visibility.Visible;
        elapsed.Width=396*(1-routine.Remaining/(double)routine.Length);
        elapsed.Background=Ink.B(rest?Green:Orange);
        drink.Text=routine.Prefs.Water?"约 "+routine.DrinkIn+" 分钟后提醒":"勾选后开始计时";
    }
#if TEST
    internal void TestStart(){start.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));}
    internal void TestStop(){stop.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));}
    internal void TestWater(bool on){water.IsChecked=on;water.RaiseEvent(new RoutedEventArgs(CheckBox.ClickEvent));}
    internal void TestPick(int index){days[index].RaiseEvent(new RoutedEventArgs(Button.ClickEvent));}
    internal string TestKeys {get{return metrics[0].Text;}}
#endif
}
sealed partial class Ink {
    public static BitmapSource DeskIcon(bool fruit) {
        return Image(96,90,2,delegate(DrawingContext dc){
            var ink=new Ink(dc,new Motion());
            ink.At(48,49);
            ink.O(0,33,34,5,"#24A26336");
            if(fruit) {
                ink.Shape("M0 -25 C-51 -49 -57 31 -12 33 Q0 36 12 33 C56 31 51 -48 0 -25Z","#FF9B62/#FF644F/#DF4134",3.4);
                ink.Shape("M-4 -29 Q-17 -41 -27 -33 L-16 -27 L-26 -19 Q-14 -18 -5 -22 L-1 -12 L6 -22 Q19 -18 26 -21 L16 -29 L24 -35 Q12 -39 3 -30 L6 -43 L-2 -44Z","#ADE187/#3B966C",2.5);
                ink.Stroke("M-32 -5 Q-31 -12 -26 -14","#FFDBAC",4);
                ink.O(-15,3,3,4,Cocoa);ink.O(15,3,3,4,Cocoa);
                ink.Stroke("M-6 8 Q0 17 6 8",Cocoa,2.8);
                ink.O(-23,10,5,2.8,"#FFAE97");ink.O(23,10,5,2.8,"#FFAE97");
            } else {
                ink.Shape("M-33 -36 H33 L25 29 Q24 36 17 36 H-17 Q-24 36 -25 29Z","#FFFFFF/#D8F8FF",4);
                ink.Shape("M-26 -11 Q-12 -19 0 -11 Q12 -4 26 -11 L21 27 Q21 31 16 31 H-16 Q-21 31 -21 27Z","#8EE6F3/#46B7CA");
                ink.At(0,10,-12,0.89,0.89);ink.Print("#F5FFFF");ink.End();
                ink.Line(-23,-27,-20,-3,"#FFFFFF",4);
            }
            ink.End();
        });
    }
}
