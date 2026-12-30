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
 Point origin; Panel arena,mixer,work;
 void Page(bool audio){
 var existing=audio?mixer:arena;
 if(existing==null){
 work=new SoftPanel{Audio=audio,Dock=DockStyle.Fill,BackColor=Navy};
 Controls.Add(work);
 var page=work;
 Btn("‹  GameShelf",26,20,145,()=>{page.Hide();if(audio){ClientSize=new Size(820,544);Location=origin;}});
 Txt(audio?"Smart Mix":"Pro Arena",193,18,275,45,24);
 if(audio){mixer=work;MixUI();}else{arena=work;Profiles();}
 existing=work;
 }
 if(audio){origin=Location;var a=Screen.FromControl(this).WorkingArea;ClientSize=new Size(Math.Min(980,a.Width-24),Math.Min(648,a.Height-56));Left=Math.Max(a.Left,Math.Min(origin.X-80,a.Right-Width));Top=Math.Max(a.Top,Math.Min(origin.Y-52,a.Bottom-Height));}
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
 var panel=work;
 panel.AutoScroll=true;panel.AutoScrollMinSize=new Size(979,645);
 Txt("Spotify",44,102,250,36,23);
 Txt("Çalma listelerim",44,141,270,26,15).ForeColor=Stone;
 var lists=PutIn(new ListBox{BackColor=Surface,ForeColor=Ink,BorderStyle=BorderStyle.None,IntegralHeight=false,DrawMode=DrawMode.OwnerDrawFixed,ItemHeight=55,Cursor=Cursors.Hand,AccessibleName="Spotify listeleri"},42,179,381,220);
 lists.DrawItem+=(s,e)=>{
 if(e.Index<0||e.Index>=lists.Items.Count)return;
 var g=e.Graphics;g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
 var b=e.Bounds;bool selected=(e.State&DrawItemState.Selected)!=0;
 using(var brush=new SolidBrush(Surface))g.FillRectangle(brush,b);
 if(selected)Tile(g,new Rectangle(0,b.Y+2,b.Width-2,51),Card,18);
 Circle(g,selected?Accent:Card,9,b.Y+9,37);
 using(var pen=new Pen(selected?Navy:Accent,3)){
 int[] h={5,14,21,11,6};for(int j=0;j<h.Length;j++)g.DrawLine(pen,19+4*j,b.Y+27-h[j]/2,19+4*j,b.Y+27+h[j]/2);}
 using(var f=Face(15,selected))TextRenderer.DrawText(g,lists.Items[e.Index].ToString(),f,new Rectangle(58,b.Y,b.Width-108,55),Ink,TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis|TextFormatFlags.NoPrefix);
 TickRow.Mark(g,b.Width-37,b.Y+16,selected);
 };
 var empty=Txt("İlk listeni ekle\n\nSpotify’da Paylaş → Bağlantıyı kopyala.\nArdından sağ üstteki + Liste’ye tıkla.",55,199,350,146,15);
 empty.TextAlign=ContentAlignment.MiddleCenter;empty.ForeColor=Stone;
 var saved=Read("playlist-links").Split('\n').Select(x=>x.Trim().Split('|')).Where(x=>x.Length==2&&Playlist("spotify:playlist:"+x[1])!=null).ToList();
 Action open=()=>{if(lists.SelectedIndex>=0&&lists.SelectedIndex<saved.Count)Process.Start(new ProcessStartInfo("spotify:playlist:"+saved[lists.SelectedIndex][1]){UseShellExecute=true});};
 lists.DoubleClick+=(o,e)=>Run(open);
 var launch=Btn("Spotify’da aç",43,408,209,open,true);
 Button remove=null;
 Action<int> render=index=>{lists.BeginUpdate();lists.Items.Clear();foreach(var x in saved)lists.Items.Add(x[0]);lists.EndUpdate();
 bool any=saved.Count>0;lists.Visible=launch.Enabled=remove.Enabled=any;empty.Visible=!any;if(any)lists.SelectedIndex=Math.Min(index,saved.Count-1);};
 Action<int> save=index=>{Keep("playlist-links",string.Join("\n",saved.Select(a=>string.Join("|",a))));render(index);};
 remove=Btn("Kısayolu sil",260,408,161,()=>{int i=lists.SelectedIndex;if(i>=0&&Ask(saved[i][0]+" kısayolu kaldırılsın mı?")){saved.RemoveAt(i);save(i);}});
 render(0);
 Btn("+ Liste",314,104,107,()=>{
 using(var dialog=new Form{Text="Spotify listesi ekle",BackColor=Navy,ForeColor=Ink,Font=Face(15),ClientSize=new Size(452,248),StartPosition=FormStartPosition.CenterParent,FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false,MinimizeBox=false}){
 var name=new TextBox{Bounds=new Rectangle(24,47,402,32),Font=Face(17),BackColor=Surface,ForeColor=Ink};
 var link=new TextBox{Bounds=new Rectangle(24,118,402,32),Font=Face(17),BackColor=Surface,ForeColor=Ink};
 var ok=new Pill{Text="Kaydet",Bounds=new Rectangle(237,182,189,42),BackColor=Accent,ForeColor=Navy,FlatStyle=FlatStyle.Flat};
 var cancel=new Pill{Text="Vazgeç",Bounds=new Rectangle(24,182,189,42),BackColor=Card,ForeColor=Ink,FlatStyle=FlatStyle.Flat,DialogResult=DialogResult.Cancel};
 dialog.Controls.AddRange(new Control[]{new Label{Text="Liste adı",Bounds=new Rectangle(24,18,402,25)},name,new Label{Text="Spotify çalma listesi bağlantısı",Bounds=new Rectangle(24,89,402,25)},link,ok,cancel});
 dialog.AcceptButton=ok;dialog.CancelButton=cancel;
 ok.Click+=(o,e)=>{if(Playlist(link.Text)==null||string.IsNullOrWhiteSpace(name.Text)||name.Text.Contains("|")){MessageBox.Show(dialog,"Liste adını ve Spotify bağlantısını kontrol et.");return;}dialog.DialogResult=DialogResult.OK;};
 if(dialog.ShowDialog(this)==DialogResult.OK){string id=Playlist(link.Text);saved.RemoveAll(x=>x[1]==id);saved.Insert(0,new[]{name.Text.Trim(),id});save(0);}
 }});
 Txt("Spotify oynatma kontrolleri",44,454,370,29,13).ForeColor=Stone;
 Btn("Önceki",43,490,106,()=>Audio.Media(12));Btn("Oynat / Dur",156,490,150,()=>Audio.Media(14),true);Btn("Sonraki",313,490,108,()=>Audio.Media(11));
 Txt("Otomatik ses",487,102,275,36,23);
 Txt("CS2  •  VALORANT",768,108,172,26,14).ForeColor=Accent;
 Txt("Oyun sırasında müzik tavanı",488,153,319,27,15).ForeColor=Stone;
 var value=Txt("",840,146,90,38,22);value.TextAlign=ContentAlignment.MiddleRight;value.ForeColor=Accent;
 var bar=PutIn(new VolumeBar{BackColor=Surface,AccessibleName="Müzik tavanı"},489,185,441,33);
 var opt=Read("mix-options").Trim().Split(',');
 int cap=40;if(opt.Length!=4||!int.TryParse(opt[0],out cap)||cap<1||cap>100){cap=40;opt=new[]{"40","1","1","1"};}
 bar.Level=cap;
 var rows=new TickRow[3];
 string[] names={"Shift ile yürürken","Sol tık basılıyken","Oyun sesi yükseldiğinde"};
 string[] notes={"Müziği %25 kıs","Müziği %68 kıs","Ses zirvelerinde %68 kıs"};
 for(int i=0;i<3;i++)rows[i]=PutIn(new TickRow{Text=names[i],Detail=notes[i],Checked=opt[i+1]=="1",BackColor=Surface,AccessibleName=names[i]},486,228+i*77,450,69);
 Action update=()=>{value.Text="%"+bar.Level;for(int i=0;i<3;i++){rows[i].Level=bar.Level*Audio.Factor(i==0,i!=0);rows[i].Invalidate();}};
 Action persist=()=>Run(()=>Keep("mix-options",bar.Level+","+string.Join(",",rows.Select(x=>x.Checked?"1":"0"))));
 bar.Changed=update;bar.Saved=persist;foreach(var row in rows)row.CheckedChanged+=(o,e)=>{update();persist();};update();
 state=Txt("Kapalı   •   Önce Spotify masaüstünde bir parça başlat.",43,586,892,40);state.ForeColor=Stone;
 beat=new Timer{Interval=80};beat.Tick+=(s,e)=>{try{state.Text=audioEngine.Step(bar.Level/100f,rows[0].Checked,rows[1].Checked,rows[2].Checked);}catch(Exception err){StopAudio();state.Text="Durduruldu • "+err.Message+"  Ses düzeyini kontrol et.";}};
 Btn("Smart Mix’i aç",487,490,266,()=>{if(audioEngine==null){audioEngine=new Audio();beat.Start();}},true);
 Btn("Durdur",761,490,172,StopAudio);
 }
}
class TickRow:CheckBox{
 public string Detail;public float Level;
 public TickRow(){SetStyle(ControlStyles.UserPaint|ControlStyles.OptimizedDoubleBuffer,true);AutoSize=false;Cursor=Cursors.Hand;}
 public static void Mark(Graphics g,int x,int y,bool on){
 App.Circle(g,on?App.Accent:App.Stone,x,y,23);
 if(!on){App.Circle(g,App.Surface,x+1,y+1,21);return;}
 using(var pen=new Pen(App.Navy,2.6f))g.DrawLines(pen,new[]{new Point(x+5,y+12),new Point(x+10,y+16),new Point(x+18,y+7)});
 }
 protected override void OnPaint(PaintEventArgs e){
 var g=e.Graphics;g.Clear(App.Surface);g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
 App.Tile(g,new Rectangle(1,1,Width-2,Height-2),Checked?App.Card:App.Navy,20);
 Mark(g,17,23,Checked);
 using(var f=new Font("Segoe UI",12,FontStyle.Bold))TextRenderer.DrawText(g,Text,f,new Point(53,11),App.Ink);
 using(var f=new Font("Segoe UI",10))TextRenderer.DrawText(g,Detail,f,new Point(54,36),App.Stone);
 using(var f=new Font("Segoe UI",13,FontStyle.Bold))TextRenderer.DrawText(g,Checked?"%"+Level.ToString("0.#"):"Kapalı",f,new Rectangle(325,0,105,Height),Checked?App.Accent:App.Stone,TextFormatFlags.Right|TextFormatFlags.VerticalCenter);
 if(Focused&&ShowFocusCues)ControlPaint.DrawFocusRectangle(g,new Rectangle(10,7,Width-20,Height-14));
 }
}
class VolumeBar:Control{
 public int Level;public Action Changed,Saved;
 public VolumeBar(){DoubleBuffered=true;Cursor=Cursors.Hand;TabStop=true;}
 void Set(int n){Level=Math.Max(1,Math.Min(100,n));Invalidate();Changed();}
 protected override void OnMouseDown(MouseEventArgs e){if(e.Button==MouseButtons.Left){Focus();Capture=true;Set((e.X-11)*100/(Width-22));}}
 protected override void OnMouseMove(MouseEventArgs e){if(Capture&&e.Button==MouseButtons.Left)Set((e.X-11)*100/(Width-22));}
 protected override void OnMouseUp(MouseEventArgs e){Capture=false;Saved();}
 protected override bool IsInputKey(Keys k){return k==Keys.Left||k==Keys.Right||base.IsInputKey(k);}
 protected override void OnKeyDown(KeyEventArgs e){if(e.KeyCode==Keys.Left||e.KeyCode==Keys.Right){Set(Level+(e.KeyCode==Keys.Left?-1:1));Saved();}}
 protected override void OnPaint(PaintEventArgs e){
 var g=e.Graphics;g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
 int x=11+(Width-22)*Level/100;
 App.Tile(g,new Rectangle(6,12,Width-12,9),App.Card,4);App.Tile(g,new Rectangle(6,12,x-5,9),App.Accent,4);
 App.Circle(g,App.Accent,x-11,5,22);App.Circle(g,App.Surface,x-5,11,10);
 if(Focused&&ShowFocusCues)ControlPaint.DrawFocusRectangle(g,ClientRectangle);
 }
}
}
