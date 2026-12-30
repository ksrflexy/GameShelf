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
 Panel arena,work;
 MixDesk mixer;
 List<Control> tabStops=new List<Control>();
 Rectangle homeBounds;
 void Page(bool audio){
    if(audio) {
        if(mixer==null){
            mixer=new MixDesk(ReturnHome, Read, Keep, Playlist, Ask);
            Controls.Add(mixer);
        }
        homeBounds=Bounds;
        tabStops=Controls.Cast<Control>().Where(c=>c!=mixer&&c.TabStop&&c.Visible).ToList();
        foreach(var c in tabStops)c.TabStop=false;
        var area=Screen.FromControl(this).WorkingArea;
        int maxWidth=area.Width-(Width-ClientSize.Width)-12;
        int maxHeight=area.Height-(Height-ClientSize.Height)-12;
        double scale=Math.Min(1.0,Math.Min(maxWidth/(double)MixDesk.W,maxHeight/(double)MixDesk.H));
        SuspendLayout();
        mixer.Show();
        mixer.BringToFront();
        ClientSize=new Size((int)(MixDesk.W*scale),(int)(MixDesk.H*scale));
        Left=Math.Max(area.Left,Math.Min(area.Right-Width,homeBounds.Left+(homeBounds.Width-Width)/2));
        Top=Math.Max(area.Top,Math.Min(area.Bottom-Height,homeBounds.Top+(homeBounds.Height-Height)/2));
        ResumeLayout(true);
        mixer.OnEnterPage();
        return;
    }
    if(arena==null){
        work=arena=new SoftPanel{BackColor=Navy,Dock=DockStyle.Fill};
        Controls.Add(work);
        Btn("‹  GameShelf",26,20,145,()=>arena.Hide());
        Txt("Pro Arena",193,18,275,45,24);
        Profiles();
    }
    arena.Show();
    arena.BringToFront();
 }
 void ReturnHome(){
    mixer.Hide();
    Bounds=homeBounds;
    foreach(var c in tabStops)c.TabStop=true;
    tabStops.Clear();
    Activate();
 }
 void StopAudio(){if(mixer!=null)mixer.StopMix();}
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
 internal static string Playlist(string s){
 var m=Regex.Match(s.Trim(),@"^(?:https://open\.spotify\.com/(?:intl-[a-z]{2}/)?playlist/|spotify:playlist:)([a-zA-Z0-9]{22})(?:\?[^\s]*)?$");
 return m.Success?m.Groups[1].Value:null;}
 static void ExtraTest(){
 MixDesk.Test();
 var a=Data();Assert(a.Length==45&&a.All(x=>x.Length==6&&Regex.IsMatch(x[5],x[0]=="CS2"?@"^CS\w{44}$":@"^0;[\w;.]+$")&&Num(Sens(x,800))>0));
 Assert(a.Select(x=>x[0]+x[1]).Distinct().Count()==45);
 Assert(Sens(new[]{"","", "400","2"},800)=="1");Assert(Playlist("https://open.spotify.com/playlist/1234567890123456789012?si=abc")!=null&&Playlist("https://example.org/playlist/1234567890123456789012")==null);
 Assert(Audio.Factor(true,false)==.75f&&Audio.Factor(true,true)==.32f&&Audio.Factor(false,false)==1);
 }
}
}
