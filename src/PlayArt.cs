using System;

sealed partial class Ink {
    void Boot(double x,double y,double angle,bool far,bool pad,double scale) {
        At(x,y,angle,scale,scale);
        string fur=dog==Pup.Labrador || dog==Pup.Teddy?b.Chest+"/"+b.Coat:b.Chest+"/#F0C69F";
        Shape("M-32 3 C-34 -20 -19 -27 -1 -24 C18 -27 36 -11 33 9 Q30 23 14 21 Q0 27 -11 21 Q-29 25 -32 3Z",far?b.Dark:fur,4);
        if(pad) {
            At(0,-1,0,1.32,1.21);Print("#E47B79");End();
        } else {
            Stroke("M-11 21 Q-15 14 -12 10 M12 20 Q8 15 11 10",Cocoa,2.6);
            if(!far)Stroke("M-20 -11 Q-12 -19 -5 -17","#ACFFFFFF",4);
        }
        End();
    }
    void Limb(double hipX,double hipY,double kneeX,double kneeY,double x,double y,bool far,double size=1) {
        string fur=far?b.Dark:b.Coat;
        for(int pass=0;pass<2;pass++) {
            string c=pass==0?Cocoa:fur;
            double rim=pass==0?8:0;
            Line(hipX,hipY,kneeX,kneeY,c,52*size+rim);
            Line(kneeX,kneeY,x,y,c,44*size+rim);
        }
    }
    void Leg(int front,bool far,double axis,double phase,double stride,double bounce,double scratch) {
        double side=far?-1:1;
        double a=phase+(front*side<0?Math.PI:0)+(front<0?0.18:0);
        double lift=Math.Max(0,-Math.Cos(a))*stride;
        double baseX=262+front*83*axis+side*(21+32*(1-Math.Abs(axis)));
        double x=baseX+(front*8-40*Math.Sin(a)*stride)*Math.Sign(axis);
        double y=far?455:483;
        y-=lift*(far?26:31);
        double hip=370+bounce;
        double kneeX=(baseX+x)/2+front*(-10-19*lift)*axis;
        double kneeY=(hip+y)/2;
        if(front<0 && !far && scratch>0) {
            baseX+=(243-baseX)*scratch;
            x+=(411-x)*scratch;y+=(295+15*Math.Sin(m.ActionAge*27)-y)*scratch;
            kneeX+=(351-kneeX)*scratch;kneeY+=(381-kneeY)*scratch;
        }
        if(scratch<=0) {
            double joint=baseX-(far?front*axis*18:0);
            SoftLeg(joint,hip-(front>0?33:3),x,y,-front*(10+13*lift)*axis,far,front>0?30:37,far?0.88:1,front<0 && !far);
        } else {
            Limb(baseX,hip,kneeX,kneeY,x,y,far);
            Boot(x,y,-lift*13+scratch*104,far,false,1.01);
        }
    }
    void RuffTail(double axis,double bounce) {
        double size=m.Trip==null?0.83:0.75;
        At(260-86*axis,378+bounce,8*Math.Sin(m.Phase*1.7),axis<0?-size:size,size);
        At(-169,-398);Tail();End();End();
    }
    void DogBody(double phase,double stride) {
        double scratch=m.Amount(Trick.Scratch),roll=m.Amount(Trick.Tumble);
        bool spin=m.Action==Trick.Spin;
        double yaw=spin?Ease((m.ActionAge-0.12)/1.88)*4*Math.PI:0;
        double axis=spin?Math.Cos(yaw):1;
        double depth=Math.Sin(yaw);
        double bob=-Math.Abs(Math.Cos(phase))*stride*11+3*Math.Sin(m.Time*3)+scratch*5*Math.Sin(m.ActionAge*27);
        double cx=263+axis*(80-37*roll);
        double cy=231+bob+9*depth+28*roll+scratch*20;
        bool rear=depth< -0.42;
        if(!rear)RuffTail(axis,bob);
        Leg(-1,true,axis,phase,stride,bob,0);
        Leg(1,true,axis,phase,stride,bob,0);
        At(259,364+bob,0,0.70+0.30*Math.Abs(axis),1);
        Shape("M-133 13 C-141 -73 -54 -76 0 -66 C71 -81 149 -74 139 14 C129 82 59 71 -15 69 Q-124 76 -133 13Z",b.High+"/"+b.Coat+"/"+b.Dark,5);
        if(!rear) {
            At(0,0,0,axis<0?-1:1,1);
            Shape("M-63 48 Q-12 52 27 6 L22 17 Q51 -27 41 -59 L112 -47 Q147 -19 123 29 Q106 69 5 64Z",b.Chest+"/#D59462");
            End();
        }
        End();
        Leg(1,false,axis,phase,stride,bob,0);
        if(scratch<=0)Leg(-1,false,axis,phase,stride,bob,0);
        if(!rear)Tag(cx-20*axis,cy+103,axis*3,0.86);
        double tilt=b.Tilt*0.65+3*stride*Math.Sin(phase)+scratch*(24+4*Math.Cos(m.ActionAge*27))+15*roll;
        double zoom=0.88+0.06*depth;
        At(cx,cy,tilt,zoom,zoom);
        Head(rear);if(m.Headphones)Headset();End();
        if(rear)RuffTail(axis,bob);
        if(scratch>0)Leg(-1,false,axis,phase,stride,bob,scratch);
    }
    void Outdoors() {
        if(m.Held || m.DropAge<0.76){Suspended();return;}
        var trip=m.Trip;
        double roll=m.Amount(Trick.Tumble),spin=m.Amount(Trick.Spin);
        double air=trip==null?0:trip.Air*31;
        double stride=trip!=null?trip.Speed:Math.Max(roll,spin);
        double phase=trip==null?m.Time*16:trip.Steps;
        int facing=trip==null?1:trip.Facing;
        O(270,493,174-air,13-air/9,trip==null?"#3E422421":"#24422421");
        if(trip!=null && air<10) {
            for(int i=0;i<4;i++) {
                var f=WalkingFoot(phase,(i&1)==0,i>=2);
                double weight=(1-f.Lift)*(1-air/10);
                if(weight>0.02)O(270+(f.X-270)*facing,i>=2?484:504,36*weight,4*weight,"#45422421");
            }
        }
        At(270,-air,0,facing,1);
        At(-270,0);
        if(roll>0) {
            double angle=360*Ease((m.ActionAge-0.19)/1.74);
            double size=1-0.29*roll;
            double radians=angle*Math.PI/180;
            double y=287+roll*(14+11*Math.Cos(radians*2));
            At(270+19*Math.Sin(radians),y,angle,size,size);
            At(-270,-287);
        }
        if(trip!=null)Stroll(phase);else DogBody(phase,stride);
        if(roll>0){End();End();}
        End();End();
        if(m.Action==Trick.Spin || m.Action==Trick.Tumble) {
            Star(59,254+18*Math.Sin(phase),0.81);Star(478,134+17*Math.Cos(phase),0.65);
        }
    }
    void Cuddle() {
        double a=m.Amount(Trick.Cuddle),sway=Math.Sin(m.ActionAge*5);
        O(265,487,183,16,"#36452518");
        At(0,57);Tail();Chest();End();
        if(Wearing(Wear.Scarf)){At(273,408);Scarf();End();}
        At(270+17*sway,234+21*a,10*sway,1+0.12*a,1+0.12*a);
        Head();if(m.Headphones)Headset();End();
        for(int sign=-1;sign<=1;sign+=2) {
            double x=270+sign*(113-a*58),y=435-36*a+sign*8*sway;
            Limb(270+sign*90,407,x+sign*17,441,x,y,false,1.3);
            Boot(x,y,-19*sign,false,true,1.57);
        }
        Heart(270,386+5*sway,1.3+0.51*a);
    }
}
