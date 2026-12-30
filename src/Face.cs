using System;

sealed partial class Ink {
    void Ear(int side) {
        if(dog==Pup.Golden)return;
        bool corgi=dog==Pup.Corgi,fold=dog==Pup.Collie && side>0;
        double earWave=(corgi?11:6)*m.Flick + 5*m.Roll + 3*Math.Sin(m.Time*2.4+side)*m.Joy;
        double lean=earWave+m.Nap*16+Math.Sin(m.Time*1.6+side)*1.4;
        At(side*92,-46,side*lean,-side,1);
        if(fold) {
            Shape("M-53 19 Q-98 -21 -91 -74 Q-90 -97 -59 -101 Q-8 -111 28 -80 Q49 -55 45 -19 Z",b.Dark,4,Dark);
            Shape("M32 -71 Q5 -132 -79 -109 C-101 -105 -130 -50 -109 -44 Q-87 -38 -55 -70 Q-19 -93 0 -46Z",b.High+"/"+b.Coat+"/"+b.Dark,4,Dark);
            Shape("M-89 -91 Q-61 -117 -6 -92 Q-45 -102 -89 -91","#38FFCDC1");
        } else {
            string contour=corgi?"M-35 60 C-91 48 -107 -80 -66 -138 C-46 -166 28 -88 46 -41 L40 18 Z":
                dog==Pup.Samoyed?"M-50 23 Q-72 -41 -37 -105 Q-32 -118 -20 -110 Q29 -82 53 -33 L39 5 Z":
                "M-41 39 Q-76 -28 -45 -116 Q-38 -136 -22 -124 Q18 -97 54 -31 L38 11 Z";
            Shape(contour,b.High+"/"+b.Coat+"/"+b.Dark,4.6);
            if(corgi) {
                Shape("M-44 31 Q-90 -17 -66 -107 Q-59 -135 -38 -122 Q1 -97 16 -53 L0 10Z","#FFE2BF/#FFAE93/#DB6956");
                Shape("M-51 -3 L-50 -46 Q-39 -33 -29 -34 L-42 -72 Q-16 -51 -2 -28 L-4 14Z","#A4FFF2D2");
                Stroke("M-76 -54 Q-82 -90 -67 -119","#FFF2BF",4);
            } else {
                Shape("M-42 17 Q-58 -52 -32 -99 Q-10 -90 26 -30 L5 10Z",dog==Pup.Collie?"#80474A/#C67D72":"#FFDDC1/#F5AD9D/#DA7A68");
                Shape("M-39 0 Q-53 -23 -43 -61 L-34 -37 L-30 -75 Q-15 -33 5 -30 L8 5 Z",dog==Pup.Collie?b.Dark:"#BCFFF4DA");
            }
        }
        End();
    }
    void Fringe(int side) {
        At(side*92,-53,side*(m.Flick*6+m.Roll*3+m.Nap*5),-side,1);
        Shape("M27 -29 Q14 -75 -27 -56 C-55 -40 -77 -7 -90 7 Q-107 28 -115 33 L-101 31 Q-110 46 -98 63 L-95 52 Q-99 81 -74 91 L-70 81 C-59 119 -16 87 1 56 Q20 23 16 -6",b.High+"/"+b.Coat+"/"+b.Dark,3.8);
        Shape("M-79 67 Q-80 38 -43 -4 Q-21 -37 -24 -44 Q-13 -3 -50 37 Q-74 69 -58 85Z","#4DFFE5AC");
        Shape("M-56 81 Q-44 81 -26 39 L-25 57 Q-5 38 3 5 Q-2 63 -56 81","#6BA85726");
        Stroke("M-92 48 Q-96 32 -60 1","#FDE1A3",3);End();
    }
    void Coat() {
        bool floof=dog==Pup.Samoyed || dog==Pup.Collie;
        string round="M-132 -10 Q-121 -83 -48 -101 L-59 -109 Q-38 -110 -21 -102 L-32 -115 Q-5 -113 7 -104 Q32 -111 47 -105 L40 -100 Q111 -88 132 -16 L145 -5 L137 -6 Q149 4 153 22 L144 19 Q154 35 146 52 L141 44 Q135 76 99 85 L104 77 Q80 101 45 103 Q-6 116 -46 104 Q-73 102 -98 85 L-97 91 Q-123 87 -138 58 L-139 65 Q-153 53 -145 31 L-154 34 Q-152 10 -135 -1 L-143 1Z";
        string fluffy="M-146 -9 Q-183 -17 -176 -57 Q-165 -37 -143 -43 Q-145 -55 -127 -78 L-140 -75 Q-123 -98 -85 -92 Q-94 -102 -107 -103 Q-68 -115 -48 -104 L-62 -119 Q-38 -119 -26 -102 Q-15 -123 9 -124 L0 -108 Q22 -123 43 -119 L35 -110 Q90 -119 131 -78 L118 -80 Q153 -61 151 -42 L142 -46 Q148 -23 172 -22 Q168 -11 157 -6 Q176 4 185 23 L166 15 Q187 36 175 54 L162 42 Q168 64 156 70 L153 61 Q141 90 118 91 L123 81 Q100 105 72 104 L78 97 Q38 123 6 110 Q-26 122 -51 105 L-49 116 Q-70 113 -86 99 L-84 108 Q-119 103 -123 85 Q-152 85 -159 66 L-149 67 Q-175 60 -172 39 L-164 44 Q-173 36 -183 31 Q-171 12 -155 12 Q-165 4 -179 4 Q-168 -9 -146 -9 Z";
        string golden="M-135 12 Q-160 -67 -91 -92 L-105 -93 Q-90 -103 -57 -104 Q-31 -127 4 -111 Q24 -120 35 -103 Q89 -110 124 -58 Q145 -21 136 13 Q142 63 119 73 Q96 94 69 92 Q41 118 -7 107 Q-48 113 -73 94 Q-117 94 -124 67 Q-143 55 -135 12Z";
        string head=floof?fluffy:dog==Pup.Golden?golden:round;
        Shape(head,b.High+"/"+b.Coat+"/"+b.Coat+"/"+b.Dark);
        g.PushClip(Path(head));
        At(m.X*9,m.Y*5);
        if(dog==Pup.Corgi || dog==Pup.Collie) {
            Shape("M-37 -126 Q-2 -72 -11 -14 L-59 44 L69 40 Q25 5 23 -31 Q16 -98 -9 -118 L-8 -101 L-20 -124Z",b.Chest);
        }
        if(dog==Pup.Husky) {
            Shape("M-22 13 Q-2 -17 -16 -76 Q-2 -68 0 -56 L3 -71 Q13 -49 12 -6 L28 30Z",b.Chest);
            for(int s=-1;s<=1;s+=2) {
                At(0,0,0,s,1);
                Shape("M10 21 Q20 -51 60 -59 Q102 -67 110 -13 L118 -18 L102 32 L15 66Z","#FFEDDA/#FFF8E9");
                End();
            }
        }
        if(dog!=Pup.Golden && !floof || dog==Pup.Collie) {
            bool collie=dog==Pup.Collie;
            string patch=collie?"M-187 68 Q-158 24 -96 31 L-110 20 Q-56 43 -17 12 Q2 -11 35 20 Q63 40 115 22 L102 34 Q159 31 185 60 L173 135 L-188 137Z":
                "M-185 80 Q-147 18 -98 25 L-106 19 Q-72 25 -56 21 C-30 17 -20 -10 1 -9 Q23 -7 51 18 Q71 29 107 19 L99 25 Q153 24 180 68 L185 133 L-186 144Z";
            Shape(patch,b.Chest+"/"+b.Chest+"/#E9BFA0");
        }
        if(dog==Pup.Golden) {
            Shape("M-129 62 Q-95 1 -58 14 C-23 26 -39 -10 1 -12 Q26 -12 49 11 Q107 1 131 55 Q87 101 10 110 Q-109 113 -129 62","#77FFE5B6/#00FFEFCD");
        }
        End();
        for(int s=-1;s<=1;s+=2) {
            At(0,0,0,s,1);
            Shape("M91 86 Q113 65 121 48 L119 70 Q132 61 144 25 L151 81 L118 97Z","#20A04C37");
            Shape("M47 -83 Q94 -80 123 -27 Q106 -48 86 -52 L98 -50 Q76 -70 47 -83","#27FFF6CE");
            End();
        }
        End();
        Stroke(head,Cocoa,4.3);
        if(dog==Pup.Golden) { Fringe(-1);Fringe(1); }
    }
    void Eye(int side,double open) {
        bool blue=dog==Pup.Husky,shiba=dog==Pup.Shiba;
        double spacing=blue?66:dog==Pup.Labrador?63:dog==Pup.Bichon?50:dog==Pup.Collie?57:56;
        double size=dog==Pup.Bichon?0.84:dog==Pup.Teddy?0.91:dog==Pup.Pomeranian?1.08:1;
        At(side*spacing,blue?1:dog==Pup.Labrador?-7:-1,side*(blue?-6:6),-side*size,size);
        if(dog==Pup.Corgi || dog==Pup.Golden || dog==Pup.Collie) {
            Shape("M-34 -37 Q-19 -60 2 -42 Q-15 -46 -34 -37",dog==Pup.Collie?"#372428":"#A8A65425");
        } else if(shiba) {
            At(0,-40,15);O(0,0,19,10,"#FFF0CE");End();
        }
        if(open<0.12) {
            if(m.Nap>0.5)Stroke("M-23 6 Q0 24 21 6",Dark,6);
            else Stroke("M-23 6 Q-6 -15 21 2",Dark,8);
        } else {
            At(0,4,0,1,open);
            string shape=blue?"M-41 -17 Q-9 -11 14 -9 Q37 -9 39 -20 C41 15 13 31 -13 17 Q-32 10 -41 -17Z":
                "M-27 11 C-30 -11 -15 -33 3 -31 Q26 -29 24 1 C23 30 -21 33 -27 11Z";
            Shape(shape,"#D4BEB0/#FFFAF2/#FFFFFF",3,Dark);
            g.PushClip(Path(shape));
            double ex=(blue?4:3)-side*m.X*(blue?12:m.Playing?10:7),ey=(blue?1:-4)+m.Y*(m.Playing?9:5);
            O(ex,ey,blue?17:21,26,blue?"#164266/#63AEC8/#A9E3EF":"#2A1615/#59331E/#A36030");
            O(ex,ey-3,blue?9:14,18,"#2D1B1A");
            O(ex-8*side,ey-(blue?5:10),5.6,5.6,"#FFFFFF");O(ex+7*side,ey+8,2.6,2.6,"#F6CE9E");
            End();
            if(blue)Stroke("M-42 -17 Q-10 -11 14 -9 Q37 -9 39 -20",Dark,6);
            else Stroke("M-27 10 C-30 -11 -15 -33 3 -31 Q22 -30 24 -7",Dark,5);
            End();
        }
        if(!blue) {
            At(-22,36,-13);
            O(0,0,23,10,dog==Pup.Collie?"#40FF9384":"#6DFF9377");
            for(int j=-1;j<=1;j++)Line(j*8-3,3,j*8+3,-3,"#65E77362",2.3);
            End();
        }
        End();
    }
    double MuzzleScale { get {return dog==Pup.Pomeranian?0.78:dog==Pup.Teddy?0.88:1;} }
    void Muzzle() {
        double happy=m.Joy;
        bool cheeky=dog==Pup.Shiba || dog==Pup.Collie || dog==Pup.Bichon;
        bool lab=dog==Pup.Labrador;
        double tiny=MuzzleScale;
        At(0,0,0,dog==Pup.Husky?1.11:lab?1.22:tiny,tiny);
        double yawn=m.Amount(Trick.Yawn);
        if(yawn>0.05) {
            At(0,45,0,0.72+yawn*0.28,yawn);
            O(0,24,27,35,"#442329/#942F35",4);
            O(0,45,17,10,"#FF9D92");End();
        } else if((!cheeky && m.Nap<0.6) || happy>0.35 || m.Action==Trick.Lick) {
            double height=(dog==Pup.Husky?0.65:1.0)*(1-0.65*m.Nap)+0.10*Math.Sin(m.Phase*1.4)+0.12*happy;
            if(m.Action==Trick.Snack)height*=0.67+0.31*Math.Cos(m.ActionAge*24);
            if(m.Action==Trick.Lick)height=0.75;
            At(0,47,0,1,height);
            Shape("M-34 -2 Q0 -20 34 -2 Q23 46 1 45 Q-20 45 -34 -2Z","#4D211E/#8B3530",3);
            double stretch=m.Amount(Trick.Lick)*(0.37+0.32*Math.Sin(m.ActionAge*13));
            At(0,-10*stretch,0,1,1+stretch);
            Shape("M-23 22 C-21 8 -9 5 1 13 Q17 3 23 20 Q14 44 0 43 Q-13 43 -23 22Z","#F7807B/#FFAEA0",1.6,"#852E2B");
            Stroke("M1 13 Q4 18 3 23","#C05A5E",1.8);End();End();
        }
        Shape("M-43 18 Q-50 58 -19 51 Q-8 50 0 43 Q30 63 43 35 Q42 -5 0 -2 Q-35 -2 -43 18",lab?"#D99B68/#BE7952":dog==Pup.Teddy?"#FFE0A6/#FFD090":dog==Pup.Golden?"#FFE1AC/#FFD28B":"#FFFBEE/#FFF0DD");
        Stroke("M-43 38 Q-34 61 0 43 Q33 61 43 38",Cocoa,3.7);
        Line(0,25,0,43,Cocoa,2.8);
        if(lab)At(0,-4,0,1.23,1.15);
        Shape("M-18 13 C-17 1 18 1 18 13 Q18 22 3 29 Q0 31 -5 28 Q-18 22 -18 13 Z",lab?"#513339/#24171F":"#734A3D/#321E1A",2.8,Dark);
        O(-4,10,8,2.3,"#D9AD96");O(10,19,3.5,2.4,Dark);O(-10,19,3.5,2.4,Dark);
        if(lab)End();
        End();
    }
    public void Head(bool rear=false) {
        switch(dog) {
            case Pup.Bichon:BichonCut();break;
            case Pup.Teddy:TeddyCut(rear);break;
            case Pup.Labrador:LabCut(rear);break;
            case Pup.Pomeranian:PomCut();break;
            default:Ear(-1);Ear(1);Coat();break;
        }
        if(rear) {
            if(Wearing(Wear.Hat))Beret();
            return;
        }
        At(m.X*13,m.Y*7+m.Nap*9);
        double open=(1-m.Blink)*(1-m.Joy)*(1-m.Nap)*(1-m.Amount(Trick.Yawn))*(1-m.Amount(Trick.Stretch));
        if(!m.Playing && (dog==Pup.Samoyed || dog==Pup.Shiba) && m.Idle>=0.95)open=0;
        double wink=m.Amount(Trick.Wink);
        Eye(-1,open*(1-wink));Eye(1,Math.Max(open,wink));
        At(m.X*6,2+m.Y*3);
        Muzzle();Bone();End();
        if(Wearing(Wear.Glasses) && wink<0.1)Shades();
        End();
        if(Wearing(Wear.Hat))Beret();
        if(Wearing(Wear.Bow))Ribbon();
    }
}
