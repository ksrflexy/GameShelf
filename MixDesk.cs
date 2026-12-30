using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using static GameShelf.MixArt;

namespace GameShelf
{
    internal sealed partial class MixDesk : Panel
    {
        internal const int W=1032,H=696;
        const int PageSize=4;
        readonly Func<string,string> read, parse;
        readonly Action<string,string> keep;
        readonly Func<string,bool> confirm;
        readonly Action back;
        readonly List<string[]> lists=new List<string[]>();
        readonly ToolTip tips=new ToolTip{InitialDelay=430,ReshowDelay=120};
        readonly Timer monitor=new Timer{Interval=80};
        readonly Timer animator=new Timer{Interval=16};
        readonly Dictionary<string,int> artworks=new Dictionary<string,int>();
        readonly Bitmap[] covers=new Bitmap[6];
        readonly Dictionary<string,Key> keys=new Dictionary<string,Key>();
        readonly TextBox nameBox=new TextBox(), linkBox=new TextBox(), numberBox=new TextBox();
        bool enteringNumber;
        readonly bool[] rules={true,true,true};
        readonly string[] descriptions={"Shift ile yürürken","Sol tıka basınca","Oyun sesi yükselince"};
        readonly string[] colors={"Lavanta","Okyanus","Orkide","Gün batımı"};
        readonly string[] symbols={"walk","fire","wave"};
        int theme,cap=40,selected,first;
        string info="",error="";
        bool adding;
        Bitmap backdrop;
        Audio audio;
        Color Primary {get{return Colors[theme];}}
        Color Secondary {get{return Partners[theme];}}
        float Ratio {get{return Math.Min(ClientSize.Width/(float)W,ClientSize.Height/(float)H);}}
        bool HasList {get{return selected>=0&&selected<lists.Count;}}
        static string Percent(double value){return "%"+value.ToString("0.#",CultureInfo.GetCultureInfo("tr-TR"));}
        static string Options(int cap,bool[] flags){return cap+","+string.Join(",",flags.Select(x=>x?"1":"0"));}
        static int LoadOptions(string data,bool[] flags){
            var v=data.Trim().Split(',');int n;
            if(v.Length!=4||!int.TryParse(v[0],out n)||n<1||n>100||v.Skip(1).Any(a=>a!="1"&&a!="0"))return 40;
            for(int i=0;i<3;i++)flags[i]=v[i+1]=="1";
            return n;
        }
        internal static void Test(){
            var check=new bool[3];
            if(LoadOptions("40,1,0,1",check)!=40||!check[0]||check[1]||!check[2]||
               Options(73,check)!="73,1,0,1"||LoadOptions("150,1,0,1",check)!=40||
               Percent(40*Audio.Factor(false,true))!="%12,8")throw new Exception("Mix settings test failed");
        }
        internal MixDesk(Action exit,Func<string,string> get,Action<string,string> set,Func<string,string> link,Func<string,bool> ask){
            back=exit; read=get; keep=set; parse=link; confirm=ask;
            Visible=false;Dock=DockStyle.Fill;BackColor=MixArt.Base;
            DoubleBuffered=true;SetStyle(ControlStyles.ResizeRedraw,true);
            cap=LoadOptions(read("mix-options"),rules);
            if(!int.TryParse(read("mix-hue"),out theme)||theme<0||theme>=Colors.Length)theme=0;
            foreach(string row in read("playlist-links").Split('\n')){
                var x=row.Trim().Split('|');
                if(x.Length==2&&!string.IsNullOrWhiteSpace(x[0])&&parse("spotify:playlist:"+x[1])!=null)lists.Add(x);
            }
            for(int i=lists.Count-1;i>=0;i--)ArtIndex(i);
            string last=read("mix-last");
            selected=Math.Max(0,lists.FindIndex(x=>x[1]==last));first=selected/PageSize*PageSize;
            adding=!HasList;
            BuildKeys();
            monitor.Tick+=(s,e)=>Sample();
            animator.Tick+=(s,e)=>{
                bool pending=false;
                foreach(var k in keys.Values)if(k.Advance())pending=true;
                if(!pending||!Visible)animator.Stop();
            };
        }
        internal void OnEnterPage(){
            Arrange();RefreshView();
            if(adding)nameBox.Focus();else keys["item"+(selected-first)].Focus();
        }
        void LeaveDesk(){FinishNumber(true);if(HasList)adding=false;first=selected/PageSize*PageSize;back();}
        protected override void Dispose(bool disposing){
            if(disposing){
                StopMix();monitor.Dispose();animator.Dispose();tips.Dispose();
                if(backdrop!=null)backdrop.Dispose();
                foreach(var b in covers)if(b!=null)b.Dispose();
            }
            base.Dispose(disposing);
        }
        void Try(Action action){
            try{action();}catch(Exception e){MessageBox.Show(FindForm(),e.Message,"Smart Mix",MessageBoxButtons.OK,MessageBoxIcon.Information);}
        }
        void Persist(){Try(()=>keep("mix-options",Options(cap,rules)));}
        void Sample(){
            if(audio==null)return;
            try{
                var s=audio.Step(cap/100f,rules[0],rules[1],rules[2]);
                if(s!=info){info=s;if(Visible)Invalidate();}
            }catch(Exception ex){
                StopMix();info="Ses aygıtını kontrol et ve tekrar dene.";
                if(Visible)MessageBox.Show(FindForm(),ex.Message,"Smart Mix");
            }
        }
        internal void StopMix(){
            monitor.Stop();
            if(audio==null)return;
            bool restored=audio.Stop();audio=null;
            info=restored?"Durduruldu. Spotify sesi geri yüklendi.":"Ses düzeyini Windows ses karıştırıcısından kontrol et.";
            if(Visible)RefreshView();
        }
        void Power(){
            if(audio!=null){StopMix();return;}
            audio=new Audio();info="Spotify aranıyor…";monitor.Start();RefreshView();
        }
        void Open(){
            
            try{Process.Start(new ProcessStartInfo(HasList?"spotify:playlist:"+lists[selected][1]:"spotify:"){UseShellExecute=true});}
            catch{throw new InvalidOperationException("Spotify masaüstü uygulaması açılamadı. Kurulumu kontrol et.");}
        }
        void Add(){
            string id=parse(linkBox.Text),name=nameBox.Text.Trim();
            if(name.Length==0||name.Contains("|")||id==null){
                error=id==null?"Geçerli bir Spotify liste bağlantısı gir.":"Geçerli bir liste adı gir.";
                if(id==null)linkBox.Focus();else nameBox.Focus();
                Invalidate();return;
            }
            var next=lists.Where(x=>x[1]!=id).ToList();
            next.Insert(0,new[]{name,id});
            Store(next,0);
            nameBox.Clear();linkBox.Clear();error="";
        }
        void Store(List<string[]> next,int index){
            keep("playlist-links",string.Join("\n",next.Select(x=>string.Join("|",x))));
            lists.Clear();lists.AddRange(next);
            foreach(string id in artworks.Keys.Where(x=>!next.Any(row=>row[1]==x)).ToArray())artworks.Remove(id);
            selected=Math.Max(0,Math.Min(index,lists.Count-1));
            first=selected/PageSize*PageSize;adding=!HasList;
            RefreshView();if(HasList)keys["open"].Focus();else nameBox.Focus();
            keep("mix-last",HasList?lists[selected][1]:"");
        }
        void Remove(){
            if(!HasList||!confirm("“"+lists[selected][0]+"” kısayolu GameShelf’ten kaldırılsın mı? Spotify listen korunur."))return;
            var next=lists.ToList();next.RemoveAt(selected);Store(next,selected);
        }
        void SelectRow(int i){
            if(i<0||i>=lists.Count)return;
            selected=i;first=i/PageSize*PageSize;RefreshView();
            keys["item"+(i-first)].Focus();
            keep("mix-last",lists[i][1]);
        }
        void Edit(bool show){
            adding=show||!HasList;error="";RefreshView();if(adding)nameBox.Focus();
        }
        void SetColor(int n){
            theme=n;DiscardBackdrop();RefreshView();keep("mix-hue",n.ToString());
        }
        Bitmap Artwork(int k){
            k=k%covers.Length;
            if(covers[k]==null)covers[k]=Cover(k);
            return covers[k];
        }
        int ArtIndex(int i){
            // Assign a cover once per shortcut, keeping the first six distinct.
            if(i>=lists.Count)return 0;
            string id=lists[i][1];int chosen;
            if(artworks.TryGetValue(id,out chosen))return chosen;
            int hash=0;foreach(char c in id)hash=(hash*31+c)%65521;
            chosen=hash%6;
            for(int j=0;j<6&&artworks.ContainsValue(chosen);j++)chosen=(chosen+1)%6;
            artworks[id]=chosen;return chosen;
        }
        internal void SetCap(int n){
            cap=Math.Max(1,Math.Min(100,n));keys["limit"].AccessibleName="Müzik tavanı "+Percent(cap);
            keys["limit"].Invalidate();
            for(int i=0;i<3;i++)keys["rule"+i].Invalidate();
        }
        void Toggle(int index){rules[index]=!rules[index];RefreshView();Persist();}
        protected override bool ProcessCmdKey(ref Message m,Keys key){
            if(enteringNumber&&key==Keys.Escape){
                FinishNumber(false);keys["limit"].Focus();return true;
            }
            if(key==Keys.Escape){
                if(adding&&HasList)Edit(false);else LeaveDesk();return true;
            }
            if(keys["limit"].Focused&&key==Keys.Enter){EditNumber(null);return true;}
            if(!adding&&key==Keys.Delete&&keys.Values.Any(x=>x.Focused&&x.Name.StartsWith("item"))){Try(Remove);return true;}
            if(!adding&&keys.Values.Any(x=>x.Focused&&x.Name.StartsWith("item"))){
                if(key==Keys.Up||key==Keys.Down){
                    Try(()=>SelectRow(selected+(key==Keys.Down?1:-1)));return true;
                }
            }
            return base.ProcessCmdKey(ref m,key);
        }
        void RefreshView(){
            foreach(var k in keys.Values){
                bool show=true;
                if(k.Name.StartsWith("item")){
                    int i=first+k.Name[4]-'0';
                    show=!adding&&i<lists.Count;
                    if(show)k.AccessibleName=lists[i][0]+(i==selected?", seçili":"");
                }
                if(k.Name=="add")show=HasList;
                if(k.Name=="trash")show=HasList&&!adding;
                if(k.Name=="save"||k.Name=="paste")show=adding;
                if(k.Name=="up"||k.Name=="down")show=!adding&&lists.Count>PageSize;
                k.Visible=show;
            }
            nameBox.Visible=linkBox.Visible=adding;
            keys["up"].Enabled=first>0;
            keys["down"].Enabled=first+PageSize<lists.Count;
            keys["add"].AccessibleName=adding?"İptal":"Liste ekle";
            keys["open"].AccessibleName=HasList?"Spotify’da aç":"Spotify’ı aç";
            if(Visible)animator.Start();
            keys["switch"].AccessibleName=audio==null?"Otomatik sesi etkinleştir":"Otomatik sesi durdur";
            for(int i=0;i<3;i++)keys["rule"+i].AccessibleName=descriptions[i]+(rules[i]?", açık":", kapalı");
            SetCap(cap);Invalidate(true);
        }
        void MovePage(int direction){
            int dest=first+direction*PageSize;
            if(dest>=0&&dest<lists.Count){first=dest;RefreshView();}
        }
        void AddKey(string id,string title,int x,int y,int w,int h,Action click){
            var key=new Key(this,id,new Rectangle(x,y,w,h)){AccessibleName=title,TabIndex=Controls.Count};
            keys.Add(id,key);Controls.Add(key);
            if(click!=null)key.Click+=(s,e)=>Try(click);
            if(id=="limit")tips.SetToolTip(key,"Yüzdeyi yazmak için sayıya tıkla");
            if(id!="limit"&&!id.StartsWith("item")&&!id.StartsWith("rule")&&id!="switch"&&id!="open"&&id!="add")
                tips.SetToolTip(key,title);
        }
        void EditNumber(string start){
            if(enteringNumber)return;
            enteringNumber=true;
            numberBox.Text=start??cap.ToString();
            numberBox.Visible=true;numberBox.BringToFront();numberBox.Focus();
            if(start==null)numberBox.SelectAll();else numberBox.SelectionStart=start.Length;
        }
        void FinishNumber(bool commit){
            if(!enteringNumber)return;
            enteringNumber=false;
            numberBox.Hide();
            int n;
            if(commit&&int.TryParse(numberBox.Text,out n)){
                SetCap(n);Persist();
            }
        }
        void BuildKeys(){
            AddKey("back","Kütüphane",26,19,42,42,LeaveDesk);
            for(int i=0;i<4;i++){int n=i;AddKey("hue"+n,colors[n],790+36*n,22,35,35,()=>SetColor(n));}
            AddKey("help","Smart Mix nasıl çalışır?",966,19,40,40,()=>MessageBox.Show(FindForm(),
                "Spotify masaüstünde bir parça başlat. Kısayol eklemek için Spotify’da Paylaş → Bağlantıyı kopyala seçeneğini kullan.\n\nÖnceki, oynat/duraklat ve sonraki düğmeleri Spotify’daki mevcut sırayı kontrol eder. Buradaki kapaklar temsili.\n\nOtomatik sesi aç. CS2 veya VALORANT ön plandayken müzik tavanı uygulanır. Birden fazla kural tetiklenirse en düşük seviye kullanılır. Gösterilen yüzdeler üst sınırdır. Çıkışta ses geri yüklenir.\n\nİpucu: Yüzdeye tıklayıp doğrudan bir sayı girebilirsin. Kaydırıcıdayken ok tuşlarıyla ince ayar yapabilirsin.","Smart Mix"));
            AddKey("open","Spotify’da aç",274,206,172,46,()=>{Open();});
            AddKey("prev","Önceki parça",464,206,39,46,()=>Audio.Media(12));
            AddKey("toggle","Spotify oynat / duraklat",507,205,48,48,()=>Audio.Media(14));
            AddKey("next","Sonraki parça",559,206,39,46,()=>Audio.Media(11));
            AddKey("add","Liste ekle",325,314,119,39,()=>Edit(!adding));
            for(int i=0;i<PageSize;i++){
                int row=i;AddKey("item"+i,"Liste",44,369+64*i,403,62,()=>SelectRow(first+row));
            }
            AddKey("trash","Seçili kısayolu kaldır",399,626,42,36,Remove);
            AddKey("up","Önceki listeler",268,626,36,36,()=>MovePage(-1));
            AddKey("down","Sonraki listeler",305,626,36,36,()=>MovePage(1));
            foreach(var box in new[]{nameBox,linkBox}){
                box.BorderStyle=BorderStyle.None;box.ForeColor=Ink;box.BackColor=Field;
                box.MaxLength=box==nameBox?70:1024;box.AccessibleName=box==nameBox?"Liste adı":"Spotify bağlantısı";
                box.TabIndex=Controls.Count;box.Enter+=(s,e)=>Invalidate();box.Leave+=(s,e)=>Invalidate();
                box.KeyDown+=(s,e)=>{if(e.KeyCode==Keys.Enter){e.SuppressKeyPress=true;if(box==nameBox)linkBox.Focus();else Try(Add);}};
                Controls.Add(box);
            }
            AddKey("paste","Panodan yapıştır",392,490,39,37,()=>{linkBox.Text=Clipboard.GetText().Trim();linkBox.Focus();});
            AddKey("save","Listeyi kaydet",51,587,388,48,Add);
            numberBox.TextAlign=HorizontalAlignment.Center;
            numberBox.AccessibleName="Müzik tavanı, 1 ile 100 arasında";
            numberBox.BackColor=Field;numberBox.ForeColor=Ink;numberBox.MaxLength=3;
            numberBox.BorderStyle=BorderStyle.FixedSingle;numberBox.Visible=false;
            numberBox.Leave+=(s,e)=>FinishNumber(true);
            numberBox.KeyDown+=(s,e)=>{
                if(e.KeyCode==Keys.Enter){
                    e.SuppressKeyPress=true;FinishNumber(true);keys["limit"].Focus();
                }
            };
            Controls.Add(numberBox);
            AddKey("switch","Otomatik ses",831,310,149,47,Power);
            AddKey("limit","Müzik tavanı",512,393,467,85,null);
            for(int i=0;i<3;i++){
                int rule=i;AddKey("rule"+i,descriptions[i],510,489+56*i,473,53,()=>Toggle(rule));
            }
        }
        void Arrange(){
            float r=Ratio;if(r<=0)return;
            foreach(var k in keys.Values)k.Bounds=ScaleBox(k.Area,r);
            float points=Math.Max(13,20*r);
            if(Math.Abs(numberBox.Font.Size-points)>.1f)numberBox.Font=new Font(Family,points,FontStyle.Bold,GraphicsUnit.Pixel);
            numberBox.Bounds=ScaleBox(new Rectangle(895,397,81,32),r);
            foreach(var b in new[]{nameBox,linkBox}){
                float px=Math.Max(11f,15.5f*r);
                if(Math.Abs(b.Font.SizeInPoints-px*72/96)>.1)b.Font=new Font(Family,px,FontStyle.Regular,GraphicsUnit.Pixel);
                var bounds=ScaleBox(new Rectangle(65,b==nameBox?400:485,b==nameBox?353:322,47),r);
                b.SetBounds(bounds.Left,bounds.Top+(bounds.Height-b.PreferredHeight)/2,bounds.Width,b.PreferredHeight);
            }
        }
        static Rectangle ScaleBox(Rectangle a,float r){
            return Rectangle.Round(new RectangleF(r*a.Left,r*a.Top,r*a.Width,r*a.Height));
        }
        protected override void OnResize(EventArgs e){
            base.OnResize(e);if(keys!=null&&keys.Count>0)Arrange();
        }
        void DiscardBackdrop(){if(backdrop!=null)backdrop.Dispose();backdrop=null;}
        Bitmap Plate(){
            if(backdrop!=null)return backdrop;
            backdrop=new Bitmap(W,H);
            using(var g=Graphics.FromImage(backdrop)){
                Setup(g);g.Clear(MixArt.Base);
                Glow(g,230,0,550,375,A(Primary,34));
                Glow(g,940,350,405,520,A(Secondary,24));
                var hero=new Rectangle(26,80,980,198);
                Fade(g,hero,26,Blend(Hex(0x141422),Primary,.2),Hex(0x151628),24);
                var s=g.Save();
                using(var path=Box(hero,26))g.SetClip(path);
                Glow(g,92,126,311,253,A(Secondary,145));
                Glow(g,235,261,268,250,A(Primary,66));
                Ribbons(g,Primary,Secondary);
                Glow(g,151,194,160,135,A(Hex(0x040512),245));
                Disc(g,164,179,Primary);
                g.Restore(s);
                Fill(g,hero,26,Color.Transparent,A(Primary,82));
                foreach(var rect in new[]{new Rectangle(26,298,439,372),new Rectangle(485,298,521,372)}){
                    Fade(g,rect,24,Hex(0x1b1d2d),Hex(0x151622),72,Edge);
                }
                Line(g,Edge,1,511,480,980,480);
            }
            return backdrop;
        }
        protected override void OnPaintBackground(PaintEventArgs e){}
        protected override void OnPaint(PaintEventArgs e){
            var g=e.Graphics;Setup(g);
            g.Clear(MixArt.Base);float scale=Ratio;if(scale<=0)return;
            g.ScaleTransform(scale,scale);g.DrawImageUnscaled(Plate(),0,0);
            Write(g,"Smart Mix",83,16,220,46,29,Ink,true);
            Line(g,Edge,1,947,28,947,51);
            Album(g,Artwork(ArtIndex(selected)),52,101,156,17);
            Icon(g,"spotify",286,123,Hex(0x56e5a0),.9f);
            Write(g,"Spotify",304,109,70,27,15,Ink,true);
            Dot(g,375,123,2,A(Ink,120));
            Write(g,HasList?"Seçili liste":"Masaüstü",386,109,235,27,14,Sub);
            string title=HasList?lists[selected][0]:"Müzik sende";
            Write(g,title,274,141,373,52,title.Length>18?24:34,Ink,true);
            Icon(g,"library",61,334,Primary);
            Write(g,adding?"Yeni liste":"Listelerim",83,311,216,44,21,Ink,true);
            if(adding)DrawEditor(g);
            else{
                Write(g,lists.Count+" liste",50,625,110,37,14,Dim);
                if(lists.Count>PageSize)Write(g,(first/4+1)+" / "+((lists.Count+3)/4),164,625,90,37,14,Sub,false,StringAlignment.Far);
            }
            Icon(g,"wave",523,334,Primary);
            Write(g,"Otomatik ses",545,311,270,44,21,Ink,true);
            string current=info!=""?info:"CS2 veya VALORANT öndeyken müziği otomatik kıs.";
            Write(g,current,513,354,467,32,14,audio!=null?Primary:Sub);
        }
        void DrawEditor(Graphics g){
            Write(g,"Liste adı",52,367,379,25,14,Sub,true);
            Write(g,"Spotify bağlantısı",52,453,379,25,14,Sub,true);
            Fill(g,new Rectangle(51,400,388,47),14,Field,nameBox.Focused?Primary:Edge);
            Fill(g,new Rectangle(51,485,388,47),14,Field,linkBox.Focused?Primary:Edge);
            Write(g,error==""?"Spotify’da Paylaş → Bağlantıyı kopyala":error,52,538,385,32,14,error==""?Sub:Hex(0xff9d98));
        }
        void PaintKey(Graphics g,Key k){
            var area=k.Area;
            var id=k.Name;
            int w=area.Width,h=area.Height;
            var rect=new Rectangle(1,1,w-3,h-3);
            Color text=Ink, ghost=A(Ink,15),off=Hex(0x36384c);
            bool hot=k.Hover&&k.Enabled;
            var solid=Blend(Primary,Ink,k.Lit*.25);
            if(k.Down)solid=Blend(Primary,Secondary,.35);
            if(id.StartsWith("hue")){
                int n=id[3]-'0';
                Dot(g,17,17,10,Colors[n]);
                if(theme==n){Ring(g,17,17,13.5f,Colors[n]);Icon(g,"tick",17,17,Field,.88f);}
                else if(hot)Ring(g,17,17,14,Dim);
            }
            else if(id=="back"||id=="help"){
                Dot(g,w/2,h/2,w/2-1,hot?off:Sheet);
                Ring(g,w/2,h/2,w/2-1,Edge,1);
                Icon(g,id,w/2,h/2,hot?Ink:Sub,1.08f);
            }
            else if(id=="open"||id=="save"){
                Fade(g,rect,24,Blend(solid,Ink,.17),solid,24,A(Ink,75));
                if(id=="open"){
                    string caption=HasList?"Spotify’da aç":"Spotify’ı aç";
                    Ctr(g,caption,3,0,w-26,h,15,Base,true);
                    Icon(g,"arrow",w-27,h/2,Base);
                }else{
                    Icon(g,"plus",w/2-78,h/2,Base);
                    Ctr(g,"Listeyi kaydet",12,0,w-12,h,16,Base,true);
                }
            }
            else if(id=="add"){
                Fill(g,rect,20,hot?A(Primary,54):A(Primary,27),A(Primary,50));
                Icon(g,adding?"close":"plus",22,19,Primary,.91f);
                Ctr(g,adding?"İptal":"Liste ekle",22,0,w-27,h,14,Primary,true);
            }
            else if(id=="switch"){
                bool on=audio!=null;
                Write(g,on?"Açık":"Kapalı",2,0,78,h,14,on?Primary:Sub,true,StringAlignment.Far);
                Fill(g,new Rectangle(91,9,55,29),15,on?solid:hot?Hex(0x555973):off,A(Ink,30));
                Dot(g,106+25*k.SwitchPosition,23.5f,10.5f,on?Base:Ink);
            }
            else if(id=="limit"){
                Icon(g,"volume",12,20,Sub);
                Write(g,"Müzik tavanı",34,0,270,40,16,Ink,true);
                Write(g,Percent(cap),w-126,0,122,40,23,Primary,true,StringAlignment.Far);
                int x=12+(w-24)*cap/100;
                Fill(g,new Rectangle(10,56,w-20,8),4,off);
                Fade(g,new Rectangle(10,56,x-9,8),4,Secondary,Primary);
                Dot(g,x,60,hot||k.Down?17:15,A(Primary,39));
                Dot(g,x,60,10,Primary);Dot(g,x,60,5.3f,Ink);
            }
            else if(id.StartsWith("rule")){
                int i=id[4]-'0';bool on=rules[i];
                Color tint=on?Primary:Dim;
                if(k.Lit>0)Fill(g,rect,15,A(Ink,(int)(15*k.Lit)));
                Fill(g,new Rectangle(3,8,37,37),12,on?A(Primary,26):ghost);
                Icon(g,symbols[i],21,26,tint,.95f);
                Write(g,descriptions[i],55,0,208,h,15,on?Ink:Dim);
                float limit=cap*Audio.Factor(i==0,i>0);
                Fill(g,new Rectangle(267,24,74,5),3,off);
                if(on)Fill(g,new Rectangle(267,24,Math.Max(3,(int)(74*limit/100)),5),3,Primary);
                Write(g,on?Percent(limit):"Kapalı",345,0,74,h,15,tint,true,StringAlignment.Far);
                if(on){Dot(g,454,26,11,solid);Icon(g,"tick",454,26,Base,.96f);}
                else Ring(g,454,26,10,hot?Primary:Dim);
            }
            else if(id.StartsWith("item")){
                int i=first+id[4]-'0';if(i>=lists.Count)return;
                bool on=i==selected;
                if(on)Fade(g,rect,14,A(Primary,53),A(Secondary,28),8,A(Primary,92));
                else if(k.Lit>0)Fill(g,rect,14,A(Ink,(int)(16*k.Lit)));
                Album(g,Artwork(ArtIndex(i)),12,10,42,9);
                Write(g,lists[i][0],69,0,w-126,h,16,on?Ink:Sub,on);
                if(on){Dot(g,w-26,31,10,Primary);Icon(g,"tick",w-26,31,Base,.82f);}
                else if(hot)Ring(g,w-26,31,9,Dim);
            }
            else{
                if(id=="paste")Fill(g,new Rectangle(0,0,w,h),2,Field);
                if(id=="toggle")Dot(g,24,24,22,hot?Primary:Ink);
                else if(k.Lit>0)Dot(g,w/2,h/2,Math.Min(w,h)/2-1,A(Ink,(int)(24*k.Lit)));
                Icon(g,id,w/2,h/2,!k.Enabled?off:id=="toggle"?Base:hot?Primary:
                     (id=="trash"||id=="paste")?Sub:text,id=="toggle"?1.13f:1f);
            }
        }
        sealed class Key:Button
        {
            readonly MixDesk owner;
            internal readonly Rectangle Area;
            internal bool Hover,Down;
            internal float Lit,SwitchPosition;
            internal bool Advance(){
                float goal=Hover&&Enabled?1:0;
                float thumb=Name=="switch"&&owner.audio!=null?1:0;
                if(goal==Lit&&thumb==SwitchPosition)return false;
                Lit+=Math.Sign(goal-Lit)*Math.Min(.19f,Math.Abs(goal-Lit));
                SwitchPosition+=Math.Sign(thumb-SwitchPosition)*Math.Min(.155f,Math.Abs(thumb-SwitchPosition));
                Invalidate();return true;
            }
            bool slider {get{return Name=="limit";}}
            internal Key(MixDesk parent,string key,Rectangle box){
                owner=parent;Name=key;Area=box;
                TabStop=true;FlatStyle=FlatStyle.Flat;FlatAppearance.BorderSize=0;
                Cursor=Cursors.Hand;DoubleBuffered=true;
                if(slider)AccessibleRole=AccessibleRole.Slider;
                if(key=="switch"||key.StartsWith("rule"))AccessibleRole=AccessibleRole.CheckButton;
            }
            protected override void OnPaintBackground(PaintEventArgs e){}
            protected override void OnPaint(PaintEventArgs e){
                var g=e.Graphics;Setup(g);
                float scale=owner.Ratio;
                if(scale<=0)return;
                g.TranslateTransform(-Left,-Top);g.ScaleTransform(scale,scale);
                g.DrawImageUnscaled(owner.Plate(),0,0);
                g.TranslateTransform(Area.X,Area.Y);
                owner.PaintKey(g,this);
                if(Focused&&ShowFocusCues){
                    using(var path=Box(new Rectangle(2,2,Area.Width-5,Area.Height-5),15))
                    using(var p=new Pen(Ink,1.3f){DashStyle=DashStyle.Dot})g.DrawPath(p,path);
                }
            }
            protected override void OnMouseEnter(EventArgs e){base.OnMouseEnter(e);Hover=true;owner.animator.Start();Invalidate();}
            protected override void OnMouseLeave(EventArgs e){base.OnMouseLeave(e);Hover=false;owner.animator.Start();Invalidate();}
            protected override void OnMouseDown(MouseEventArgs e){
                base.OnMouseDown(e);if(e.Button!=MouseButtons.Left)return;
                if(slider&&e.Y/owner.Ratio<38){
                    Capture=false;
                    if(e.X/owner.Ratio>345)owner.EditNumber(null);
                    return;
                }
                Down=true;if(slider)DragTo(e.X);Invalidate();
            }
            void DragTo(int x){
                owner.SetCap((int)Math.Round((x/owner.Ratio-12)*100f/(Area.Width-24)));
            }
            protected override void OnMouseMove(MouseEventArgs e){
                base.OnMouseMove(e);if(slider&&Down&&e.Button==MouseButtons.Left)DragTo(e.X);
            }
            protected override void OnMouseCaptureChanged(EventArgs e){
                base.OnMouseCaptureChanged(e);if(Down){Down=false;if(slider)owner.Persist();Invalidate();}
            }
            protected override void OnMouseUp(MouseEventArgs e){
                if(Down&&slider)owner.Persist();Down=false;base.OnMouseUp(e);Invalidate();
            }
            protected override void OnMouseWheel(MouseEventArgs e){
                if(slider){owner.SetCap(owner.cap+Math.Sign(e.Delta));owner.Persist();}
                else if(Name.StartsWith("item"))owner.MovePage(-Math.Sign(e.Delta));
                else base.OnMouseWheel(e);
            }
            protected override bool IsInputKey(Keys k){
                if(slider&&(k==Keys.Left||k==Keys.Right||k==Keys.Home||k==Keys.End))return true;
                return base.IsInputKey(k);
            }
            protected override void OnKeyDown(KeyEventArgs e){
                if(slider){
                    if(e.KeyCode>=Keys.D0&&e.KeyCode<=Keys.D9){
                        owner.EditNumber((e.KeyCode-Keys.D0).ToString());e.SuppressKeyPress=true;return;
                    }
                    int v=owner.cap;
                    if(e.KeyCode==Keys.Left)v--;else if(e.KeyCode==Keys.Right)v++;
                    else if(e.KeyCode==Keys.Home)v=1;else if(e.KeyCode==Keys.End)v=100;
                    if(v!=owner.cap){owner.SetCap(v);owner.Persist();e.Handled=true;return;}
                }
                base.OnKeyDown(e);
            }
        }
    }
}
