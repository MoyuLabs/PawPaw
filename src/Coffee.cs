using System;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

sealed class Coffee : Window {
    readonly Image illustration;
    readonly Button cheers;
    readonly TextBlock note;
    readonly Pup pup;
    readonly Wear gear;
    internal static BitmapSource Code() {
        using(var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream("PawPaw.support.png")) {
            var image=BitmapFrame.Create(stream,BitmapCreateOptions.PreservePixelFormat,BitmapCacheOption.OnLoad);
            image.Freeze();return image;
        }
    }
    static TextBlock Caption(string text,double size,string color,bool bold=false) {
        return new TextBlock {Text=text,Foreground=Ink.B(color),FontSize=size,TextAlignment=TextAlignment.Center,
            FontWeight=bold?FontWeights.Bold:FontWeights.Normal,Margin=new Thickness(0,3,0,3)};
    }
    public Coffee(Window owner,Motion pet,Action toast) {
        pup=pet.Dog;gear=pet.Gear;Owner=owner;Icon=owner.Icon;Title="PawPaw  ·  请作者喝咖啡";
        WindowStartupLocation=WindowStartupLocation.CenterScreen;SizeToContent=SizeToContent.WidthAndHeight;
        ResizeMode=ResizeMode.NoResize;Background=Ink.B("#FFF7EA");FontFamily=new FontFamily("Microsoft YaHei UI");
        var body=new StackPanel {Width=352,Margin=new Thickness(22,12,22,17)};
        Content=new ScrollViewer {Content=body,Background=Background,MaxHeight=SystemParameters.WorkArea.Height-60,
            VerticalScrollBarVisibility=ScrollBarVisibility.Auto,HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled};
        illustration=new Image {Width=154,Height=102,Source=Ink.Cup(pup,gear,false)};
        RenderOptions.SetBitmapScalingMode(illustration,BitmapScalingMode.HighQuality);
        body.Children.Add(illustration);
        body.Children.Add(Caption("请作者喝咖啡",23,"#48271F",true));
        note=Caption("喜欢 PawPaw 的话，可以用微信扫一扫。",13,"#815A45");
        body.Children.Add(note);
        var qr=new Image {Source=Code(),Width=260,Height=260,SnapsToDevicePixels=true};
        RenderOptions.SetBitmapScalingMode(qr,BitmapScalingMode.HighQuality);
        System.Windows.Automation.AutomationProperties.SetName(qr,"作者的微信赞赏码");
        body.Children.Add(new Border {Child=qr,Padding=new Thickness(6),HorizontalAlignment=HorizontalAlignment.Center,
            Background=Brushes.White,BorderBrush=Ink.B("#ECDDC5"),BorderThickness=new Thickness(1),CornerRadius=new CornerRadius(18),
            Margin=new Thickness(0,12,0,10)});
        cheers=Den.Tile("和"+Breed.All[(int)pup].Name+"碰个杯",delegate {
            illustration.Source=Ink.Cup(pup,gear,true);
            note.Text="叮！谢谢你陪我一起上班。";
            toast();
        });
        cheers.Width=274;cheers.Foreground=Brushes.White;cheers.Background=cheers.BorderBrush=Ink.B("#217A68");
        body.Children.Add(cheers);
        body.Children.Add(Caption("所有功能免费，赞赏完全自愿。未成年人请勿打赏。",12,"#815A45"));
        PreviewKeyDown+=delegate(object sender,KeyEventArgs e){if(e.Key==Key.Escape)Close();};
    }
#if TEST
    internal void TestToast(){cheers.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));}
#endif
}

sealed partial class Ink {
    internal static BitmapSource Cup(Pup pup,Wear gear,bool happy) {
        var pose=new Motion {Dog=pup,Gear=gear,Joy=happy?1:0};
        return Image(490,326,1,delegate(DrawingContext dc) {
            var ink=new Ink(dc,pose);
            ink.At(222,199,happy?-6:3,0.92,0.92);ink.Head();ink.End();
            ink.At(354,happy?214:260,happy?9:-7);
            ink.O(56,-3,29,30,"#FFE3AD",5);ink.O(56,-3,16,17,"#FFF7EA",4);
            ink.Shape("M-55 -37 H54 L48 29 Q46 52 18 52 H-14 Q-45 52 -49 29Z","#FFEFC9/#FFA44A",5);
            ink.O(0,-37,55,12,"#B47D54/#623425",5);
            ink.At(0,8,-10,1.5,1.5);ink.Print("#8C482E");ink.End();
            ink.Stroke("M-14 -57 C-33 -79 7 -88 -12 -111","#B37852",6);
            ink.Stroke("M12 -57 C-1 -74 27 -76 15 -94","#B37852",6);
            ink.End();
            if(happy){ink.Heart(61,93,1.6);ink.Star(428,86,1.25);}
        });
    }
}
