using GameShelf;
using System;
using System.Drawing;
using System.Diagnostics;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Net;
using System.Net.NetworkInformation;
using System.Threading.Tasks;
using System.Runtime.InteropServices;
using System.Globalization;
using System.Windows.Forms;

class Metrics {
 public static string Net(List<long> s){
 var a=s.Where(x=>x>=0).ToArray();
 if(a.Length==0)return "Yanıt yok";
 var j=s.Zip(s.Skip(1),(x,y)=>x<0||y<0?-1:Math.Abs(x-y)).Where(x=>x>=0).ToArray();
 return a.Average().ToString("0.0")+" ms   •   Jitter "+(j.Length==0?"—":j.Average().ToString("0.0"))+" ms   •   Yanıtsız "+(s.Count-a.Length)+"/"+s.Count;
 }
 public static string Frames(IEnumerable<string> lines){
 var groups=new Dictionary<string,List<double>>();
 int t=-1,p=-1,w=-1,count=0;
 foreach(var line in lines){
 var cells=line.Replace("\"","").Split(',');
 if(t<0){t=Array.IndexOf(cells,"MsBetweenPresents");p=Array.IndexOf(cells,"ProcessID");w=Array.IndexOf(cells,"SwapChainAddress");continue;}
 double n;
 if(cells.Length<=Math.Max(t,Math.Max(w,p))||!double.TryParse(cells[t],NumberStyles.Float,CultureInfo.InvariantCulture,out n)||!(n>0&&n<60000))continue;
 string key=(p<0?"?":cells[p])+" / "+(w<0?"?":cells[w]);
 if(!groups.ContainsKey(key))groups[key]=new List<double>();
 groups[key].Add(n);if(++count>=500000)break;
 }
 if(count==0)throw new Exception("MsBetweenPresents sütunu olan PresentMon CSV gerekli.");
 var best=groups.OrderByDescending(x=>x.Value.Count).First();
 var a=best.Value;a.Sort();
 return string.Format("PID / zincir   {0}    •    {1} kare\nOrtalama {2:F1} FPS    •    P99 {3:F1} ms    •    50 ms üstü {4}",best.Key,a.Count,1000/a.Average(),a[(int)Math.Ceiling(a.Count*.99)-1],a.Count(x=>x>50));
 }
 public static void Check(){
 CultureInfo.CurrentCulture=CultureInfo.InvariantCulture;
 if(!Frames(new[]{"ProcessID,MsBetweenPresents","1,10","1,30","2,60"}).Contains("50.0 FPS")||!Net(new List<long>{10,12,-1}).Contains("2.0 ms")||Net(new List<long>{-1})!="Yanıt yok")throw new Exception();
 Console.WriteLine("PASS");return;}
}
class Pulse:Form {
 [StructLayout(LayoutKind.Sequential)]struct Mem{public uint length,load;public ulong total,free,page,avail,virt,vfree,ext;}
 [DllImport("kernel32")]static extern bool GlobalMemoryStatusEx(ref Mem m);
 [DllImport("kernel32")]static extern bool GetSystemTimes(out ulong idle,out ulong kernel,out ulong user);
 [DllImport("powrprof.dll")]static extern uint PowerGetActiveScheme(IntPtr h,out IntPtr ptr);
 [DllImport("kernel32")]static extern IntPtr LocalFree(IntPtr ptr);
 [DllImport("powrprof.dll")]static extern uint PowerSetActiveScheme(IntPtr h,ref Guid id);
 bool changed; Guid high=new Guid("8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c");
 string backup=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"GameShelf.previous");
 Guid Active(){IntPtr ptr;if(PowerGetActiveScheme(IntPtr.Zero,out ptr)!=0)throw new Exception("Güç planı okunamadı.");
 try{return (Guid)Marshal.PtrToStructure(ptr,typeof(Guid));}finally{LocalFree(ptr);}}
 void Power(bool restore){
 if(restore){
 if(!File.Exists(backup))return;
 var old=Guid.Parse(File.ReadAllText(backup));
 if(Active()==high&&PowerSetActiveScheme(IntPtr.Zero,ref old)!=0)throw new Exception("Eski plana dönülemedi. Güç Seçenekleri'ni kontrol et.");
 File.Delete(backup);changed=false;status.Text="Geçici mod sona erdi.";return;}
 if(File.Exists(backup))throw new Exception("Önce eski plana dön.");
 var current=Active();if(current==high)throw new Exception("Yüksek performans zaten etkin.");
 if(!Ask("Çıkana kadar yüksek performans planı açılsın mı? Isı ve pil tüketimi artabilir."))return;
 File.WriteAllText(backup,current.ToString());
 if(PowerSetActiveScheme(IntPtr.Zero,ref high)!=0){File.Delete(backup);throw new Exception("Plan mevcut değil veya erişim yok.");}
 changed=true;status.Text="Yüksek performans açık. Normal çıkışta önceki plana dönülecek.";
 }
 Color card {get{return App.Card;}} Color light {get{return App.Ink;}}
 Label live,status,net,result;
 ListView list=new ListView();
 TextBox target=new TextBox();
 Timer clock=new Timer();
 ulong last,idleLast;long free,baseline;
 bool Ask(string s){return MessageBox.Show(this,s,"GameShelf",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)==DialogResult.Yes;}
 void Safe(Action a){try{a();}catch(Exception ex){MessageBox.Show(this,ex.Message,"GameShelf");}}
 Label L(string s,int x,int y,int width,int height,int size=10){
 var l=new Label{Text=s,Bounds=new Rectangle(x,y,width,height),Font=new Font("Segoe UI",size),BackColor=Color.Transparent,ForeColor=light,TextAlign=ContentAlignment.MiddleLeft};Controls.Add(l);return l;}
 Button B(string s,int x,int y,int width,Action a,bool purple=false){
 var b=new Pill{Text=s,Bounds=new Rectangle(x,y,width,37),FlatStyle=FlatStyle.Flat,BackColor=purple?App.Accent:card,ForeColor=purple?App.Navy:App.Ink,Cursor=Cursors.Hand};
 b.FlatAppearance.BorderSize=0;b.Click+=(o,e)=>Safe(a);Controls.Add(b);return b;}
 void Open(string uri){Process.Start(new ProcessStartInfo(uri){UseShellExecute=true});}
 void Tick(){
 Mem m=new Mem{length=(uint)Marshal.SizeOf(typeof(Mem))};ulong i,k,u;
 if(!GlobalMemoryStatusEx(ref m)||!GetSystemTimes(out i,out k,out u))return;
 free=(long)(m.free>>20);var total=k+u;
 string cpu=last==0||total<=last?"—":Math.Max(0,100-100.0*(i-idleLast)/(total-last)).ToString("0")+"%";
 last=total;idleLast=i;
 live.Text="  CPU  "+cpu+"      RAM  %"+m.load+"      Kullanılabilir  "+free+" MB"+(baseline==0?"":"      Fark  "+(free-baseline).ToString("+#;-#;0")+" MB");
 }
 class Row{public int id;public long stamp,mb;public string name;public bool can;}
 Row Inspect(Process p){
 if(p.SessionId!=session||p.Id==own)return null;
 var name=p.ProcessName;
 return new Row{id=p.Id,name=name,stamp=p.StartTime.Ticks,mb=p.WorkingSet64>>20,can=p.MainWindowHandle!=IntPtr.Zero&&!new[]{"explorer","dwm","winlogon","taskmgr","securityhealthsystray","shellexperiencehost","startmenuexperiencehost","applicationframehost","sihost","ctfmon","csrss","windowssecurity","smartscreen"}.Contains(name,StringComparer.OrdinalIgnoreCase)};
 }
 int session=Process.GetCurrentProcess().SessionId,own=Process.GetCurrentProcess().Id;
 void RefreshApps(){
 var rows=new List<Row>();
 foreach(var p in Process.GetProcesses())using(p){try{var r=Inspect(p);if(r!=null)rows.Add(r);}catch{}}
 list.BeginUpdate();list.Items.Clear();
 foreach(var r in rows.OrderByDescending(x=>x.mb))list.Items.Add(new ListViewItem(new[]{r.name,r.id.ToString(),r.mb+" MB",r.can?"Seçilebilir":"Yalnızca izle"}){Tag=r});
 list.EndUpdate();}
 void CloseApps(){
 var selected=list.CheckedItems.Cast<ListViewItem>().Select(x=>(Row)x.Tag).Where(r=>r.can).ToList();
 if(selected.Count==0||selected.Count>8)throw new Exception("1–8 uygulama seç.");
 if(!Ask("Çalışmanı kaydet. Bu pencerelere kapatma isteği gönderilsin mi?\n"+string.Join("\n",selected.Select(r=>r.name+"  "+r.id))))return;
 Tick();baseline=free;int sent=0;
 foreach(var r in selected)try{using(var p=Process.GetProcessById(r.id)){var now=Inspect(p);if(now!=null&&now.can&&now.stamp==r.stamp&&now.name==r.name&&p.CloseMainWindow())sent++;}}catch{}
 status.Text=sent+" kapatma isteği gönderildi. RAM farkı tüm sistemi kapsar. Listeyi birkaç saniye sonra yenile.";
 }
 async Task<long> Probe(IPAddress ip){
 if(ip==null)return -1;
 try{using(var p=new Ping()){var r=await p.SendPingAsync(ip,900);return r.Status==IPStatus.Success?r.RoundtripTime:-1;}}catch{return -1;}}
 Button toggle; bool running,stopping;
 async void Network(){
 if(running){stopping=true;toggle.Text="Durduruluyor";return;}
 IPAddress ip;if(!IPAddress.TryParse(target.Text.Trim(),out ip)){net.Text="Geçerli bir IP gir.";return;}
 target.Enabled=false;running=true;stopping=false;toggle.Text="Testi durdur";
 try{
 var gw=NetworkInterface.GetAllNetworkInterfaces().Where(n=>n.OperationalStatus==OperationalStatus.Up).SelectMany(n=>n.GetIPProperties().GatewayAddresses).Select(g=>g.Address).FirstOrDefault(a=>a.AddressFamily==System.Net.Sockets.AddressFamily.InterNetwork);
 var local=new List<long>();var remote=new List<long>();
 while(running&&!stopping&&!IsDisposed){
 var both=await Task.WhenAll(Probe(gw),Probe(ip));if(IsDisposed)return;
 if(local.Count==20){local.RemoveAt(0);remote.RemoveAt(0);}local.Add(both[0]);remote.Add(both[1]);
 Summary="Hedef   "+Metrics.Net(remote);
 net.Text="Ağ geçidi   "+gw+"     "+Metrics.Net(local)+"\nHedef   "+ip+"     "+Metrics.Net(remote);
 await Task.Delay(1000);}
 }catch(Exception e){net.Text=e.Message;}finally{Summary=null;running=false;if(!IsDisposed){target.Enabled=true;toggle.Text="Ping testi başlat";}}}
 void Scan(){
 if(!Ask("Defender tam taraması başlatılsın mı? Uzun sürebilir. Defender kendi koruma ayarlarına göre işlem yapar."))return;
 Process.Start(new ProcessStartInfo(Path.Combine(Environment.SystemDirectory,@"WindowsPowerShell\v1.0\powershell.exe"),"-NoProfile -NoExit -Command \"Start-MpScan -ScanType FullScan\""){UseShellExecute=true,Verb="runas",WorkingDirectory=Environment.SystemDirectory});
 }
 public string Summary {get;private set;}
 public void Shutdown(){running=false;clock.Stop();if(changed)Safe(()=>Power(true));}
 async void LoadFrames(){
 try{
 using(var d=new OpenFileDialog{Filter="PresentMon|*.csv"}){
 if(d.ShowDialog()!=DialogResult.OK)return;
 string path=d.FileName;
 result.Text="Kare süreleri hesaplanıyor…";
 var output=await Task.Run(()=>Metrics.Frames(File.ReadLines(path)));
 if(!IsDisposed)result.Text=output;
 }
 }catch(Exception e){if(!IsDisposed)result.Text=e.Message;}
 }
 protected override void OnPaint(PaintEventArgs e){
 base.OnPaint(e);var g=e.Graphics;g.TranslateTransform(AutoScrollPosition.X,AutoScrollPosition.Y);
 App.Cards(g,new Rectangle(10,55,788,325),new Rectangle(10,386,788,73),new Rectangle(10,466,788,122),new Rectangle(10,596,788,138));
 App.Tile(g,new Rectangle(24,497,178,34),card);
 }
 public Pulse(){DoubleBuffered=true;
 Text="GameShelf   /   FlexyLabs";BackColor=App.Navy;ForeColor=App.Ink;Font=new Font("Segoe UI",10);
 AutoScaleMode=AutoScaleMode.None;AutoScroll=true;AutoScrollMinSize=new Size(793,750);ClientSize=new Size(835,755);StartPosition=FormStartPosition.CenterScreen;
 B("‹  Kütüphane",24,12,155,()=>Hide(),true);
 L("GameShelf   /   Performans ve ağ",202,9,478,42,16).ForeColor=App.Ink;
 live=L("",24,60,760,48,13);live.BackColor=Color.Transparent;live.ForeColor=App.Ink;
 L("01    UYGULAMALAR     /     Anlık bellek görüntüsü",24,115,740,30);
 list.Bounds=new Rectangle(24,147,760,150);list.BackColor=App.Surface;list.ForeColor=App.Ink;list.View=View.Details;list.CheckBoxes=true;list.FullRowSelect=true;list.BorderStyle=BorderStyle.None;
 list.Columns.Add("İşlem",340);list.Columns.Add("PID",90);list.Columns.Add("RAM",120);list.Columns.Add("Erişim",165);
 list.ItemCheck+=(o,e)=>{if(!((Row)list.Items[e.Index].Tag).can)e.NewValue=CheckState.Unchecked;};Controls.Add(list);
 B("Listeyi yenile",24,306,140,RefreshApps);B("Seçileni kapat",174,306,160,CloseApps,true);
 B("Yüksek performans",344,306,206,()=>Power(false));B("Eski plana dön",560,306,224,()=>Power(true));
 status=L("Yalnızca tanıdığın uygulamaları seç. Açık belgelerini önce kaydet.",24,345,760,35);
 L("02    GÜVENLİK     /     Microsoft Defender",24,383,760,28);
 B("Tam tarama",24,416,192,Scan,true);
 B("Çevrimdışı tarama seçenekleri",226,416,308,()=>Open("windowsdefender://threat"));
 B("Koruma geçmişi",544,416,240,()=>Open("windowsdefender://history"));
 L("03    AĞ     /     Son 20 örnek • Test, kütüphaneye dönünce sürer",24,464,760,28);
 target.BackColor=card;target.ForeColor=App.Ink;target.BorderStyle=BorderStyle.None;target.Bounds=new Rectangle(36,506,152,30);target.Text="1.1.1.1";Controls.Add(target);
 toggle=B("Ping testi başlat",214,496,178,Network,true);B("Kaynak İzleyicisi",402,496,170,()=>Open(Path.Combine(Environment.SystemDirectory,"resmon.exe")));B("Başlangıç uygulamaları",582,496,202,()=>Open("ms-settings:startupapps"));
 net=L("Test başlatılana kadar ping gönderilmez.",24,538,760,49);
 L("04    OYUN     /     Kare süreleri ve Windows ayarları",24,591,760,30);
 B("PresentMon CSV aç",24,625,230,LoadFrames,true);
 B("GPU tercihleri",264,625,255,()=>Open("ms-settings:display-advancedgraphics"));
 B("Oyun modu",529,625,255,()=>Open("ms-settings:gaming-gamemode"));
 result=L("Aynı oyun sahnesini ayar öncesi ve sonrası ayrı ölç.",24,668,760,59);
 bool initialized=false;VisibleChanged+=(o,e)=>{if(initialized)return;initialized=true;Safe(()=>{Tick();RefreshApps();if(File.Exists(backup))status.Text="Önceki oturumdan güç planı kaydı var. Eski plana dön düğmesini kullan.";clock.Interval=1500;clock.Tick+=(a,b)=>Tick();clock.Enabled=Visible;});};
 VisibleChanged+=(o,e)=>{clock.Enabled=Visible;if(Visible)Tick();};
 Disposed+=(o,e)=>clock.Dispose();
 }
}
