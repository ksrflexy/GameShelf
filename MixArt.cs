// All player artwork is generated locally. It does not represent Spotify metadata.
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Windows.Forms;

namespace GameShelf
{
    internal static class MixArt
    {
        public static Color Hex(int rgb) { return Color.FromArgb(unchecked((int)0xff000000) | rgb); }
        public static Color A(Color c, int a) { return Color.FromArgb(a,c); }
        public static Color Blend(Color a, Color b, double t) {
            t=Math.Max(0,Math.Min(1,t));
            return Color.FromArgb((int)(a.R+(b.R-a.R)*t),(int)(a.G+(b.G-a.G)*t),(int)(a.B+(b.B-a.B)*t));
        }
        public static readonly Color Ink=Hex(0xf8f8ff), Sub=Hex(0xb3b3cc), Dim=Hex(0x9293ab),
            Base=Hex(0x0e0f19), Sheet=Hex(0x191b2b), Edge=Hex(0x303147), Field=Hex(0x10121e);
        public static readonly Color[] Colors={Hex(0xb69aff),Hex(0x6be6ce),Hex(0xff96c5),Hex(0xffbc83)};
        public static readonly Color[] Partners={Hex(0x688aff),Hex(0x20a1dd),Hex(0xb369f6),Hex(0xf36584)};
        public static readonly string Family=Environment.OSVersion.Platform==PlatformID.Win32NT?"Segoe UI":"Inter";
        public static void Setup(Graphics g) {
            g.SmoothingMode=SmoothingMode.AntiAlias;
            g.InterpolationMode=InterpolationMode.HighQualityBicubic;
            g.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;
        }
        public static void Write(Graphics g,string s,int x,int y,int w,int h,float size,Color color,bool bold=false,StringAlignment align=StringAlignment.Near) {
            if(string.IsNullOrEmpty(s))return;
            using(var format=(StringFormat)StringFormat.GenericTypographic.Clone())
            using(var brush=new SolidBrush(color))
            using(var font=new Font(Family,size,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel)){
                format.FormatFlags=StringFormatFlags.NoWrap;
                format.Alignment=align;
                format.LineAlignment=StringAlignment.Center;
                format.Trimming=StringTrimming.EllipsisCharacter;
                g.DrawString(s,font,brush,new RectangleF(x,y,w,h),format);
            }
        }
        public static void Ctr(Graphics g,string s,int x,int y,int w,int h,float size,Color color,bool bold=false){
            Write(g,s,x,y,w,h,size,color,bold,StringAlignment.Center);
        }
        public static GraphicsPath Box(Rectangle r,int radius) {
            return App.Round(r,Math.Min(Math.Min(r.Width,r.Height),Math.Max(2,2*radius)));
        }
        public static void Fill(Graphics g, Rectangle r, int radius, Color c, Color border=default(Color)) {
            if(r.Width<2||r.Height<2)return;
            using(var path=Box(r,radius))
            using(var b=new SolidBrush(c)){
                g.FillPath(b,path);
                if(border.A!=0)using(var pen=new Pen(border))g.DrawPath(pen,path);
            }
        }
        public static void Fade(Graphics g,Rectangle r,int radius,Color a,Color b,float angle=0, Color border=default(Color)) {
            using(var path=Box(r,radius))
            using(var brush=new LinearGradientBrush(r,a,b,angle)){
                g.FillPath(brush,path);
                if(border.A!=0)using(var pen=new Pen(border))g.DrawPath(pen,path);
            }
        }
        public static void Dot(Graphics g, float x, float y,float r, Color c) {
            using(var b=new SolidBrush(c))g.FillEllipse(b,x-r,y-r,r*2,r*2);
        }
        public static void Ring(Graphics g,float x,float y,float r,Color c,float weight=1.5f) {
            using(var p=new Pen(c,weight))g.DrawEllipse(p,x-r,y-r,2*r,2*r);
        }
        public static void Line(Graphics g,Color c,float weight,float x,float y,float right,float bottom){
            using(var p=new Pen(c,weight){StartCap=LineCap.Round,EndCap=LineCap.Round})g.DrawLine(p,x,y,right,bottom);
        }
        public static void Glow(Graphics g, float x,float y,float w,float h,Color color) {
            // Concentric, translucent ellipses avoid a harsh band at the edge of the bloom.
            for(int i=38;i>0;i--){
                float t=i/38f;
                using(var b=new SolidBrush(A(color,(int)Math.Round(color.A*(1-t)*.063))))g.FillEllipse(b,x-w*t,y-h*t,2*w*t,2*h*t);
            }
        }
        public static void Icon(Graphics g,string icon,int x,int y,Color color,float scale=1) {
            var state=g.Save();
            g.TranslateTransform(x,y);g.ScaleTransform(scale,scale);
            using(var p=new Pen(color,1.85f){StartCap=LineCap.Round,EndCap=LineCap.Round,LineJoin=LineJoin.Round})
            using(var b=new SolidBrush(color)){
                switch(icon){
                    case "back":
                        g.DrawLines(p,new[]{new Point(0,-6),new Point(-6,0),new Point(0,6)});g.DrawLine(p,-5,0,7,0);break;
                    case "plus":g.DrawLine(p,-6,0,6,0);g.DrawLine(p,0,-6,0,6);break;
                    case "close":g.DrawLine(p,-5,-5,5,5);g.DrawLine(p,-5,5,5,-5);break;
                    case "tick":g.DrawLines(p,new[]{new Point(-5,0),new Point(-1,4),new Point(6,-4)});break;
                    case "prev":case "next":
                        if(icon=="prev")g.ScaleTransform(-1,1);
                        g.FillPolygon(b,new[]{new Point(-7,-7),new Point(-7,7),new Point(4,0)});
                        g.DrawLine(p,6,-6,6,6);break;
                    case "toggle":
                        g.FillPolygon(b,new[]{new Point(-9,-7),new Point(-9,7),new Point(1,0)});
                        g.DrawLine(p,5,-6,5,6);g.DrawLine(p,9,-6,9,6);break;
                    case "arrow":g.DrawLine(p,-5,5,5,-5);g.DrawLine(p,-3,-5,5,-5);g.DrawLine(p,5,-5,5,3);break;
                    case "spotify":
                        Dot(g,0,0,11,color);
                        using(var arc=new Pen(Hex(0x0c1820),1.9f){StartCap=LineCap.Round,EndCap=LineCap.Round}){
                            for(int i=0;i<3;i++){arc.Width=2.1f-.35f*i;g.DrawBezier(arc,-7+i,-4+4*i,-3,-6+4*i,4-i,-5+4*i,7-i,-2.5f+i*3.65f);}
                        }break;
                    case "library":
                        g.DrawLine(p,-8,-7,-8,7);g.DrawLine(p,-3,-7,-3,7);g.DrawLine(p,2,-6,8,7);break;
                    case "wave":
                        int[] a={3,7,10,5,2};for(int i=0;i<5;i++)g.DrawLine(p,(i-2)*4,-a[i],(i-2)*4,a[i]);break;
                    case "settings":
                        for(int i=-1;i<2;i++){int q=i==0?4:-3;g.DrawLine(p,-8,6*i,q-3,6*i);g.DrawLine(p,q+3,6*i,8,6*i);g.DrawEllipse(p,q-2,6*i-2,4,4);}break;
                    case "walk":g.DrawPolygon(p,new[]{new Point(-9,0),new Point(0,-9),new Point(9,0),new Point(4,0),new Point(4,7),new Point(-4,7),new Point(-4,0)});break;
                    case "fire":using(var box=Box(new Rectangle(-6,-9,12,18),6))g.DrawPath(p,box);g.DrawLine(p,0,-5,0,-2);break;
                    case "volume":g.DrawPolygon(p,new[]{new Point(-9,-3),new Point(-5,-3),new Point(0,-7),new Point(0,7),new Point(-5,3),new Point(-9,3)});g.DrawArc(p,-2,-5,8,10,-49,98);g.DrawArc(p,-4,-8,14,16,-49,98);break;
                    case "help":Ring(g,0,0,9,color);g.DrawArc(p,-2.6f,-5,5.2f,5.2f,190,258);g.DrawLine(p,0,0,0,1);Dot(g,0,4.6f,1,color);break;
                    case "trash":g.DrawLine(p,-7,-5,7,-5);g.DrawLine(p,-2,-8,2,-8);g.DrawLines(p,new[]{new Point(-5,-2),new Point(-4,7),new Point(4,7),new Point(5,-2)});break;
                    case "up":case "down":
                        if(icon=="down")g.ScaleTransform(1,-1);
                        g.DrawLines(p,new[]{new Point(-5,2),new Point(0,-3),new Point(5,2)});break;
                    case "paste":
                        using(var box=Box(new Rectangle(-7,-7,14,16),3))g.DrawPath(p,box);
                        g.FillRectangle(b,-3,-9,6,4);g.DrawLine(p,-3,-1,3,-1);g.DrawLine(p,-3,3,1,3);break;
                }
            }
            g.Restore(state);
        }

        // The luminous ribbons are decorative. They never sample the user's audio.
        public static void Ribbons(Graphics g,Color main,Color other) {
            var s=g.Save();
            g.TranslateTransform(526,174);
            Glow(g,315,2,254,150,A(other,122));
            Glow(g,435,-39,170,121,A(main,132));
            var rng=new Random(49);
            for(int i=0;i<155;i++)Dot(g,rng.Next(38,495),rng.Next(-95,94),.35f+(float)rng.NextDouble()*.82f,A(Ink,rng.Next(18,120)));
            for(int layer=0;layer<3;layer++){
                for(int i=0;i<=50;i++){
                    float t=i/50f;
                    Color edge=Blend(main,Ink,.30);
                    Color cold=Blend(other,Hex(0x6ff9ff),.48);
                    Color warm=Blend(main,Hex(0xff88e6),.36);
                    int alpha=(int)(30+50*Math.Pow(t,4)+110*Math.Pow(t,25));
                    if(layer==2)alpha=alpha*2/3;
                    using(var grad=new LinearGradientBrush(new Rectangle(0,-120,520,240),Color.Transparent,main,0f))
                    using(var path=new GraphicsPath()){
                        grad.InterpolationColors=new ColorBlend{
                            Positions=new[]{0f,.14f,.42f,.62f,.85f,1f},
                            Colors=new[]{A(main,0),A(main,alpha/3),A(layer==1?cold:other,alpha),A(layer==0?warm:edge,alpha),A(layer==1?cold:warm,alpha),A(edge,alpha/3)}};
                        if(layer==0){
                            path.AddBezier(0,12,90,23,120,-72+52*t,206,0);
                            path.AddBezier(206,0,292,72-52*t,335,-100-36*t,408,-38-24*t);
                            path.AddBezier(408,-38-24*t,456,3-16*t,478,75-79*t,530,30);
                        }else if(layer==1){
                            path.AddBezier(0,11,98,-5,130,88-83*t,214,21);
                            path.AddBezier(214,21,298,-46+83*t,333,52-58*t,381,48);
                            path.AddBezier(381,48,429,44+58*t,465,-100+50*t,540,-12);
                        }else{
                            path.AddBezier(0,21,80,14,100,45,170,10-49*t);
                            path.AddBezier(170,10-49*t,240,-25-98*t,332,96-76*t,406,43-42*t);
                            path.AddBezier(406,43-42*t,480,-10-8*t,472,-100+70*t,512,-72);
                        }
                        using(var pen=new Pen(grad,i==50?1.5f:.77f))g.DrawPath(pen,path);
                    }
                }
            }
            g.Restore(s);
        }

        public static void Disc(Graphics g,int cx,int cy,Color accent){
            var s=g.Save();g.TranslateTransform(cx,cy);
            Dot(g,0,0,78,Hex(0x09091a));
            for(int i=0;i<360;i+=2){
                var f=Math.Pow(Math.Abs(Math.Cos((i-48)*Math.PI/180)),13);
                using(var b=new SolidBrush(Blend(Hex(0x12121f),accent,.36*f)))g.FillPie(b,-77,-77,154,154,i,3);
            }
            for(int r=31;r<77;r+=2)Ring(g,0,0,r,A(accent,r%8==1?68:34),.7f);
            Ring(g,0,0,77,A(Ink,75),1);
            Dot(g,0,0,29,accent);Dot(g,0,0,4,Base);g.Restore(s);
        }

        // A small, deterministic set of covers for local bookmarks. Never downloaded.
        public static Bitmap Cover(int kind) {
            var image=new Bitmap(320,320,PixelFormat.Format32bppPArgb);
            int[,] palettes={{0x211653,0x904cfc,0xff91d2,0xffebcc},{0x071c44,0x0e968e,0xaff7e6,0xeafafc},
                {0x391353,0xf44568,0xffad51,0xffeb97},{0x001744,0x3365e4,0xb2ccff,0xffe3fc},
                {0x311750,0xd163e0,0xffc499,0xffecdb},{0x061d39,0x1571ce,0x87f1ff,0xfbe7c8}};
            int k=kind%6;
            Color top=Hex(palettes[k,0]),mid=Hex(palettes[k,1]),low=Hex(palettes[k,2]),sun=Hex(palettes[k,3]);
            var rnd=new Random(75+k*41);
            using(var g=Graphics.FromImage(image)){
                Setup(g);
                using(var brush=new LinearGradientBrush(new Rectangle(0,0,320,320),top,mid,90f)){
                    brush.InterpolationColors=new ColorBlend{Positions=new[]{0f,.34f,.59f,1f},Colors=new[]{top,mid,low,top}};
                    g.FillRectangle(brush,0,0,320,320);
                }
                for(int i=0;i<270;i++)Dot(g,rnd.Next(320),rnd.Next(156),.4f+(float)rnd.NextDouble(),A(Ink,rnd.Next(35,175)));
                int x0=new[]{183,218,102,156,116,231}[k],y0=119+(k%3)*9,radius=k==0?64:42;
                Glow(g,x0,y0,148,120,A(low,240));
                using(var b=new LinearGradientBrush(new Rectangle(x0-radius,y0-radius,radius*2,2*radius),sun,low,90f))
                    g.FillEllipse(b,x0-radius,y0-radius,radius*2,2*radius);
                if(k==0)for(int j=0;j<7;j++)Line(g,A(mid,70+j*22),1+j*.7f,x0-radius,y0+8+8*j,x0+radius,y0+8+8*j);
                if(k==3||k==4){
                    var a=g.Save();g.TranslateTransform(x0,y0);g.RotateTransform(-25);
                    for(int r=0;r<6;r++)using(var p=new Pen(A(sun,130-r*10),1.5f))g.DrawArc(p,-98-r*3,-11-r,196+6*r,22+2*r,-13,210);
                    g.Restore(a);
                }
                for(int layer=0;layer<6;layer++){
                    var c=Blend(Blend(mid,low,.58),Hex(0x090922),.17+layer*.16);
                    float phase=(float)(rnd.NextDouble()*6);
                    var points=new PointF[163];float drift=0;
                    for(int j=0;j<=160;j++){
                        int x=2*j;
                        drift=drift*.89f+(float)rnd.NextDouble()*7-3.5f;
                        float h=(float)(140+layer*21+21*Math.Sin(x*.029+phase)+10*Math.Sin(x*.045+phase)+drift);
                        if(k==0||k==1)h-=(float)Math.Pow(Math.Abs(x-168)/150f,1.7)*52;
                        points[j]=new PointF(x,h);
                    }
                    points[161]=new PointF(320,320);points[162]=new PointF(0,320);
                    using(var b=new SolidBrush(c)){
                        g.FillPolygon(b,points);
                        if(k==1&&layer>=3)for(int j=0;j<160;j++){
                            float x=points[j].X,y=points[j].Y+7,h=rnd.Next(8,layer*7);
                            for(int i=0;i<3;i++)g.FillPolygon(b,new[]{new PointF(x-4,y-i*h*.23f),new PointF(x+4,y-i*h*.23f),new PointF(x,y-h*(.7f+.2f*i))});
                        }
                        if(k==2||k==5)for(int j=0;j<320;){
                            int w=rnd.Next(7,23),y=(int)points[j/2].Y-rnd.Next(11,48);g.FillRectangle(b,j,y,w,320-y);
                            for(int yy=y+5;yy<295;yy+=6)for(int xx=j+2;xx<j+w-2;xx+=4)if(rnd.Next(6)==0)Line(g,A(sun,100),1,xx,yy,xx+1,yy);
                            j+=w;
                        }
                    }
                }
                if(k!=2&&k!=5)for(int y=220;y<320;y++){
                    int w=(int)((y-220)*(.48+.008*(y-220)));
                    int x=166+(int)(Math.Sin(y*.083)*w*.43);
                    Color c=Blend(low,top,(y-220)/115.0);
                    Line(g,Blend(c,mid,rnd.NextDouble()*.67),1.8f,x-w*.7f,y,x+w*.7f,y);
                    if(y%2==0)Line(g,A(sun,110),1,x-rnd.Next(w/3+1),y,x+rnd.Next(w/3+1),y);
                }
                using(var white=new SolidBrush(A(Ink,18)))
                using(var dark=new SolidBrush(A(Base,18)))
                    for(int i=0;i<12000;i++)g.FillRectangle(rnd.Next(2)==0?white:dark,rnd.Next(320),rnd.Next(320),1,1);
            }
            return image;
        }

        public static void Album(Graphics g,Image image,int x,int y,int size,int radius) {
            var state=g.Save();
            var r=new Rectangle(x,y,size,size);
            using(var path=Box(r,radius)){
                g.SetClip(path,CombineMode.Intersect);
                g.DrawImage(image,r);
                g.Restore(state);
                using(var p=new Pen(A(Ink,52),1))g.DrawPath(p,path);
            }
        }
    }
}
