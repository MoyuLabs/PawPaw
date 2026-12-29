using System;
using System.Collections.Generic;

// Key faces on a compact US board. Use physical positions, independent of the IME,
// modifiers and text in the foreground application.
sealed class KeyFace {
    public readonly double X,Y,Width;
    public readonly string Legend,Name;
    public readonly bool Right,Accent;
    static readonly Dictionary<int,KeyFace> locations=new Dictionary<int,KeyFace>();
    public static readonly List<KeyFace> Board=new List<KeyFace>();
    public static KeyFace Locate(int scan,bool extended=false) {
        KeyFace face;
        return locations.TryGetValue(scan+(extended?256:0),out face)?face:null;
    }
    KeyFace(double x,double y,double width,string legend,string name,bool accent) {
        X=x;Y=y;Width=width;Legend=legend;Name=name;Right=x>219;Accent=accent;
    }
    static void Row(int row,int[] codes,string faces,double first,double last) {
        double left=65-5*row;
        string[] keys=faces.Split(' ');
        double[] weights=row==4?new[]{1.6,1.4,1.4,4.8,1.4,1.4,1.0,1.0,1.0}:null;
        double unit=(438-2*left)/(weights==null?keys.Length-2+first+last:15);
        for(int i=0;i<keys.Length;i++) {
            double width=unit*(weights!=null?weights[i]:i==0?first:i==keys.Length-1?last:1);
            string[] s=keys[i].Split('|');
            var key=new KeyFace(left+width/2,394+row*20,width-2,s[0],s[s.Length-1],s.Length>1);
            locations.Add(codes[i],key);Board.Add(key);
            left+=width;
        }
    }
    static KeyFace Alias(int scan,int anchor,string name) {
        var baseKey=Locate(anchor);
        return locations[scan]=new KeyFace(baseKey.X,baseKey.Y,baseKey.Width,baseKey.Legend,name,true);
    }
    static KeyFace() {
        Row(0,new[]{41,2,3,4,5,6,7,8,9,10,11,12,13,14},"\u0060 1 2 3 4 5 6 7 8 9 0 - = ←|Back",1,1.65);
        Row(1,new[]{15,16,17,18,19,20,21,22,23,24,25,26,27,43},
            "Tab|Tab Q W E R T Y U I O P [ ] \\",1.45,1.2);
        Row(2,new[]{58,30,31,32,33,34,35,36,37,38,39,40,28},
            "Caps|Caps A S D F G H J K L ; ' ↵|Enter",1.8,1.95);
        Row(3,new[]{42,44,45,46,47,48,49,50,51,52,53,54,328},
            "Shift|Shift Z X C V B N M , . / ⇧|Shift ↑|↑",2.25,1);
        Row(4,new[]{29,347,56,57,312,285,331,336,333},
            "Ctrl|Ctrl Win|Win Alt|Alt ─|Space Alt|Alt Ctrl|Ctrl ←|← ↓|↓ →|→",1.4,1);
        Alias(1,41,"Esc");Alias(284,28,"Enter");Alias(348,347,"Win");
        for(int i=0;i<10;i++)Alias(59+i,2+i,"F"+(i+1));
        Alias(87,12,"F11");Alias(88,13,"F12");
        int[] pad={82,79,80,81,75,76,77,71,72,73};
        for(int i=0;i<10;i++)locations[pad[i]]=Locate(i==0?11:1+i);
        Alias(83,52,".");Alias(309,53,"/");Alias(55,9,"*");Alias(74,12,"-");Alias(78,13,"+");
        Alias(339,14,"Del");Alias(327,331,"Home");Alias(335,333,"End");
        Alias(329,328,"PgUp");Alias(337,336,"PgDn");
    }
}

// Only currently visible keycaps have animation state. No text or input history.
struct KeyPop {
    public const double Duration=0.48;
    public KeyFace Face;
    public double Age;
}
