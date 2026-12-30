using System.Drawing.Drawing2D;
using System;
using System.Linq;
using System.IO;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Collections.Generic;
namespace GameShelf {
partial class App {
 Panel arena,mixer,work;
 void Page(bool audio){
 var existing=audio?mixer:arena;
 if(existing==null){
 work=audio?(Panel)new MixPanel():new SoftPanel{BackColor=Navy};work.Dock=DockStyle.Fill;
 Controls.Add(work);
 var page=work;
 if(!audio){Btn("‹  GameShelf",26,20,145,()=>page.Hide());Txt("Pro Arena",193,18,275,45,24);}
 if(audio){mixer=work;MixUI();}else{arena=work;Profiles();}
 existing=work;
 }
 existing.Show();existing.BringToFront();
 }
 TControl PutIn<TControl>(TControl c,int x,int y,int w,int h) where TControl:Control{
 c.SetBounds(x,y,w,h);work.Controls.Add(c);return c;}
 Label Txt(string s,int x,int y,int w,int h,int size=14){
 return PutIn(new Label{BackColor=Color.Transparent,Text=s,Font=Face(size,size>=16||size==14),ForeColor=Ink,TextAlign=ContentAlignment.MiddleLeft},x,y,w,h);}
 Button Btn(string s,int x,int y,int w,Action f,bool hot=false){
 var b=PutIn(new Pill{Text=s,Font=Face(14,true),FlatStyle=FlatStyle.Flat,BackColor=hot?Accent:Card,ForeColor=hot?Navy:Ink},x,y,w,39);
 b.FlatAppearance.BorderSize=0;b.Click+=(o,e)=>Run(f);return b;}
 TextBox Input(int x,int y,int w){return PutIn(new TextBox{BackColor=Card,ForeColor=Ink,Font=Face(17),BorderStyle=BorderStyle.None},x+8,y+3,w-16,30);}
 static string[][] Data(){
 using(var r=new StreamReader(typeof(App).Assembly.GetManifestResourceStream("Players.txt")))
 return r.ReadToEnd().Split(new[]{'\n'},StringSplitOptions.RemoveEmptyEntries).Select(l=>l.Trim().Split('|')).ToArray();}
 static double Num(string n){return double.Parse(n,CultureInfo.InvariantCulture);}
 static string Sens(string[] a,int dpi){return (Num(a[2])*Num(a[3])/dpi).ToString("0.#####",CultureInfo.InvariantCulture);}
 void Profiles(){
 var all=Data();string game="CS2";string[] cur=null;
 Txt("Oyuncu ara",26,63,238,25,13);var search=Input(26,92,238);var names=PutIn(new ListBox{BackColor=Card,ForeColor=Ink,BorderStyle=BorderStyle.None,Font=Face(17),IntegralHeight=false},26,133,238,370);
 ListStyle(names,false);var title=Txt("",290,83,426,43,24);title.ForeColor=Accent;
 var stats=Txt("",290,132,510,32,16);
 Txt("Kendi DPI değerin",290,174,155,32);
 var dpi=PutIn(new NumericUpDown{BackColor=Card,ForeColor=Ink,BorderStyle=BorderStyle.None,Minimum=50,Maximum=64000,Value=800,Increment=50},453,178,90,30);
 var calc=Txt("",551,172,245,34);
 var code=Input(290,220,500);code.ReadOnly=true;
 var help=Txt("",290,303,501,76);
 var msg=Txt("",290,397,506,50);msg.ForeColor=Accent;
 Action update=()=>{
 if(cur==null)return;
 calc.Text="Sens   "+Sens(cur,(int)dpi.Value);};
 dpi.ValueChanged+=(s,e)=>update();
 names.SelectedIndexChanged+=(s,e)=>{
 if(names.SelectedIndex<0)return;
 cur=all.First(a=>a[0]==game&&a[1]==names.Text);
 title.Text=game+"    /    "+cur[1];
 stats.Text=cur[2]+" DPI     •     Sens "+cur[3]+"     •     "+cur[4]+"     •     "+(Num(cur[2])*Num(cur[3])).ToString("0.##")+" eDPI";
 code.Text=cur[5];msg.Text="DPI değerini gir ve ayarını kopyala.";update();};
 Action reload=()=>{
 cur=null;names.Items.Clear();title.Text="Eşleşme yok";calc.Text=stats.Text=code.Text=msg.Text="";
 help.Text=game=="CS2"?"Oyun → Nişangâh → Paylaş / İçe aktar. Önce eski kodunu kaydet. Hassasiyet komutunu geliştirici konsoluna yapıştır.":"Ayarlar → Nişangâh → Profil kodunu içe aktar. Hassasiyeti Genel sekmesinden, çözünürlüğü Video sekmesinden ayarla.";
 foreach(var a in all.Where(a=>a[0]==game&&a[1].IndexOf(search.Text,StringComparison.OrdinalIgnoreCase)>=0).OrderBy(a=>a[1]))names.Items.Add(a[1]);
 if(names.Items.Count>0)names.SelectedIndex=0;};
 search.TextChanged+=(s,e)=>reload();
 Btn("CS2   /   25",485,20,133,()=>{game="CS2";search.Clear();reload();});
 Btn("VALORANT   /   20",628,20,163,()=>{game="VALORANT";search.Clear();reload();});
 Btn("Nişangâh kodunu kopyala",290,260,246,()=>{if(cur!=null){Clipboard.SetText(cur[5]);msg.Text="Kod hazır. Oyun içinde yapıştır ve onayla."; }},true);
 Btn("Hassasiyeti kopyala",545,260,245,()=>{if(cur!=null){Clipboard.SetText((game=="CS2"?"sensitivity ":"")+Sens(cur,(int)dpi.Value));msg.Text="Kendi DPI değerine uyarlanmış hassasiyet kopyalandı."; }});
 Txt("Arşiv • 30.12.2026    /    Farklı dönemlerden örnekler.\nBazı CS2 kodları dönüştürülmüştür. Kaynaklar OKU.txt içinde.",290,445,507,62,13).ForeColor=Stone;
 reload();
 }
 static string Playlist(string s){
 var m=Regex.Match(s.Trim(),@"^(?:https://open\.spotify\.com/(?:intl-[a-z]{2}/)?playlist/|spotify:playlist:)([a-zA-Z0-9]{22})(?:\?[^\s]*)?$");
 return m.Success?m.Groups[1].Value:null;}
 static void ExtraTest(){
 var a=Data();Assert(a.Length==45&&a.All(x=>x.Length==6&&Regex.IsMatch(x[5],x[0]=="CS2"?@"^CS\w{44}$":@"^0;[\w;.]+$")&&Num(Sens(x,800))>0));
 Assert(a.Select(x=>x[0]+x[1]).Distinct().Count()==45);
 Assert(Sens(new[]{"","", "400","2"},800)=="1");Assert(Playlist("https://open.spotify.com/playlist/1234567890123456789012?si=abc")!=null&&Playlist("https://example.org/playlist/1234567890123456789012")==null);
 Assert(Audio.Factor(true,false)==.75f&&Audio.Factor(true,true)==.32f&&Audio.Factor(false,false)==1);
 }
 Audio audioEngine;Timer beat;Label state;
 void StopAudio(){
 if(beat!=null)beat.Stop();
 if(audioEngine!=null){state.Text=audioEngine.Stop()?"Kapalı • Ses geri yüklendi.":"Ses geri yüklenemedi. Windows ses karıştırıcısını kontrol et.";audioEngine=null;}}
 void MixUI(){
 var page=work;
 Color ink=MixPanel.Ink,accent=MixPanel.Lilac,muted=Color.FromArgb(175,183,203);
 Func<string,int,int,int,int,Label> text=(s,x,y,w,size)=>{
 var t=Txt(s,x,y,w,30,size);t.ForeColor=ink;t.UseMnemonic=false;return t;};
 Func<string,int,int,int,int,Action,MixButton> btn=(s,x,y,w,k,fn)=>{
 var b=PutIn(new MixButton{Text=s,Kind=k,Font=Face(14,true)},x,y,w,44);
 b.Click+=(o,e)=>Run(fn);return b;};
 btn("‹  GameShelf",17,6,150,0,()=>page.Hide());
 text("Smart Mix",189,13,290,25).ForeColor=Color.FromArgb(222,212,255);
 text("SPOTIFY   /   MASAÜSTÜ",19,63,310,14).ForeColor=accent;
 Func<int,int,string,TextBox> field=(x,w,n)=>PutIn(new TextBox{AccessibleName=n,BackColor=MixPanel.Field,ForeColor=ink,Font=Face(16),BorderStyle=BorderStyle.None},x,105,w,25);
 var name=field(33,147,"Liste adı");var link=field(222,400,"Spotify çalma listesi bağlantısı");
 text("Liste adı",19,126,170,13).ForeColor=muted;text("Spotify çalma listesi bağlantısı",207,126,428,13).ForeColor=muted;
 var lists=PutIn(new ListBox{BackColor=MixPanel.Field,ForeColor=ink,BorderStyle=BorderStyle.None,IntegralHeight=false,DrawMode=DrawMode.OwnerDrawFixed,ItemHeight=33,Cursor=Cursors.Hand,AccessibleName="Spotify listeleri"},25,174,420,99);
 lists.DrawItem+=(o,e)=>{
 if(e.Index<0||e.Index>=lists.Items.Count)return;
 var r=e.Bounds;var g=e.Graphics;bool on=(e.State&DrawItemState.Selected)!=0;
 using(var brush=new SolidBrush(MixPanel.Field))g.FillRectangle(brush,r);
 MixPanel.Shape(g,new Rectangle(1,r.Top+2,r.Width-3,29),on?"#365F9E":"#303A4D",on?"#6655A3":"#303649",on?"#8A9DE6":"#40485B");
 if(on)using(var brush=new SolidBrush(ink))g.FillPolygon(brush,new[]{new Point(15,r.Top+11),new Point(15,r.Top+22),new Point(24,r.Top+16)});
 using(var f=Face(15))TextRenderer.DrawText(g,lists.Items[e.Index].ToString(),f,new Rectangle(on?31:12,r.Y,r.Width-40,33),ink,TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis|TextFormatFlags.NoPrefix);
 };
 var empty=text("İlk listeni eklemek için Spotify bağlantısını yapıştır.",40,204,396,13);
 var saved=Read("playlist-links").Split('\n').Select(x=>x.Trim().Split('|')).Where(x=>x.Length==2&&Playlist("spotify:playlist:"+x[1])!=null).ToList();
 Action open=()=>{int i=lists.SelectedIndex;if(i>=0&&i<saved.Count)Process.Start(new ProcessStartInfo("spotify:playlist:"+saved[i][1]){UseShellExecute=true});};
 lists.DoubleClick+=(o,e)=>Run(open);
 var launch=btn("Spotify’da aç",465,165,166,1,open);
 MixButton remove=null;
 Action<int> render=i=>{lists.BeginUpdate();lists.Items.Clear();foreach(var x in saved)lists.Items.Add(x[0]);lists.EndUpdate();
 bool any=saved.Count>0;lists.Visible=launch.Enabled=remove.Enabled=any;empty.Visible=!any;if(any)lists.SelectedIndex=Math.Min(i,saved.Count-1);};
 Action<int> save=i=>{Keep("playlist-links",string.Join("\n",saved.Select(a=>string.Join("|",a))));render(i);};
 remove=btn("Listeden kaldır",640,165,164,0,()=>{int i=lists.SelectedIndex;if(i>=0&&Ask(saved[i][0]+" kısayolu kaldırılsın mı?")){saved.RemoveAt(i);save(i);}});
 render(0);
 btn("＋  Liste ekle",650,93,154,2,()=>{
 string id=Playlist(link.Text);if(id==null||string.IsNullOrWhiteSpace(name.Text)||name.Text.Contains("|"))throw new Exception("Liste adını ve Spotify bağlantısını kontrol et.");
 saved.RemoveAll(x=>x[1]==id);saved.Insert(0,new[]{name.Text.Trim(),id});save(0);name.Clear();link.Clear();});
 btn("Önceki",465,223,98,0,()=>Audio.Media(12));btn("Oynat / Dur",568,223,132,0,()=>Audio.Media(14));btn("Sonraki",705,223,99,0,()=>Audio.Media(11));
 text("OTOMATİK SES   /   CS2 + VALORANT",19,295,550,14).ForeColor=accent;
 text("Oyun sırasında Spotify ses tavanı (%)",19,337,310,14);
 var opt=Read("mix-options").Trim().Split(',');int init;
 if(opt.Length!=4||!int.TryParse(opt[0],out init)||init<1||init>100){init=40;opt=new[]{"40","1","1","1"};}
 var cap=PutIn(new NumericUpDown{Minimum=1,Maximum=100,Value=init,Font=Face(16),BackColor=MixPanel.Field,ForeColor=ink,BorderStyle=BorderStyle.None,AccessibleName="Müzik tavanı"},357,342,54,24);
 text("Ses tavanı",19,390,109,17).ForeColor=accent;
 var levels=text("",127,390,650,15);
 var rules=new ContextMenuStrip{Renderer=new MixMenu(),ShowCheckMargin=true,ShowImageMargin=false,Font=Face(16),BackColor=MixPanel.Field,ForeColor=ink};
 var checks=new[]{"Shift ile yürürken   −%25","Sol tık basılıyken   −%68","Oyun sesi yükseldiğinde   −%68"}.Select((s,i)=>new ToolStripMenuItem(s){Checked=opt[i+1]=="1",CheckOnClick=true}).ToArray();
 Action update=()=>{
 float n=(float)cap.Value;string both=checks[1].Checked&&checks[2].Checked?"Sol tık veya yüksek ses":checks[1].Checked?"Sol tık":checks[2].Checked?"Yüksek ses":"Yoğun an";
 levels.Text="Oyun  %"+n+"      •      Shift  "+(checks[0].Checked?"%"+(n*.75f).ToString("0.#"):"kapalı")+"      •      "+both+"  "+(checks[1].Checked||checks[2].Checked?"%"+(n*.32f).ToString("0.#"):"kapalı");};
 Action changed=()=>Run(()=>{update();Keep("mix-options",cap.Value+","+string.Join(",",checks.Select(x=>x.Checked?"1":"0")));});
 foreach(var check in checks){rules.Items.Add(check);check.CheckedChanged+=(o,e)=>changed();}
 rules.Closing+=(o,e)=>{if(e.CloseReason==ToolStripDropDownCloseReason.ItemClicked)e.Cancel=true;};
 page.ContextMenuStrip=rules;page.Disposed+=(o,e)=>rules.Dispose();
 cap.ValueChanged+=(o,e)=>changed();update();
 btn("Düzenle",668,6,91,0,()=>rules.Show(page,520,51));
 btn("•••",762,6,42,0,()=>MessageBox.Show(this,"Düzenle ile ses kısma kurallarını seç.\nSpotify listesini eklemek için adını ve bağlantısını yaz.\nMüziği Spotify masaüstünde başlat ve aynı ses çıkışını kullan.","Smart Mix"));
 text("Sadece oyun öndeyken çalışır. Ses ve tuşlar kaydedilmez.",19,422,780,14).ForeColor=muted;
 state=text("Kapalı • Önce Spotify masaüstünde bir parça başlat.",47,460,739,14);state.AutoEllipsis=true;
 beat=new Timer{Interval=80};beat.Tick+=(s,e)=>{try{state.Text=audioEngine.Step((float)cap.Value/100,checks[0].Checked,checks[1].Checked,checks[2].Checked);}catch(Exception err){StopAudio();state.Text="Durduruldu • "+err.Message+"  Ses düzeyini kontrol et.";}};
 btn("Etkinleştir",470,330,166,1,()=>{if(audioEngine==null){audioEngine=new Audio();beat.Start();}});
 btn("Durdur",640,330,164,0,StopAudio);
 }
}
class MixPanel:Panel{
 internal static Color Ink=C("#EBEFFB"),Field=C("#222A3B"),Lilac=C("#C5ACFA");
 public MixPanel(){DoubleBuffered=true;BackColor=C("#101420");}
 internal static Color C(string h){return ColorTranslator.FromHtml(h);}
 internal static void Shape(Graphics g,Rectangle r,string a,string b,string edge,int round=0){
 g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
 using(var path=App.Round(r,round==0?r.Height:round))
 using(var brush=new System.Drawing.Drawing2D.LinearGradientBrush(r,C(a),C(b),10f))
 using(var p=new Pen(C(edge))){g.FillPath(brush,path);g.DrawPath(p,path);}
 }
 protected override void OnPaint(PaintEventArgs e){
 var g=e.Graphics;
 using(var bg=new System.Drawing.Drawing2D.LinearGradientBrush(new Rectangle(0,0,820,544),C("#0D111B"),C("#191F35"),35f))g.FillRectangle(bg,ClientRectangle);
 foreach(var r in new[]{new Rectangle(18,96,176,35),new Rectangle(206,96,432,35),new Rectangle(332,335,86,34),new Rectangle(113,388,608,34),new Rectangle(18,458,500,34)})Shape(g,r,"#222A3B","#222A3B","#414B61");
 Shape(g,new Rectangle(18,167,434,113),"#222A3B","#222A3B","#414B61",22);
 foreach(var r in new[]{new Rectangle(654,98,146,34),new Rectangle(469,170,158,34),new Rectangle(474,335,158,34)}){
 for(int i=12;i>0;i--)using(var path=App.Round(Rectangle.Inflate(r,i,i),34+i*2))using(var br=new SolidBrush(Color.FromArgb(4,Lilac)))g.FillPath(br,path);}
 App.Circle(g,Lilac,342,347,10);App.Circle(g,C("#AEB9CC"),30,470,9);
 }
}
class MixButton:Button{
 public int Kind;bool hover;
 public MixButton(){FlatStyle=FlatStyle.Flat;FlatAppearance.BorderSize=0;Cursor=Cursors.Hand;DoubleBuffered=true;}
 protected override void OnMouseEnter(EventArgs e){base.OnMouseEnter(e);hover=true;Invalidate();}
 protected override void OnMouseLeave(EventArgs e){base.OnMouseLeave(e);hover=false;Invalidate();}
 protected override void OnPaint(PaintEventArgs e){
 var g=e.Graphics;var t=g.Save();g.TranslateTransform(-Left,-Top);var a=new PaintEventArgs(g,Bounds);InvokePaintBackground(Parent,a);InvokePaint(Parent,a);g.Restore(t);
 var r=new Rectangle(2,3,Width-5,Height-7);
 bool bright=Kind!=0&&Enabled;
 MixPanel.Shape(g,r,bright?(Kind==2?"#E6E3FF":"#D0B7FF"):"#212A3B",bright?(Kind==2?"#C6C0FA":"#AC8AEC"):"#262C41",hover||Focused?"#E3D6FF":bright?"#D6C5FF":"#45506A");
 var c=!Enabled?Color.FromArgb(147,152,179):bright?MixPanel.C("#19152D"):MixPanel.Ink;
 int x=12,y=22;
 using(var p=new Pen(c,1.6f))using(var b=new SolidBrush(c)){
 switch(Text){
 case "Spotify’da aç":g.FillEllipse(b,x,y-8,16,16);using(var pen=new Pen(MixPanel.Lilac,1.3f))for(int i=-4;i<=2;i+=3)g.DrawArc(pen,x+2,y+i,12,6,200,130);break;
 case "Listeden kaldır":g.DrawEllipse(p,x,y-7,14,14);g.DrawLine(p,x+3,y,x+11,y);break;
 case "Etkinleştir":x=30;g.DrawArc(p,x,y-7,14,14,-60,300);g.DrawLine(p,x+7,y-9,x+7,y);break;
 case "Oynat / Dur":g.FillRectangle(b,x,y-5,3,10);g.FillRectangle(b,x+5,y-5,3,10);break;
 case "Önceki":case "Sonraki":bool prev=Text=="Önceki";int v=prev?x:x+10,z=prev?x+10:x;g.FillPolygon(b,new[]{new Point(v,y),new Point(z,y-6),new Point(z,y+6)});g.DrawLine(p,v,y-6,v,y+6);break;
 default:x=0;break;}
 }
 if(x>0)r.X+=10;
 TextRenderer.DrawText(g,Text,Font,r,c,TextFormatFlags.VerticalCenter|TextFormatFlags.HorizontalCenter|TextFormatFlags.NoPadding);
 }
}
}
namespace GameShelf {
class MixMenu:ToolStripProfessionalRenderer{
 protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e){e.Graphics.Clear(MixPanel.Field);}
 protected override void OnRenderImageMargin(ToolStripRenderEventArgs e){}
 protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e){
 using(var b=new SolidBrush(e.Item.Selected?MixPanel.C("#45436C"):MixPanel.Field))e.Graphics.FillRectangle(b,0,0,e.Item.Width,e.Item.Height);
 }
 protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e){e.TextColor=MixPanel.Ink;base.OnRenderItemText(e);}
 protected override void OnRenderItemCheck(ToolStripItemImageRenderEventArgs e){
 int x=e.ImageRectangle.Left+2,y=e.Item.Height/2;
 using(var pen=new Pen(MixPanel.Lilac,2))e.Graphics.DrawLines(pen,new[]{new Point(x,y),new Point(x+4,y+4),new Point(x+12,y-5)});
 }
}
}
