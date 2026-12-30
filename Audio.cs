using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Collections.Generic;
namespace GameShelf {
[ComImport,Guid("BCDE0395-E52F-467C-8E3D-C4579291692E")] class Devices{}
[ComImport,Guid("A95664D2-9614-4F35-A746-DE8DB63617E6"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]interface Endpoints{
 void Skip();void Default(int flow,int role,out Device dev);}
[ComImport,Guid("D666063F-1587-4E43-81F1-B948E807363F"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]interface Device{
 void Activate(ref Guid iid,uint ctx,IntPtr p,[MarshalAs(UnmanagedType.IUnknown)]out object manager);}
[ComImport,Guid("77AA99A0-1BD6-484F-8BC7-2C654C9A9B6F"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]interface Manager{
 void A();void B();void Sessions(out Sessions list);}
[ComImport,Guid("E2F5BB11-0570-40CA-ACDD-3AA01277DEE8"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]interface Sessions{
 void Count(out int n);void Get(int n,[MarshalAs(UnmanagedType.IUnknown)]out object session);}
[ComImport,Guid("BFB7FF88-7239-4FC9-8FA2-07C950BE9C6D"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]interface Control2{
 void State(out int state);void B();void C();void D();void E();void F();void G();void H();void I();void J();void K();void Pid(out int pid);}
[ComImport,Guid("87CE5498-68D6-44E5-9215-6DA47EF883D8"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]interface Volume{
 void Set(float v,IntPtr context);void Get(out float v);}
[ComImport,Guid("C02216F6-8C67-4B5B-9D00-D008E73E0064"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]interface Meter{void Peak(out float peak);}
class Audio{
 [DllImport("user32.dll")]static extern IntPtr GetForegroundWindow();
 [DllImport("user32.dll")]static extern uint GetWindowThreadProcessId(IntPtr h,out int pid);
 [DllImport("user32.dll")]static extern short GetAsyncKeyState(int key);
 [DllImport("user32.dll")]static extern bool PostMessage(IntPtr h,uint msg,IntPtr w,IntPtr l);
 public static void Media(int cmd){
 foreach(var p in Process.GetProcessesByName("Spotify"))using(p){
 var h=p.MainWindowHandle;if(h!=IntPtr.Zero&&PostMessage(h,0x319,h,(IntPtr)(cmd<<16)))return;}
 throw new Exception("Spotify masaüstü penceresini aç.");}
 static string Name(int id){try{using(var p=Process.GetProcessById(id))return p.ProcessName.ToLowerInvariant();}catch{return "";}}
 static bool Game(string n){return n=="cs2"||n=="valorant-win64-shipping";}
 class Track{public Volume v;public float original,last;}
 List<Track> music=new List<Track>(); List<Meter> game=new List<Meter>();
 Manager manager;int ticks,hold,foreground;bool active;
 public Audio(){Device dev;((Endpoints)new Devices()).Default(0,1,out dev);object obj;Guid iid=typeof(Manager).GUID;dev.Activate(ref iid,23,IntPtr.Zero,out obj);manager=(Manager)obj;}
 void Scan(int pid){
 Sessions ss;manager.Sessions(out ss);int count;ss.Count(out count);game.Clear();
 for(int i=0;i<count;i++){
 object o;ss.Get(i,out o);var c=(Control2)o;int id,state;c.Pid(out id);c.State(out state);
 if(state==2)continue;
 if(id==pid&&active&&o is Meter)game.Add((Meter)o);
 if(!(o is Volume))continue;
 var v=(Volume)o;if(music.Exists(t=>ReferenceEquals(t.v,v))||Name(id)!="spotify")continue;
 float f;v.Get(out f);music.Add(new Track{v=v,original=f,last=f});
 }}
 public static float Factor(bool shift,bool action){return action?.32f:shift?.75f:1f;}
 public string Step(float cap,bool walk,bool fire,bool loud){
 int pid;GetWindowThreadProcessId(GetForegroundWindow(),out pid);
 if(pid!=foreground||ticks%25==0){
 bool previous=active;
 foreground=pid;active=Game(Name(pid));
 if(!active)hold=0;
 if(active||previous||ticks%100==0)Scan(pid);
 }
 ticks++;
 if(!active&&music.Count>0&&music.TrueForAll(t=>t.last==t.original))return "Hazır • CS2 veya VALORANT ön plana gelince başlayacak.";
 bool shift=active&&walk&&GetAsyncKeyState(16)<0;
 bool action=active&&fire&&GetAsyncKeyState(1)<0;
 if(active&&loud)foreach(var m in game){float f;m.Peak(out f);if(f>.56f)action=true;}
 if(!fire&&!loud)hold=0;if(action)hold=15;
 var factor=Factor(shift,hold>0);
 if(hold>0)hold--;
 foreach(var t in music){
 float now;t.v.Get(out now);if(Math.Abs(now-t.last)>.002f)t.original=now;
 float dest=active?Math.Min(t.original,cap)*factor:t.original;
 float next=dest>now&&active?Math.Min(dest,now+.035f):dest;
 if(Math.Abs(next-now)>.0001f)t.v.Set(next,IntPtr.Zero);t.last=next;
 }
 if(music.Count==0)return "Spotify sesi bekleniyor • Varsayılan çıkışta müzik başlat.";
 return !active?"Hazır • CS2 veya VALORANT ön plana gelince başlayacak.":factor<.5f?"Yoğun an • −%68":shift?"Shift • −%25":"Oyun • Ses tavanı etkin";
 }
 public bool Stop(){bool ok=true;foreach(var t in music)try{float now;t.v.Get(out now);if(Math.Abs(now-t.last)<.002f)t.v.Set(t.original,IntPtr.Zero);}catch{ok=false;}return ok;}
}
}
