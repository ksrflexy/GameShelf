using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Linq;
namespace GameShelf {
partial class App {
 internal static Color Surface,Wash;
 internal static readonly string[][] themes={
 new[]{"Lavanta","#F3F1FC","#FFFFFF","#EAE6FC","#292443","#68637F","#694ED0"},
 new[]{"Nane","#EAF6F3","#FFFFFF","#D7F0E9","#153D39","#456961","#087766"},
 new[]{"Şeftali","#FFF3ED","#FFFDFC","#FFE6DC","#482E32","#805D5A","#B64836"},
 new[]{"Deniz","#EDF5FF","#FFFFFF","#DCEBFF","#1B3359","#526785","#265FBD"},
 new[]{"Gece","#17182B","#242640","#353855","#F8F6FF","#BDBED8","#C0ABFF"}};
 internal static int theme;
 static Color[] Palette(){return new[]{Navy,Surface,Card,Ink,Stone,Accent};}
 static void Colors(int i){
 theme=i;var c=themes[i].Skip(1).Select(ColorTranslator.FromHtml).ToArray();
 Navy=c[0];Surface=c[1];Card=c[2];Ink=c[3];Stone=c[4];Accent=c[5];Wash=Mix(Accent,Navy,11);
 }
 static void RefreshColors(Control c,Color[] old,Color[] next){
 for(int i=0;i<old.Length;i++)if(c.BackColor==old[i]){c.BackColor=next[i];break;}
 for(int i=0;i<old.Length;i++)if(c.ForeColor==old[i]){c.ForeColor=next[i];break;}
 if(!(c is NumericUpDown))foreach(Control child in c.Controls)RefreshColors(child,old,next);
 c.Invalidate();
 }
 readonly ToolTip tip=new ToolTip();
 void Swatches(){
 int selected;if(!int.TryParse(Read("theme"),out selected)||selected<0||selected>=themes.Length)selected=0;
 Colors(selected);
 for(int i=0;i<themes.Length;i++){
 int k=i;var b=Put(new Pill{Swatch=k,AccessibleName=themes[k][0],FlatStyle=FlatStyle.Flat},439+33*i,498,30,30);
 tip.SetToolTip(b,themes[k][0]);
 b.Click+=(o,e)=>Run(()=>{var prev=Palette();Colors(k);RefreshColors(this,prev,Palette());Keep("theme",k.ToString());});
 }
 L(T("Tema","Theme"),378,496,60,34,14,true,Stone);
 }
 internal static void Tile(Graphics g,Rectangle rect,Color color,int radius=18){
 if(rect.Width<3||rect.Height<3)return;
 int r=Math.Min(radius,Math.Min(rect.Width,rect.Height)/2);
 using(var path=Round(rect,r*2))using(var brush=new SolidBrush(color))g.FillPath(brush,path);
 }
 internal static void Circle(Graphics g,Color c,int x,int y,int d){
 using(var brush=new SolidBrush(c))g.FillEllipse(brush,x,y,d,d);
 }
 internal static void Cards(Graphics g,params Rectangle[] rects){
 g.SmoothingMode=SmoothingMode.AntiAlias;
 foreach(var r in rects){var shadow=r;shadow.Offset(0,3);Tile(g,shadow,Mix(Accent,Navy,8),23);Tile(g,r,Surface,23);}
 }
 internal static void ListStyle(ListBox box,bool playlist){
 box.BackColor=Surface;box.DrawMode=DrawMode.OwnerDrawFixed;box.ItemHeight=playlist?34:36;
 box.DrawItem+=(o,e)=>{
 if(e.Index<0||e.Index>=box.Items.Count)return;
 var g=e.Graphics;g.SmoothingMode=SmoothingMode.AntiAlias;var r=e.Bounds;string s=box.Items[e.Index].ToString();
 bool sel=(e.State&DrawItemState.Selected)!=0;
 using(var b=new SolidBrush(Surface))g.FillRectangle(b,r);
 if(sel)Tile(g,new Rectangle(1,r.Y+1,r.Width-3,r.Height-2),Card,17);
 Circle(g,sel?Accent:Card,7,r.Y+5,25);
 using(var f=Face(12,true))TextRenderer.DrawText(g,playlist?"♪":s.Substring(0,1).ToUpperInvariant(),f,new Rectangle(7,r.Y+5,25,25),sel?Navy:Accent,TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter);
 using(var f=Face(14,sel))TextRenderer.DrawText(g,s,f,new Rectangle(40,r.Y,r.Width-48,r.Height),sel?Accent:Ink,TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis|TextFormatFlags.NoPrefix);
 };
 }
}
class Pill:Button{
 public int Swatch=-1;bool over,down;
 public Pill(){SetStyle(ControlStyles.UserPaint|ControlStyles.OptimizedDoubleBuffer|ControlStyles.SupportsTransparentBackColor,true);Cursor=Cursors.Hand;}
 protected override void OnMouseEnter(EventArgs e){base.OnMouseEnter(e);over=true;Invalidate();}
 protected override void OnMouseLeave(EventArgs e){base.OnMouseLeave(e);over=down=false;Invalidate();}
 protected override void OnMouseDown(MouseEventArgs e){base.OnMouseDown(e);down=true;Invalidate();}
 protected override void OnMouseUp(MouseEventArgs e){base.OnMouseUp(e);down=false;Invalidate();}
 protected override void OnPaintBackground(PaintEventArgs e){
 var p=Parent;if(p==null)return;var s=e.Graphics.Save();e.Graphics.TranslateTransform(-Left,-Top);
 var a=new PaintEventArgs(e.Graphics,Bounds);InvokePaintBackground(p,a);InvokePaint(p,a);e.Graphics.Restore(s);
 }
 protected override void OnPaint(PaintEventArgs e){
 OnPaintBackground(e);var g=e.Graphics;g.SmoothingMode=SmoothingMode.AntiAlias;
 if(Swatch>=0){
 Color tint=ColorTranslator.FromHtml(App.themes[Swatch][6]);
 if(App.theme==Swatch||over){App.Circle(g,App.Ink,1,1,28);App.Circle(g,App.Navy,3,3,24);}
 App.Circle(g,tint,5,5,20);return;}
 var rect=new Rectangle(1,down?3:1,Width-2,Height-4);
 Color fill=over?App.Mix(App.Ink,BackColor,9):BackColor;
 App.Tile(g,rect,fill,Height/2);
 if(Focused&&ShowFocusCues)ControlPaint.DrawFocusRectangle(g,Rectangle.Inflate(rect,-12,-5));
 TextRenderer.DrawText(g,Text,Font,rect,ForeColor,TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter|TextFormatFlags.NoPrefix);
 }
}
class SoftPanel:Panel{
 public bool Audio;
 public SoftPanel(){DoubleBuffered=true;}
 protected override void OnPaint(PaintEventArgs e){
 base.OnPaint(e);var g=e.Graphics;
 if(Audio)g.TranslateTransform(AutoScrollPosition.X,AutoScrollPosition.Y);
 if(Audio)App.Cards(g,new Rectangle(20,83,425,482),new Rectangle(463,83,496,482),new Rectangle(20,582,939,49));
 else App.Cards(g,new Rectangle(12,65,261,460),new Rectangle(278,79,529,302),new Rectangle(278,391,529,134));
 foreach(TextBox t in Controls.OfType<TextBox>().Where(x=>x.Visible))App.Tile(g,new Rectangle(t.Left-8,t.Top-5,t.Width+16,t.Height+10),App.Card,16);
 if(Audio){
 int[] bars={9,19,12,27,37,22,12,29,14,9,19,8};
 for(int i=0;i<bars.Length;i++)App.Tile(g,new Rectangle(823+i*9,42-bars[i]/2,5,bars[i]),App.Accent,2);
 }else{
 App.Circle(g,App.Card,737,92,50);
 using(var pen=new Pen(App.Accent,2)){g.DrawEllipse(pen,748,103,28,28);g.DrawLine(pen,762,99,762,111);g.DrawLine(pen,762,123,762,135);g.DrawLine(pen,744,117,756,117);g.DrawLine(pen,768,117,780,117);}
 }
 }
}
}
