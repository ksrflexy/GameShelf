using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.IO;
using System.Diagnostics;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Runtime.InteropServices;
using System.Text;
using System.IO.Compression;
using System.Drawing.Imaging;
using System.Text.RegularExpressions;
using System.Net;
using System.Security.Cryptography;
using Microsoft.Win32;
[assembly:System.Reflection.AssemblyVersion("0.7.0.0")]
[assembly:System.Reflection.AssemblyCompany("Batuhan Keser")]
[assembly:System.Reflection.AssemblyProduct("GameShelf")]
namespace GameShelf
{
partial class App : Form
{
    const string Brand = "GameShelf";
    static string Home =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), Brand);
    static bool en = File.Exists(Path.Combine(Home, "EN"));
    static string T(string tr, string eng) { return en ? eng : tr; }
    static string FileAt(string n)
    {
        Directory.CreateDirectory(Home);
        return Path.Combine(Home, n);
    }
    static void Keep(string n, string s)
    {
        string p = FileAt(n), tmp = p + ".new";
        File.WriteAllText(tmp, s);
        if (File.Exists(p))
            File.Replace(tmp, p, null);
        else
            File.Move(tmp, p);
    }
    static string Read(string n)
    {
        string p = FileAt(n);
        return File.Exists(p) ? File.ReadAllText(p) : "";
    }
    internal static Color Ink = Color.FromArgb(241, 244, 250), Stone = Color.FromArgb(166, 180, 201),
                 Navy = Color.FromArgb(15, 19, 29), Card = Color.FromArgb(30, 37, 52),
                 Accent = ColorTranslator.FromHtml("#b69afb");
    static Font Face(float s, bool b = false)
    {
        return new Font("Segoe UI", s, b ? FontStyle.Bold : FontStyle.Regular, GraphicsUnit.Pixel);
    }
    Pulse pulse;
    Label Info;
    internal static Color Mix(Color x, Color y, int f)
    {
        return Color.FromArgb((x.R * f + y.R * (100 - f)) / 100, (x.G * f + y.G * (100 - f)) / 100,
                              (x.B * f + y.B * (100 - f)) / 100);
    }
    U Put<U>(U c, int x, int y, int w, int h)
        where U : Control
    {
        c.SetBounds(x, y, w, h);
        Controls.Add(c);
        return c;
    }
    Label L(string s, int x, int y, int w, int h, int size = 15, bool bold = false, Color? color = null)
    {
        return Put(new Label { Text = s, ForeColor = color ?? Ink, BackColor = Color.Transparent,
                               Font = Face(size, bold), TextAlign = ContentAlignment.MiddleLeft,
                               AutoEllipsis = true, UseMnemonic = false },
                   x, y, w, h);
    }
    Button B(string s, int x, int y, int w, Action action, bool primary = false, int h = 41)
    {
        var b = Put(new Pill { Font = Face(14, true), Text = s, FlatStyle = FlatStyle.Flat,
                                 BackColor = primary ? Accent : Card, ForeColor = primary ? Navy : Ink,
                                 Cursor = Cursors.Hand },
                    x, y, w, h);
        b.FlatAppearance.BorderSize = 0;
        b.Click += (o, e) => Run(action);
        return b;
    }
    void Run(Action a)
    {
        try
        {
            a();
        }
        catch (Exception e)
        {
            Error(e);
        }
    }
    void Error(Exception e)
    {
        if (!IsDisposed)
            MessageBox.Show(this, e.Message, Brand, MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
    void Say(string s) { Info.Text = s; }
    CheckBox Check(string s, int x, int y, int w, bool enabled = false)
    {
        return Put(new CheckBox { BackColor=Surface,Text = s, ForeColor = Ink, Checked = enabled }, x, y, w, 32);
    }
    ComboBox Choices(int x, int y, int w, params string[] opts)
    {
        var c =
            Put(new ComboBox { BackColor = Card, ForeColor = Ink, DropDownStyle = ComboBoxStyle.DropDownList,
                               FlatStyle = FlatStyle.Flat, Font = Face(16) },
                x, y, w, 32);
        c.Items.AddRange(opts);
        if (opts.Length > 0)
            c.SelectedIndex = 0;
        return c;
    }
    Timer TickEvery(int t, Action a)
    {
        var z = new Timer { Interval = t };
        z.Tick += (s, e) =>
        {
            try
            {
                a();
            }
            catch (Exception err)
            {
                z.Stop();
                Error(err);
            }
        };
        FormClosed += (s, e) => z.Dispose();
        z.Start();
        return z;
    }
    string Folder(string heading)
    {
        using (var d = new FolderBrowserDialog { Description = heading }) return d.ShowDialog(this) ==
                DialogResult.OK
            ? d.SelectedPath
            : null;
    }
    string Pick(string filter)
    {
        using (var d = new OpenFileDialog { Filter = filter }) return d.ShowDialog(this) == DialogResult.OK
            ? d.FileName
            : null;
    }
    bool Ask(string message)
    {
        return MessageBox.Show(this, message, Brand, MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                               MessageBoxDefaultButton.Button2) == DialogResult.Yes;
    }
    static void OpenDir(string dir)
    {
        if (Directory.Exists(dir))
            Process.Start(new ProcessStartInfo(dir) { UseShellExecute = true });
    }
    internal static GraphicsPath Round(Rectangle r, int d)
    {
        var p = new GraphicsPath();
        p.AddArc(r.Left, r.Top, d, d, 180, 90);
        p.AddArc(r.Right - d, r.Top, d, d, 270, 90);
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        p.AddArc(r.Left, r.Bottom - d, d, d, 90, 90);
        p.CloseFigure();
        return p;
    }
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        Cards(g,new Rectangle(12,103,572,380),new Rectangle(591,103,217,380));
        Circle(g,Accent,26,17,62);
        using(var f=Face(32,true))TextRenderer.DrawText(g,"G",f,new Rectangle(26,17,62,62),Navy,TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter);
        using(var f=Face(27,true))TextRenderer.DrawText(g,Brand,f,new Point(95,18),Ink);
        Tile(g,new Rectangle(309,118,263,41),Card,20);
        if(list!=null&&list.Items.Count==0){
            Circle(g,Card,256,218,86);
            Tile(g,new Rectangle(266,242,66,38),Accent,18);
            using(var pen=new Pen(Navy,3)){
                g.DrawLine(pen,278,261,292,261);g.DrawLine(pen,285,254,285,268);
            }
            Circle(g,Navy,307,261,6);Circle(g,Navy,315,254,6);
            using(var f=Face(20,true))TextRenderer.DrawText(g,games.Count==0?T("İlk oyununu ekle","Add your first game"):T("Eşleşme yok","No matches"),f,new Rectangle(26,320,540,36),Ink,TextFormatFlags.HorizontalCenter);
            using(var f=Face(15))TextRenderer.DrawText(g,games.Count==0?T("EXE ekle ile başla veya kütüphaneni tara.","Add an EXE or scan your game library."):T("Aramayı ve favori filtresini kontrol et.","Check your search and favorites filter."),f,new Rectangle(26,362,540,35),Stone,TextFormatFlags.HorizontalCenter);
        }
    }
    App()
    {
        Text = Brand;
        if (Environment.OSVersion.Platform == PlatformID.Win32NT)
            Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        AutoScaleMode = AutoScaleMode.None;
        DoubleBuffered = true;
        ClientSize = new Size(820, 544);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        Swatches();BackColor = Navy;
        ForeColor = Ink;
        Font = Face(15);
        L(T("Steam, Epic Games ve yerel oyunlar", "Steam, Epic Games and local games"), 99, 55, 319, 28, 15,
          false, Stone);
        B(en ? "TR" : "EN", 730, 22, 62,
          () =>
          {
              if (en)
                  File.Delete(FileAt("EN"));
              else
                  Keep("EN", "1");
              Say(T("Dil değişikliği için yeniden aç.", "Reopen to switch language."));
          },
          false, 36);
        Info = L(T("Hazır", "Ready"), 28, 495, 344, 44, 14, false, Stone);
        L("v0.7.0", 740, 495, 60, 44, 13, true, Accent);
        Setup();
        B("Pro Arena",425,22,138,()=>Page(false),true,34); B("Smart Mix",572,22,139,()=>Page(true),false,34);
        FormClosing+=(s,e)=>StopAudio();
        var summary = L("", 28, 495, 344, 44, 14, true, Accent);
        summary.Visible = false;
        var ticker = new Timer {Interval=1000};
        ticker.Tick += (sender,args) => {
            summary.Visible = (arena==null||!arena.Visible) && (mixer==null||!mixer.Visible) && pulse != null && !pulse.Visible && pulse.Summary != null;
            if(summary.Visible){summary.Text=pulse.Summary.Replace("Hedef   ","").Replace("   •   "," · ");summary.BringToFront();}
        };
        ticker.Start();
        Disposed += (sender,args) => ticker.Dispose();
    }

    [STAThread]
    static void Main(string[] args)
    {
        if (args.Length == 1 && args[0] == "--test")
        {
            Test(); Metrics.Check(); ExtraTest();
            Console.WriteLine(Brand + " OK");
            return;
        }

        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        if(args.Length==1 && args[0]=="--test-mix"){
            try{ MixDesk.Smoke(); }
            catch(Exception e){Console.Error.WriteLine(e);Environment.ExitCode=1;}
            return;
        }
        try
        {
            using (var single = new System.Threading.Mutex(true, @"Local\Batuhan." + Brand, out bool created))
            {
                if (!created)
                {
                    MessageBox.Show(Brand + T(" zaten açık.", " is already running."));
                    return;
                }
                Application.Run(new App());
            }
        }
        catch (Exception e)
        {
            MessageBox.Show(e.Message, Brand);
        }
    }
    static void Assert(bool ok)
    {
        if (!ok)
            throw new Exception(Brand + " test failed");
    }

    class Game
    {
        public string Title, Store, Link;
        public override string ToString() { return Title; }
    }
    List<Game> games = new List<Game>();
    ListBox list;
    TextBox filter;
    CheckBox only;
    HashSet<string> stars = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
    static string Field(string data, string field)
    {
        var m = Regex.Match(data, "\"" + field + "\"\\s*\"([^\"]+)\"", RegexOptions.IgnoreCase);
        return m.Success ? m.Groups[1].Value : "";
    }
    static Game Steam(string s)
    {
        string id = Field(s, "appid");
        return Regex.IsMatch(id, @"^\d+$")
                   ? new Game { Title = Field(s, "name"), Link = "steam://rungameid/" + id, Store = "Steam" }
                   : null;
    }
    static Game Epic(string s)
    {
        var d = new System.Web.Script.Serialization.JavaScriptSerializer()
                    .Deserialize<Dictionary<string, object>>(s);
        if (!d.ContainsKey("DisplayName") || !d.ContainsKey("AppName") ||
            d.ContainsKey("bIsIncompleteInstall") && true.Equals(d["bIsIncompleteInstall"]))
            return null;
        return new Game { Title = d["DisplayName"].ToString(),
                          Link = "com.epicgames.launcher://apps/" +
                                 Uri.EscapeDataString(d["AppName"].ToString()) + "?action=launch&silent=true",
                          Store = "Epic Games" };
    }
    void Add(Game g)
    {
        if (g != null && !string.IsNullOrWhiteSpace(g.Title) &&
            !games.Any(x => x.Link.Equals(g.Link, StringComparison.OrdinalIgnoreCase)))
            games.Add(g);
    }
    void Manual(string f)
    {
        if (File.Exists(f) && f.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) && Path.IsPathRooted(f))
            Add(new Game { Title = Path.GetFileNameWithoutExtension(f), Link = f,
                           Store = T("Yerel", "Local") });
    }
    void Scan()
    {
        games.Clear();
        foreach (var f in Read("manual").Split('\n'))
            Manual(f);
        string steam =
            Registry.GetValue(@"HKEY_CURRENT_USER\Software\Valve\Steam", "SteamPath", null) as string;
        if (steam != null)
        {
            var paths = new HashSet<string> { steam };
            string vdf = Path.Combine(steam, "steamapps", "libraryfolders.vdf");
            if (File.Exists(vdf))
                foreach (string line in File.ReadLines(vdf))
                {
                    string path = Field(line, "path");
                    if (path != "")
                        paths.Add(path.Replace(@"\\", @"\"));
                }
            foreach (var p in paths)
            {
                string dir = Path.Combine(p, "steamapps");
                if (Directory.Exists(dir))
                    foreach (string f in Directory.GetFiles(dir, "appmanifest_*.acf"))
                        try
                        {
                            Add(Steam(File.ReadAllText(f)));
                        }
                        catch (IOException)
                        {
                        }
            }
        }
        string ep = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
                                 @"Epic\EpicGamesLauncher\Data\Manifests");
        if (Directory.Exists(ep))
            foreach (string f in Directory.GetFiles(ep, "*.item"))
                try
                {
                    Add(Epic(File.ReadAllText(f)));
                }
                catch (Exception)
                {
                    continue;
                }
        ShowGames();
    }
    void ShowGames()
    {
        list.Items.Clear();
        foreach (var g in games
                     .Where(a => (!only.Checked || stars.Contains(a.Link)) &&
                                 a.Title.IndexOf(filter.Text, StringComparison.CurrentCultureIgnoreCase) >= 0)
                     .OrderByDescending(a => stars.Contains(a.Link))
                     .ThenBy(a => a.Title))
            list.Items.Add(g);
        if (list.Items.Count > 0)
            list.SelectedIndex = 0;
        list.Visible=list.Items.Count>0;Invalidate();Say(list.Items.Count +
            T(" oyun   •   Çift tıklayarak başlat", " games   •   Double click to launch"));
    }
    void StartGame()
    {
        var g = list.SelectedItem as Game;
        if (g != null && Ask(T("Başlatılsın mı?", "Launch this game?") + "\n\n" + g.Title + "\n" + g.Link))
            Process.Start(new ProcessStartInfo(g.Link) { UseShellExecute = true });
    }
    void Setup()
    {
        stars.UnionWith(Read("stars").Split('\n'));
        L(T("Kütüphane", "Library"), 28, 114, 225, 44, 22, true);
        L(T("Ara", "Search"), 263, 118, 66, 36, 14, true, Stone);
        filter = Put(new TextBox { BackColor = Card, ForeColor = Ink, Font = Face(17),
                                   BorderStyle = BorderStyle.None },
                     324, 129, 232, 32);
        only = Check(T("Sadece favoriler", "Favorites only"), 621, 120, 170);
        list =
            Put(new ListBox { BorderStyle = BorderStyle.None, BackColor = Surface, ForeColor = Ink,
                              DrawMode = DrawMode.OwnerDrawFixed, ItemHeight = 48, IntegralHeight = false },
                28, 174, 539, 294);
        list.DrawItem += (s, e) =>
        {
            if (e.Index < 0 || e.Index >= list.Items.Count)
                return;
            var a = (Game)list.Items[e.Index];
            var r = e.Bounds;
            bool sel = (e.State & DrawItemState.Selected) != 0;
            e.Graphics.SmoothingMode=SmoothingMode.AntiAlias;
            using(var brush=new SolidBrush(Surface))e.Graphics.FillRectangle(brush,r);
            if(sel)Tile(e.Graphics,new Rectangle(0,r.Y+1,r.Width-2,r.Height-2),Card,21);
            Circle(e.Graphics,sel?Accent:Card,6,r.Y+6,34);
            TextRenderer.DrawText(e.Graphics,stars.Contains(a.Link)?"★":a.Title.Substring(0,1).ToUpperInvariant(),Font,new Rectangle(6,r.Y+6,34,34),sel?Navy:Accent,TextFormatFlags.VerticalCenter|TextFormatFlags.HorizontalCenter);
            TextRenderer.DrawText(e.Graphics, a.Title, Font, new Rectangle(50, r.Top, 330, r.Height), Ink,
                                  TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis |
                                      TextFormatFlags.NoPrefix);
            TextRenderer.DrawText(e.Graphics, a.Store, Font, new Point(396, r.Top + 12), Stone);
        };
        list.VisibleChanged+=(o,e)=>Invalidate();
        list.DoubleClick += (s, e) => Run(StartGame);
        filter.TextChanged += (s, e) => ShowGames();
        only.CheckedChanged += (s, e) => ShowGames();
        B(T("Oyunu başlat", "Launch game"), 601, 174, 197, StartGame, true);
        B(T("Favoriyi değiştir", "Toggle favorite"), 601, 229, 197,
          () =>
          {
              Game a = list.SelectedItem as Game;
              if (a == null)
                  return;
              if (!stars.Add(a.Link))
                  stars.Remove(a.Link);
              Keep("stars", string.Join("\n", stars));
              ShowGames();
              list.SelectedItem = a;
          });
        B(T("EXE ekle", "Add EXE"), 601, 284, 197,
          () =>
          {
              string p = Pick("Windows|*.exe");
              if (p == null)
                  return;
              Manual(p);
              Keep("manual",
                   string.Join("\n",
                               games.Where(a => a.Link.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
                                   .Select(a => a.Link)));
              ShowGames();
          });
        B(T("Yeniden tara", "Rescan"), 601, 339, 197, Scan);
        B(T("Performans ve ağ", "Performance (TR)"), 601, 394, 197, () => {
            if (pulse == null) {
                pulse = new Pulse();
                pulse.TopLevel = false;
                pulse.FormBorderStyle = FormBorderStyle.None;
                pulse.Dock = DockStyle.Fill;
                Controls.Add(pulse);
                FormClosing += (sender, args) => pulse.Shutdown();
            }
            pulse.Show();
            pulse.BringToFront();
            pulse.Focus();
        }, true);
        Shown += (s, e) => Run(Scan);
    }
    static void Test()
    {
        Assert(Steam("\"appid\" \"456\" \"name\" \"One\"").Link == "steam://rungameid/456");
        Assert(Steam("\"appid\" \"bad\"") == null);
        Assert(Epic("{\"AppName\":\"App X\",\"DisplayName\":\"X\"}").Link.Contains("App%20X"));
        Assert(Epic("{}") == null);
    }
}
}
