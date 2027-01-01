using System;
using System.Drawing.Drawing2D;
using System.Device.Location;
using System.IO;
using System.Net;
using System.Drawing;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using System.Globalization;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Diagnostics;
using Microsoft.Win32;
using System.Linq;
using System.Runtime.InteropServices;
using System.Web.Script.Serialization;
[assembly: System.Reflection.AssemblyVersion("1.8.0.0")]
[assembly: System.Reflection.AssemblyProduct("PUSULA")]
partial class Vakit:Form {
 const string seed=@"2027-01-01 06:32 07:59 12:58 15:27 17:48 19:10
2027-01-02 06:32 07:59 12:59 15:28 17:49 19:10
2027-01-03 06:32 07:59 12:59 15:29 17:50 19:11
2027-01-04 06:32 07:59 13:00 15:29 17:50 19:12
2027-01-05 06:32 07:59 13:00 15:30 17:51 19:13
2027-01-06 06:32 07:59 13:01 15:31 17:52 19:14
2027-01-07 06:32 07:59 13:01 15:32 17:53 19:14
2027-01-08 06:33 07:59 13:01 15:33 17:54 19:15
2027-01-09 06:33 07:59 13:02 15:33 17:55 19:16
2027-01-10 06:33 07:59 13:02 15:34 17:56 19:17
2027-01-11 06:33 07:59 13:03 15:35 17:57 19:18
2027-01-12 06:32 07:58 13:03 15:36 17:58 19:19
2027-01-13 06:32 07:58 13:03 15:37 17:59 19:19
2027-01-14 06:32 07:58 13:04 15:38 18:00 19:20
2027-01-15 06:32 07:58 13:04 15:39 18:01 19:21
2027-01-16 06:32 07:57 13:05 15:40 18:02 19:22
2027-01-17 06:32 07:57 13:05 15:41 18:03 19:23
2027-01-18 06:31 07:57 13:05 15:42 18:04 19:24
2027-01-19 06:31 07:56 13:06 15:43 18:05 19:25
2027-01-20 06:31 07:56 13:06 15:43 18:06 19:26
2027-01-21 06:30 07:55 13:06 15:44 18:07 19:27
2027-01-22 06:30 07:55 13:06 15:45 18:08 19:28
2027-01-23 06:30 07:54 13:07 15:46 18:09 19:29
2027-01-24 06:29 07:54 13:07 15:47 18:10 19:30
2027-01-25 06:29 07:53 13:07 15:48 18:11 19:30";
 static CultureInfo tr=new CultureInfo("tr-TR");
 static bool simulation; static DateTime Now {get{return simulation?new DateTime(2027,1,1,12,32,0):DateTime.UtcNow.AddHours(3);}}
 static string dir=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Pusula")+"\\";
 Dictionary<DateTime,string[]> days=new Dictionary<DateTime,string[]>();
 string[] names={"İmsak","Güneş","Öğle","İkindi","Akşam","Yatsı"};
 Timer timer=new Timer();
 bool drag;
 Point origin,initial;
 [System.Runtime.InteropServices.DllImport("user32.dll")] static extern bool SetProcessDPIAware();
 [System.Runtime.InteropServices.DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
 [System.Runtime.InteropServices.DllImport("user32.dll")] static extern bool AllowSetForegroundWindow(int pid);
 static void WakeExisting(){
  using(var signal=System.Threading.EventWaitHandle.OpenExisting(wakeName)){
   int self=Process.GetCurrentProcess().Id;
   foreach(var proc in Process.GetProcessesByName(System.IO.Path.GetFileNameWithoutExtension(Application.ExecutablePath)))
    using(proc)try{
     if(proc.Id!=self&&String.Equals(proc.MainModule.FileName,Application.ExecutablePath,StringComparison.OrdinalIgnoreCase))AllowSetForegroundWindow(proc.Id);
    }catch(System.ComponentModel.Win32Exception){}catch(InvalidOperationException){}
   signal.Set();
  }
 }
 [System.Runtime.InteropServices.DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr h,out Rectangle r);
 [System.Runtime.InteropServices.DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr h,IntPtr after,int x,int y,int w,int ht,uint flags);
 protected override bool ShowWithoutActivation {get{return true;}}
 protected override CreateParams CreateParams {get{var p=base.CreateParams;p.ExStyle|=128;return p;}}
 void Read(string data){
 foreach(string line in data.Split('\n')){
 var a=line.Trim().Split(' '); DateTime d;
 if(a.Length==7 && DateTime.TryParseExact(a[0],"yyyy-MM-dd",CultureInfo.InvariantCulture,DateTimeStyles.None,out d)) {
 bool good=true;
 for(int i=1;i<=6;i++) if(!Regex.IsMatch(a[i],@"^([01]\d|2[0-3]):[0-5]\d$") || (i>1 && string.CompareOrdinal(a[i-1],a[i])>=0))good=false;
 if(good)days[d]=new List<string>(a).GetRange(1,6).ToArray();
 }}}
 static string Parse(string html){
 string result="";
 foreach(Match row in Regex.Matches(html,@"(?is)<tr\b[^>]*>(.*?)</tr>")){
 string t=Regex.Replace(WebUtility.HtmlDecode(Regex.Replace(row.Groups[1].Value,"<[^>]+>"," ")),@"\s+"," ");
 var date=Regex.Match(t,@"\b\d{1,2} \p{L}+ 20\d\d\b");DateTime day;
 var times=Regex.Matches(t,@"\b\d\d:\d\d\b");
 if(times.Count!=6 || !DateTime.TryParseExact(date.Value,"d MMMM yyyy",tr,DateTimeStyles.None,out day))continue;
 result+=day.ToString("yyyy-MM-dd",CultureInfo.InvariantCulture);
 foreach(Match m in times)result+=" "+m.Value;
 result+="\n";
 }return result;}
 string Next(DateTime n,out string left){
 urgent=false;left="Takvimi aç";if(!days.ContainsKey(n.Date))return "Veri yok";
 for(int k=0;k<2;k++){
 var d=n.Date.AddDays(k);if(!days.ContainsKey(d))break;
 for(int i=0;i<6;i++){
 var t=days[d][i];var span=d.Add(TimeSpan.Parse(t,CultureInfo.InvariantCulture))-n;
 if(span.TotalSeconds<=0)continue;
 urgent=i!=1&&span.TotalMinutes<=10;int m=(int)Math.Ceiling(span.TotalMinutes);
 left=span.TotalSeconds<60?Math.Ceiling(span.TotalSeconds)+" sn kaldı":(m>=60?m/60+" sa ":"")+m%60+" dk kaldı";
 return names[i]+" "+t;
 }}return "Yarın eksik";}
 static string Sky(int code){
 if(code==0)return "Açık";
 if(code<=2)return "Az bulutlu";
 if(code==3)return "Bulutlu";
 if(code<=48)return "Sisli";
 if(code<=57)return "Çisenti";
 if(code<=67)return "Yağmurlu";
 if(code<=77||code==85||code==86)return "Karlı";
 return code>=95?"Fırtınalı":"Sağanak";}

 const string market="https://finans.truncgil.com/v4/today.json",
 run=@"Software\Microsoft\Windows\CurrentVersion\Run";
 string[] links={"https://namazvakitleri.diyanet.gov.tr/","https://open-meteo.com/",market,"https://www.doviz.com/akaryakit-fiyatlari"};
 string[] titles={"Namaz vakti","Hava durumu","Döviz","Gram altın","Yakıt • PO","Sistem","Pil","Saat"};
 string[] glyph={"☾","☁","₺","◆","◈","▥","▰","◷"};
 int[] seconds={12,5,5,5,5,4,4,3},src={0,1,2,2,3,-1,-1,-1};
 string[] values=new string[8],data=new string[4];
 DateTime[] stamp=new DateTime[4],due=new DateTime[4];
 bool[] fetching=new bool[4],failed=new bool[4];
 bool urgent,rain,low,auto=true,dark=true,testing;
 int active=-1,mode=0;
 DateTime until,themeTime;
 const string feedback="https://github.com/Muyucu/Pusula/issues/new?template=degerlendirme.yml";
 void Review(){
 if(MessageBox.Show("GitHub’da puan ve yorum bırakabilirsin. Gönderdiğin yorum herkese açık olur. Kişisel bilgi paylaşma.\n\nGeri bildirim formu açılsın mı?","PUSULA • Bizi değerlendir",MessageBoxButtons.YesNo,MessageBoxIcon.Information)!=DialogResult.Yes)return;
 try{Process.Start(feedback);}catch{MessageBox.Show(feedback,"Form bağlantısı");}}
 Timer progress=new Timer();
 Stopwatch elapsed=new Stopwatch();
 double duration=1;
 static double Remaining(double used,double total){return Math.Max(0,Math.Min(1,1-used/Math.Max(1,total)));}
 void Frame(){
 if(inTray||Opacity==0||active<0||!Bar())return;
 if(elapsed.Elapsed.TotalSeconds>=duration){Tick();return;}
 Invalidate(Box(0,31,246,3));}
 
 Timer anim=new Timer();
 Stopwatch sw=new Stopwatch();
 string caption="";
 float scale;
 Form panel;
 Color bg,card,fg,muted,accent;
 JavaScriptSerializer json=new JavaScriptSerializer();
 static string Clean(string s){return Regex.Replace(WebUtility.HtmlDecode(Regex.Replace(s,"<[^>]*>"," ")) ,@"\s+"," ").Trim();}
 static string Get(string address){
 var req=(HttpWebRequest)WebRequest.Create(address);req.Timeout=10000;req.ReadWriteTimeout=10000;req.UserAgent="Mozilla/5.0 (Windows NT 10.0; Win64; x64) Pusula/1.6";req.AutomaticDecompression=DecompressionMethods.GZip;
 using(var res=req.GetResponse())using(var sr=new StreamReader(res.GetResponseStream()))return sr.ReadToEnd();}
 static string Price(object v){
 string str=Convert.ToString(v,CultureInfo.InvariantCulture);
 decimal p=decimal.Parse(str,str.Contains(",")?tr:CultureInfo.InvariantCulture);
 if(p<=0||p>10000000)throw new FormatException();
 return p.ToString("N2",tr);}
 static string Quote(Dictionary<string,object> obj,params string[] keys){
 foreach(string k in keys)if(obj.ContainsKey(k)){
 var q=(Dictionary<string,object>)obj[k];return Price(q.ContainsKey("Selling")?q["Selling"]:q["Satış"]);}
 throw new FormatException();}
 string Extract(int i,string html){
 if(i==0){string raw=Parse(html);if(!raw.Contains(Now.ToString("yyyy-MM-dd",CultureInfo.InvariantCulture)+" "))throw new FormatException();return raw;}
 if(i==3){
 foreach(Match m in Regex.Matches(html,@"(?is)<tr\b[^>]*>(.*?)</tr>")){
 var line=Clean(m.Value);
 if(!Regex.IsMatch(line,@"(?i)Petrol\s*Ofisi")&&!m.Value.ToLowerInvariant().Contains("petrol-ofisi"))continue;
 var p=Regex.Match(line,@"(?:₺\s*)?(\d{1,4},\d\d)\s*(?:TL|₺)?\s*(?:₺\s*)?(\d{1,4},\d\d).*?(\d\d\.\d\d\.20\d\d)");
 if(p.Success)return "B "+Price(p.Groups[1].Value)+"   M "+Price(p.Groups[2].Value)+"|"+p.Groups[3].Value;}
 throw new FormatException();}
 var root=new JavaScriptSerializer().Deserialize<Dictionary<string,object>>(html);
 if(i==2){
 var time=root.ContainsKey("Update_Date")?root["Update_Date"].ToString():"";
 return "USD "+Quote(root,"USD")+"   EUR "+Quote(root,"EUR")+"|"+Quote(root,"GRA","Gram Altın","gram-altin")+" TL|"+time;}
 var c=(Dictionary<string,object>)root["current"];
 double t=Convert.ToDouble(c["temperature_2m"]);int code=Convert.ToInt32(c["weather_code"]);
 if(t< -70||t>65||code<0||code>99)throw new FormatException();
 int prob=-1;
 if(root.ContainsKey("hourly")){
 var hourly=(Dictionary<string,object>)root["hourly"];
 var a=(System.Collections.IList)hourly["precipitation_probability"];
 var ts=(System.Collections.IList)hourly["time"];
 for(int j=0;j<ts.Count;j++){var when=DateTime.Parse(ts[j].ToString(),CultureInfo.InvariantCulture);if(when>Now&&when<=Now.AddHours(1))prob=Convert.ToInt32(a[j]);}}
 return Math.Round(t)+"°C   "+Sky(code)+"|"+prob;}
 void Apply(int i,string raw){
 var a=raw.Split('|');
 if(i==0){Read(raw);if(!days.ContainsKey(Now.Date))throw new FormatException();}
 if(i==1){int p=int.Parse(a[1]);rain=p>=70;values[1]=a[0]+(rain?"  %"+p:"");}
 if(i==2){values[3]=a[1];values[2]=a[0];}
 if(i==3)values[4]=a[0];
 data[i]=raw;}
 void Schedule(int i){due[i]=i==0?stamp[i].Date.AddDays(1):stamp[i].AddMinutes(i==1?30:i==2?15:180);}
 async void RefreshFeed(int i){
 if(fetching[i]||testing||i!=2&&place==null)return;fetching[i]=true;
 int currentRevision=revision;string address=links[i];
 try{
 string r=await Task.Run(()=>{try{return Extract(i,Get(address));}catch{if(i!=2)throw;return Extract(i,Get("https://finans.truncgil.com/today.json"));}});
 if(IsDisposed||i!=2&&currentRevision!=revision)return;
 if(i==0){var today=Now.ToString("yyyy-MM-dd",CultureInfo.InvariantCulture);var check=r.Split('\n').First(x=>x.StartsWith(today+" ")).Split(' ');if(check.Length!=7||check.Skip(1).Any(t=>!Regex.IsMatch(t,@"^([01]\d|2[0-3]):[0-5]\d$"))||check.Skip(1).Distinct().Count()!=6||!check.Skip(1).SequenceEqual(check.Skip(1).OrderBy(t=>t)))throw new FormatException();}Apply(i,r);stamp[i]=Now;failed[i]=false;Schedule(i);
 try{File.WriteAllText(CachePath(i),stamp[i].Ticks+"\n"+r);}catch{}
 }catch{if(IsDisposed||i!=2&&currentRevision!=revision)return;failed[i]=true;due[i]=Now.AddMinutes(i==0?15:5);}
 fetching[i]=false;DrawPanel();}
 [DllImport("kernel32.dll")]static extern bool GetSystemTimes(out long idle,out long kernel,out long user);
 [DllImport("kernel32.dll")]static extern bool GlobalMemoryStatusEx([In,Out]long[] mem);
 long oldTotal,oldIdle;
 void SystemInfo(){
 long id,k,u;long[] mem=new long[8];mem[0]=64;
 if(GetSystemTimes(out id,out k,out u)&&GlobalMemoryStatusEx(mem)){
 long total=k+u,dt=total-oldTotal;
 if(oldTotal>0&&dt>0)values[5]="CPU %"+Math.Max(0,Math.Min(100,100-100*(id-oldIdle)/dt))+"    RAM %"+(mem[0]>>32);
 oldTotal=total;oldIdle=id;}
 var bat=SystemInformation.PowerStatus;low=false;values[6]=null;
 if(bat.BatteryChargeStatus!=BatteryChargeStatus.Unknown&&(bat.BatteryChargeStatus&BatteryChargeStatus.NoSystemBattery)==0&&bat.BatteryLifePercent<=1&&bat.BatteryLifePercent>=0){
 int pc=(int)Math.Round(bat.BatteryLifePercent*100);bool plugged=bat.PowerLineStatus==PowerLineStatus.Online;
 low=pc<=15&&!plugged;values[6]="%"+pc+(plugged?"   Prize bağlı":low?"   Düşük pil":"   Pilde");}}
 bool Stale(int i){int f=src[i];if(f==2&&data[2]!=null){DateTime quote;var fields=data[2].Split('|');if(fields.Length>2&&DateTime.TryParse(fields[2],tr,DateTimeStyles.None,out quote)&&(Now-quote).TotalHours>2)return true;}return f>=0&&(failed[f]||Now>=due[f]||f==3&&data[3]!=null&&!data[3].EndsWith(Now.ToString("dd.MM.yyyy",tr)));}
 bool NeedsLocation(int i){return i==0||i==1||i==4;}
 bool LocalCards(){return seconds[0]+seconds[1]+seconds[4]>0;}
 bool Missing(int i){return place==null&&NeedsLocation(i);}
 bool Ready(int i){return seconds[i]>0&&!Missing(i)&&values[i]!=null;}
 bool inTray,quitting;
 void ToTray(){
  drag=false;Capture=false;if(panel!=null)panel.Close();
  inTray=true;EndMotion();progress.Stop();Opacity=0;Save();
  if(notice!=null)notice.Text="PUSULA  •  Göstermek için tıkla";
 }
 void ShowWidget(){
  inTray=false;Location=Fit(Location);Save();Tick();
  if(!testing&&seconds.All(x=>x==0)&&panel==null)Open(true);
 }
 void TrayClick(){
  if(inTray){ShowWidget();return;}
  if(panel!=null){BringPanel();return;}
  Open(seconds.All(x=>x==0));
 }
 void ExitApp(){quitting=true;Close();}
 protected override void OnFormClosing(FormClosingEventArgs e){
  if(e.CloseReason==CloseReason.UserClosing&&started&&!quitting&&!testing){
   e.Cancel=true;ToTray();
  }
  base.OnFormClosing(e);
 }
 void Tick(){
 if(!testing&&panel!=null&&!panel.ContainsFocus)CheckFocus(panel);
 if(apiPause!=DateTime.MinValue&&DateTime.UtcNow>=apiPause){apiPause=DateTime.MinValue;updateInfo="Yeniden kontrol edebilirsin.";DrawPanel();}
 if(inTray&&panel==null){progress.Stop();Opacity=0;return;}
 var n=Now;
 if(n>=themeTime){Theme();themeTime=n.AddSeconds(20);}
 if(seconds[5]>0||seconds[6]>0)SystemInfo();string b;string a=Next(n,out b);
 values[0]=place==null?null:a+"   "+b;
 if(LocalCards()&&locate&&!choosing&&!locating&&n>=nextFix)Locate();values[7]=n.ToString("HH:mm:ss    d MMM ddd",tr);
 for(int j=0;j<4;j++)if(n>=due[j]&&Enumerable.Range(0,8).Any(x=>src[x]==j&&seconds[x]>0))RefreshFeed(j);
 if(overridePriority&&(active<0||!Ready(active)||n>=until||elapsed.Elapsed.TotalSeconds>=duration))overridePriority=false;
 int pick=active;
 if(auto&&urgent&&Ready(0)&&!overridePriority)pick=0;
 else if(active<0||!Ready(active)||n>=until||elapsed.Elapsed.TotalSeconds>=duration)pick=Adjacent(1);
 if(pick<0){active=-1;EndMotion();caption="";}
 else if(active!=pick||until<=n||elapsed.Elapsed.TotalSeconds>=duration)SelectCard(pick,1,n);

 if(active>=0)caption=values[active];
 if(notice!=null&&!inTray){var tip=active>=0?"PUSULA  •  "+titles[active]+"  "+caption:"PUSULA  •  Paneli aç";tip=tip.Substring(0,Math.Min(63,tip.Length));if(notice.Text!=tip)notice.Text=tip;}
 Invalidate();DrawPanel();
 if(!drag&&Now>=displayCheck){displayCheck=Now.AddSeconds(3);Point here=docked?DockPosition():Fit(Location);if(here!=Location){Location=here;PlacePanel();}}
 Rectangle r;var s=Screen.FromRectangle(Bounds).Bounds;
 IntPtr win=GetForegroundWindow();
 bool full=win!=IntPtr.Zero&&win!=GetShellWindow()&&GetWindowRect(win,out r)&&r.X<=s.Left&&r.Y<=s.Top&&r.Width>=s.Right&&r.Height>=s.Bottom;
 if(!drag){
  double opacity=inTray||seconds.All(x=>x==0)||(hideFull&&full&&panel==null)?0:alpha/100.0;
  if(Math.Abs(Opacity-opacity)>.001)Opacity=opacity;
  if(opacity>0&&!testing&&!choosing&&panel==null)SetWindowPos(Handle,new IntPtr(-1),0,0,0,0,19);
  if(opacity>0&&n>=nextColor&&panel==null)Sample();
  if(!testing)progress.Enabled=opacity>0&&Bar();
 }}
 [DllImport("user32.dll")]static extern IntPtr GetShellWindow();

 int D(float x){return (int)Math.Round(x*scale);}
 Rectangle Box(int x,int y,int w,int h){return new Rectangle(D(x),D(y),D(w),D(h));}
 void Theme(){
 try{dark=mode==1||mode==0&&(int)Registry.GetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize","SystemUsesLightTheme",0)==0;}catch{dark=mode!=2;}
 bg=ColorTranslator.FromHtml(dark?"#08121D":"#E6F0F8");card=ColorTranslator.FromHtml(dark?"#102337":"#F9FCFF");
 fg=ColorTranslator.FromHtml(dark?"#F7FBFF":"#0F2337");muted=ColorTranslator.FromHtml(dark?"#BCD1E2":"#435E75");accent=ColorTranslator.FromHtml(dark?"#7DE5FA":"#005FB0");
 if(SystemInformation.HighContrast){bg=card=SystemColors.Window;fg=muted=SystemColors.WindowText;accent=SystemColors.Highlight;}
 if(!adapt)Palette(bg);if(panel!=null)panel.BackColor=bg;}
 Color Ink(int i){return i==0&&urgent||i==6&&low? (dark?Color.Orange:Color.DarkRed):i==1||i==2?(dark?Color.LightSkyBlue:Color.RoyalBlue):i==3?(dark?Color.Gold:Color.SaddleBrown):accent;}
 void Txt(Graphics g,string t,int x,int y,int w,int h,Color color,int size=13,bool bold=false,bool center=false){
 using(var font=new Font(t.Length==1&&t!="×"?"Segoe UI Symbol":"Segoe UI",D(size),bold&&t.Length>1?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel))
 using(var ink=new SolidBrush(color))
 using(var fmt=new StringFormat(StringFormat.GenericTypographic)){
  fmt.Alignment=center?StringAlignment.Center:StringAlignment.Near;
  fmt.LineAlignment=StringAlignment.Center;
  fmt.FormatFlags=StringFormatFlags.NoWrap;
  fmt.Trimming=StringTrimming.EllipsisCharacter;
  var hint=g.TextRenderingHint;
  g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
  g.DrawString(t,font,ink,Box(x,y,w,h),fmt);
  g.TextRenderingHint=hint;
 }}
 void Fill(Graphics g,Color c,int x,int y,int w,int h,int radius=9){
 var rect=Box(x,y,w,h);int d=Math.Min(Math.Min(rect.Height,rect.Width),D(radius*2));if(d<1)return;
 using(var brush=new SolidBrush(c))using(var p=new System.Drawing.Drawing2D.GraphicsPath()){
 p.AddArc(rect.Left,rect.Top,d,d,180,90);p.AddArc(rect.Right-d,rect.Top,d,d,270,90);p.AddArc(rect.Right-d,rect.Bottom-d,d,d,0,90);p.AddArc(rect.Left,rect.Bottom-d,d,d,90,90);p.CloseFigure();g.FillPath(brush,p);}}
 void Strip(Graphics g,int i,string t,int y){
 Txt(g,glyph[i],4,y,28,34,StripInk(i),19,false,true);
 if(i==4)t="PO   "+t;
 if(i==0&&t.StartsWith("İmsak")&&Now.Hour>16)t="Yarın "+t;
 if(i==3)t="Gram   "+t;
 if(i==1&&place!=null)t=(place.town=="Merkez"?place.city:place.town)+"  "+t;
 if(i==0&&place!=null&&place.central)t="İl • "+t;
 if(unverified&&(i==0||i==1||i==4))t="~ "+t;
 Txt(g,t,36,y,190,34,stripText,t.Length>24?11:13,true);
 Txt(g,Stale(i)?"•":locked?"▪":"›",226,y,15,34,Stale(i)?Color.DarkOrange:StripInk(i),17,true,true);}

 // Strip motion and per-monitor colour sampling. Never store screen images.
 int style=1, speed=340, alpha=94, direction=1, wheelDelta, page, slider;
 bool adapt=true, showBar=true, scrollCards=true;
 readonly string[] effects={"Düz","Yumuşak","Yatay","Dikey","Küp"};
 readonly string[] tabs={"Özet","Kartlar","Görünüm","Genel","Sürüm"};
 Color stripBg,stripText;
 Point hover=new Point(-1,-1);
 Stopwatch colorDelay=Stopwatch.StartNew();DateTime nextColor;
 Stopwatch preview=new Stopwatch();
 bool overridePriority;
 Bitmap outgoing,incoming;
 [DllImport("user32.dll")] static extern IntPtr GetDC(IntPtr window);
 [DllImport("user32.dll")] static extern int ReleaseDC(IntPtr window,IntPtr dc);
 [DllImport("gdi32.dll")] static extern uint GetPixel(IntPtr dc,int x,int y);
 static Color Mix(Color a,Color b,int pct){
  return Color.FromArgb((a.R*(100-pct)+b.R*pct)/100,(a.G*(100-pct)+b.G*pct)/100,(a.B*(100-pct)+b.B*pct)/100);}
 static int Luma(Color c){return (c.R*299+c.G*587+c.B*114)/1000;}
 void Palette(Color sample){
  bool light=Luma(sample)>149;
  stripBg=adapt?Mix(sample,light?Color.White:Color.FromArgb(10,18,29),24):bg;
  stripText=Luma(stripBg)>149?Color.FromArgb(13,26,43):Color.White;
  BackColor=stripBg;}
 void Sample(){
  nextColor=Now.AddSeconds(3);
  if(!adapt||testing||!Visible){Palette(bg);return;}
  var colors=new List<Color>();var bounds=Screen.FromRectangle(Bounds).Bounds;
  IntPtr dc=GetDC(IntPtr.Zero);if(dc==IntPtr.Zero){Palette(bg);return;}
  try{
   for(int i=1;i<=5;i++)foreach(int y in new[]{Top-3,Bottom+3}){
    int x=Left+Width*i/6;
    if(!bounds.Contains(x,y)||(panel!=null&&panel.Bounds.Contains(x,y)))continue;
    uint c=GetPixel(dc,x,y);if(c!=uint.MaxValue)colors.Add(Color.FromArgb((int)(c&255),(int)((c>>8)&255),(int)((c>>16)&255)));
   }
  }finally{ReleaseDC(IntPtr.Zero,dc);}
  if(colors.Count>0)Palette(colors.OrderBy(Luma).ElementAt(colors.Count/2));else Palette(bg);
 }
 bool Cycling(){
  if(active<0||!Ready(active)||(urgent&&auto&&Ready(0)&&!overridePriority))return false;
  for(int i=0;i<8;i++)if(i!=active&&Ready(i))return true;
  return false;}
 bool Bar(){return showBar&&Cycling();}
 int Adjacent(int step){
  for(int j=1;j<=8;j++){int i=(active+step*j+16)%8;if(Ready(i))return i;}
  return -1;}
 void ScrollBy(int delta){
  if(!scrollCards||drag||active<0)return;
  wheelDelta+=delta;
  while(Math.Abs(wheelDelta)>=120){
   int step=wheelDelta>0?-1:1;wheelDelta+=120*step;
   int i=Adjacent(step);if(i<0||i==active)continue;
   overridePriority=true;SelectCard(i,step,Now);Invalidate();DrawPanel();
  }}
 protected override void OnMouseWheel(MouseEventArgs e){
  if(ClientRectangle.Contains(e.Location))ScrollBy(e.Delta);
  base.OnMouseWheel(e);}
 void SelectCard(int pick,int step,DateTime n){
  bool tween=motion&&style!=0&&active>=0&&pick!=active&&Ready(active)&&Opacity>0;
  EndMotion();
  if(tween){direction=step;outgoing=StripImage(active,caption);incoming=StripImage(pick,values[pick]);sw.Restart();anim.Start();}
  active=pick;caption=values[pick];
  duration=seconds[pick]+(!auto?0:pick==1&&rain&&!Stale(1)||pick==6&&low?6:0);
  elapsed.Restart();until=n.AddSeconds(duration);}
 void EndMotion(){
  anim.Stop();if(outgoing!=null)outgoing.Dispose();if(incoming!=null)incoming.Dispose();
  outgoing=incoming=null;}
 Bitmap StripImage(int i,string value){
  var bmp=new Bitmap(D(246),D(34),System.Drawing.Imaging.PixelFormat.Format24bppRgb);
  using(var g=Graphics.FromImage(bmp)){g.Clear(stripBg);Strip(g,i,value,0);}
  return bmp;}
 static void Fade(Graphics g,Bitmap bmp,float opacity,int x,int y){
  using(var attr=new System.Drawing.Imaging.ImageAttributes()){
   var matrix=new System.Drawing.Imaging.ColorMatrix();matrix.Matrix33=opacity;
   attr.SetColorMatrix(matrix);g.DrawImage(bmp,new Rectangle(x,y,bmp.Width,bmp.Height),0,0,bmp.Width,bmp.Height,GraphicsUnit.Pixel,attr);}}
 static void Face(Graphics g,Bitmap bmp,float start,float end,float depth1,float depth2){
  int w=bmp.Width,h=bmp.Height;
  if(end-start<1)return;
  var pts=new[]{new PointF(start,depth1*h),new PointF(end,depth2*h),new PointF(end,h-depth2*h),new PointF(start,h-depth1*h)};
  for(int x=0;x<w;x+=4){
   int dx=Math.Min(4,w-x);float t=(x+dx*.5f)/w, depth=(1-t)*depth1+t*depth2;
   float left=start+(end-start)*x/w,right=start+(end-start)*(x+dx)/w;
   g.DrawImage(bmp,new RectangleF(left,depth*h,right-left+.65f,h*(1-2*depth)),new RectangleF(x,0,dx,h),GraphicsUnit.Pixel);
  }
  using(var shade=new SolidBrush(Color.FromArgb((int)(95*(1-(end-start)/w)),0,0,0)))g.FillPolygon(shade,pts);}
 static void Transition(Graphics g,Bitmap a,Bitmap b,int effect,double time,int dir){
  int w=a.Width,h=a.Height;float t=(float)Math.Max(0,Math.Min(1,time));t=t*t*(3-2*t);
  if(t>=1||effect==0){g.DrawImageUnscaled(b,0,0);return;}
  if(t<=0){g.DrawImageUnscaled(a,0,0);return;}
  if(effect==1){Fade(g,a,1-t,0,(int)(-dir*t*h*.38));Fade(g,b,t,0,(int)(dir*(1-t)*h*.38));}
  else if(effect==2||effect==3){
   int x=effect==2?w*dir:0,y=effect==3?h*dir:0;
   int u=(int)Math.Round(x*t),v=(int)Math.Round(y*t);
   g.DrawImageUnscaled(a,-u,-v);g.DrawImageUnscaled(b,x-u,y-v);}
  else{
   float edge=w*(dir==1?1-t:t);float depth=(float)Math.Sin(Math.PI*t)*.19f;
   Face(g,dir==1?a:b,0,edge,depth,0);Face(g,dir==1?b:a,edge,w,0,depth);}
 }
 protected override void OnPaint(PaintEventArgs e){
  var g=e.Graphics;
  if(active<0){Txt(g,place==null&&LocalCards()?"Konum seçmek için tıkla":"PUSULA   •   Veri bekleniyor",8,0,225,34,stripText,13,true,true);return;}
  if(anim.Enabled&&outgoing!=null)Transition(g,outgoing,incoming,style,sw.Elapsed.TotalMilliseconds/speed,direction);
  else if(e.ClipRectangle.Top<D(31))Strip(g,active,caption,0);
  if(!Bar())return;
  double fraction=Remaining(elapsed.Elapsed.TotalSeconds,duration);
  using(var track=new SolidBrush(Mix(stripBg,stripText,19)))g.FillRectangle(track,9*scale,32*scale,225*scale,2*scale);
  using(var ink=new SolidBrush(StripInk(active)))g.FillRectangle(ink,9*scale,32*scale,(float)(225*scale*fraction),2*scale);}
 Color StripInk(int i){return Luma(stripBg)>149?(i==0&&urgent?Color.Maroon:Color.FromArgb(0,83,92)):(i==0&&urgent?Color.Orange:Color.FromArgb(128,245,212));}

 class Sheet:Form{public Sheet(){DoubleBuffered=true;}}
 bool started;
 void DrawPanel(){if(panel!=null)panel.Invalidate();}
 string Status(int j){
 int f=src[j];if(f<0)return j==6&&values[6]==null?"Pil bulunamadı":"Bu bilgisayar";
 string source=new[]{place!=null&&place.central?"Diyanet • "+place.city+" il merkezi":"Diyanet","Open-Meteo","Trunçgil • satış","Döviz.com • TL/L"}[f];
 if(testing&&f>0)return source+"   /   Örnek veri";if(fetching[f])return source+"   /   Yenileniyor…";
 if(stamp[f]==DateTime.MinValue)return source+"   /   "+(j==0&&days.ContainsKey(Now.Date)?"Kayıtlı takvim":"Veri yok");
 string date=stamp[f].ToString("dd.MM HH:mm",tr);
 if(f==3)date=data[3].Split('|')[1];
 if(f==2&&data[2].Split('|').Length>2&&data[2].Split('|')[2].Length>0)date=data[2].Split('|')[2];
 return source+"   /   "+(Stale(j)?"Kayıt • ":"")+date;}

 // Controls, drawn and hit-tested in the same design coordinates.
 class Zone{public Rectangle Rect;public Action Run;public string Name;}
 List<Zone> zones=new List<Zone>();
 int focus=-1;
 bool Over(int x,int y,int w,int h){return new Rectangle(x,y-lift,w,h).Contains(hover);}
 void Target(Graphics g,int x,int y,int w,int h,string name,Action runAction){
  if(runAction==null)return;
  if(focus==zones.Count)using(var p=new Pen(accent,2))g.DrawRectangle(p,Box(x+1,y+1,w-2,h-2));
  zones.Add(new Zone{Rect=new Rectangle(x,y-lift,w,h),Run=runAction,Name=name});}
 Color soft {get{return Mix(card,fg,7);}}
 Color tint {get{return Mix(card,accent,dark?14:10);}}
 // Layered optical surfaces. Only controls use the stronger lens and cursor reflection.
 GraphicsPath Lens(int x,int y,int w,int h,int radius){
  var r=Box(x,y,w,h);int d=Math.Max(1,Math.Min(D(radius*2),Math.Min(r.Width-1,r.Height-1)));
  var p=new GraphicsPath();
  p.AddArc(r.Left,r.Top,d,d,180,90);p.AddArc(r.Right-1-d,r.Top,d,d,270,90);
  p.AddArc(r.Right-1-d,r.Bottom-1-d,d,d,0,90);p.AddArc(r.Left,r.Bottom-1-d,d,d,90,90);p.CloseFigure();return p;
 }
 // Refract only Pusula's own artwork. No desktop or other window pixels are copied.
 Bitmap sky;
 bool night;
 int[] pixels;
 readonly Dictionary<string,Bitmap> lenses=new Dictionary<string,Bitmap>();
 int lift;
 float glintX=-100,glintY=-100,glint;
 Timer optics=new Timer();
 void ReleaseGlass(){
  foreach(var b in lenses.Values)b.Dispose();lenses.Clear();
  if(sky!=null)sky.Dispose();sky=null;pixels=null;
 }
 static Bitmap Raster(int w,int h,int[] data){
  var b=new Bitmap(w,h,System.Drawing.Imaging.PixelFormat.Format32bppArgb);
  var bits=b.LockBits(new Rectangle(0,0,w,h),System.Drawing.Imaging.ImageLockMode.WriteOnly,b.PixelFormat);
  try{Marshal.Copy(data,0,bits.Scan0,data.Length);}finally{b.UnlockBits(bits);}return b;
 }
 static int ByteVal(double d){return (int)Math.Max(0,Math.Min(255,d));}
 void PrepareGlass(){
  if(sky!=null&&night==dark)return;
  ReleaseGlass();night=dark;pixels=new int[448*664];
  for(int x=0;x<448;x++){
   double t=x/448.0;
   double crest=116+120*Math.Sin(t*3.8+1.7),fold=540-180*Math.Sin(t*3.3-1.3);
   for(int y=0;y<664;y++){
    double a=(y-crest)/107,b=(y-fold)/145;
    double light=(.26+.74*t)/(1+a*a),sea=(1-.8*t)/(1+b*b);
    double edge=.45/(1+48*a*a)+.36/(1+24*b*b);
    double grain=((x*71+y*17+x*y*29)%23-11)*.09;
    double r=dark?8+17*light+2*sea+20*edge:231-68*light-62*sea+42*edge;
    double g=dark?18+65*light+48*sea+42*edge:239-24*light-13*sea+40*edge;
    double bl=dark?29+89*light+43*sea+53*edge:247+6*light-17*sea+32*edge;
    pixels[y*448+x]=Color.FromArgb(ByteVal(r+grain),ByteVal(g+grain),ByteVal(bl+grain)).ToArgb();
   }
  }
  sky=Raster(448,664,pixels);
 }
 Bitmap Refract(int x,int y,int w,int h,int radius){
  string key=x+","+y+","+w+","+h+","+radius;
  Bitmap b;if(lenses.TryGetValue(key,out b))return b;
  if(lenses.Count>=96){foreach(var old in lenses.Values)old.Dispose();lenses.Clear();}
  int[] data=new int[w*h];double r=Math.Min(radius,Math.Min(w,h)*.5);
  for(int j=0;j<h;j++)for(int i=0;i<w;i++){
   double dx=i+.5-Math.Max(r,Math.Min(w-r,i+.5)),dy=j+.5-Math.Max(r,Math.Min(h-r,j+.5));
   double d=Math.Sqrt(dx*dx+dy*dy),depth=r-d;
   double k=Math.Max(0,1-depth/Math.Min(9,r));
   double bend=14*k*k/Math.Max(1,d);
   int u=Math.Max(0,Math.Min(447,x+i-(int)(dx*bend))),v=Math.Max(0,Math.Min(663,y+j-(int)(dy*bend)));
   data[j*w+i]=pixels[v*448+u];
  }
  return lenses[key]=Raster(w,h,data);
 }
 void Glow(Graphics g,Rectangle area,Color light){
  using(var path=new GraphicsPath()){
   path.AddEllipse(area);
   using(var brush=new PathGradientBrush(path)){
    brush.CenterColor=light;brush.SurroundColors=new[]{Color.FromArgb(0,light)};
    g.FillPath(brush,path);
   }
  }
 }
 void Glass(Graphics g,Color c,int x,int y,int w,int h,int radius,bool control=false,bool hot=false){
  if(SystemInformation.HighContrast){Fill(g,c,x,y,w,h,radius);return;}
  var rect=Box(x,y,w,h);
  bool solid=c==accent||c==Color.White||c.G>c.R+110;
  bool focused=hot||Over(x,y,w,h);
  int px=(int)glintX,py=(int)glintY+lift;
  bool lit=glint>.01&&px>x-75&&px<x+w+75&&py>y-54&&py<y+h+54;
  using(var p=Lens(x,y,w,h,radius)){
   if(!control||solid)using(var shadow=Lens(x,y+2,w,h,radius))
    using(var shade=new SolidBrush(Color.FromArgb(dark?28:12,Color.Black)))g.FillPath(shade,shadow);
   var state=g.Save();g.SetClip(p,CombineMode.Intersect);
   if(sky!=null&&!solid&&(!control||w>45))g.DrawImage(Refract(x,y-lift,w,h,radius),rect);
   int opacity=solid?240:control?(c==tint?185:dark?84:126):dark?147:158;
   using(var wash=new SolidBrush(Color.FromArgb(opacity,c)))g.FillPath(wash,p);
   using(var veil=new LinearGradientBrush(rect,Color.FromArgb(control?45:19,Color.White),Color.FromArgb(control?14:4,Color.White),65f))g.FillPath(veil,p);
   if(control&&w>25&&!solid){
    Glow(g,Box(x+3,y-5,w-6,12),Color.FromArgb(dark?64:122,Color.White));
    Glow(g,Box(x+w/4,y+h-5,w/2,10),Color.FromArgb(dark?38:100,Color.White));
   }
   if(lit){
    Glow(g,Box(px-76,py-49,152,98),Color.FromArgb((int)(glint*(control?65:23)),Color.White));
    if(control&&focused){
     int shine=Math.Max(x,Math.Min(x+w,px));
     Glow(g,Box(shine-35,y-4,70,12),Color.FromArgb((int)(glint*212),Color.White));
     Glow(g,Box(x+w-(shine-x)-43,y+h-10,86,18),Color.FromArgb((int)(glint*143),Color.LightCyan));
    }
   }
   g.Restore(state);
   using(var edge=new LinearGradientBrush(rect,Color.White,Color.Transparent,58f)){
    int a=control?212:110;
    edge.InterpolationColors=new ColorBlend{Positions=new[]{0f,.27f,.56f,.86f,1f},Colors=new[]{Color.FromArgb(a,Color.White),Color.FromArgb(dark?45:88,Color.White),Color.FromArgb(14,fg),Color.FromArgb(a/2,Color.White),Color.FromArgb(a,Color.White)}};
    using(var pen=new Pen(edge,Math.Max(1f,scale)))g.DrawPath(pen,p);
   }
   if(lit)using(var path=new GraphicsPath()){
    path.AddEllipse(Box(px-82,py-70,164,140));
    using(var b=new PathGradientBrush(path)){
     b.CenterColor=Color.FromArgb((int)(244*glint),Color.White);b.SurroundColors=new[]{Color.FromArgb(0,Color.White)};
     using(var pen=new Pen(b,1.65f*scale))g.DrawPath(pen,p);
    }
   }
  }
 }
 void Canvas(Graphics g){
  lift=0;
  if(SystemInformation.HighContrast){g.Clear(bg);return;}
  PrepareGlass();g.DrawImage(sky,Box(0,0,448,664));
  using(var p=Lens(0,0,448,664,26))
  using(var line=new Pen(Color.FromArgb(dark?80:150,Color.White)))g.DrawPath(line,p);
 }
 void FollowLight(){
  if(panel==null||!panel.Visible){optics.Stop();return;}
  bool inside=hover.X>=0&&hover.Y>=0;
  float goal=inside?1:0;
  if(inside){
   if(glint<.01){glintX=hover.X;glintY=hover.Y;}
   glintX+=(hover.X-glintX)*.38f;glintY+=(hover.Y-glintY)*.38f;
  }
  glint+=(goal-glint)*.3f;
  if(Math.Abs(glint-goal)<.012&&(!inside||Math.Abs(glintX-hover.X)+Math.Abs(glintY-hover.Y)<.65)){
   glint=goal;glintX=hover.X;glintY=hover.Y;optics.Stop();
  }
  DrawPanel();
 }
 void Compass(Graphics g,int x,int y,int size){
  Glass(g,card,x,y,size,size,size/2,true);
  var st=g.Save();g.TranslateTransform(D(x+size/2),D(y+size/2));g.ScaleTransform(scale*size/40f,scale*size/40f);
  using(var tick=new Pen(muted,1)){
   for(int i=0;i<24;i++){g.DrawLine(tick,0,-17,0,i%6==0?-13:-16);g.RotateTransform(15);}
  }
  g.RotateTransform(32);
  using(var n=new SolidBrush(accent))g.FillPolygon(n,new[]{new Point(0,-14),new Point(5,0),new Point(-5,0)});
  using(var s=new SolidBrush(fg))g.FillPolygon(s,new[]{new Point(0,14),new Point(5,0),new Point(-5,0)});
  using(var mid=new SolidBrush(card))g.FillEllipse(mid,-2,-2,4,4);
  g.Restore(st);
 }
 void Indicator(Graphics g,int i,int x,int y){
  Color icon=ColorTranslator.FromHtml((dark?"#FFDB88 #88D7FF #61E4C7 #FFD486 #FFA798 #A8C5FF #8EE5A1 #CDD5FF":"#925300 #0165AF #006F61 #865000 #AB4336 #3155A8 #1D733F #5542A6").Split(' ')[i]);
  if(SystemInformation.HighContrast)icon=fg;
  Fill(g,Color.FromArgb(30,icon),x,y,30,30,11);
  var st=g.Save();g.TranslateTransform(D(x+15),D(y+15));g.ScaleTransform(scale,scale);
  using(var p=new Pen(icon,1.55f)){
   p.StartCap=p.EndCap=LineCap.Round;p.LineJoin=LineJoin.Round;
   switch(i){
    case 0:g.DrawArc(p,-8,-8,16,16,13,244);g.DrawBezier(p,-2,-8,-5,0,1,5,8,2);break;
    case 1:g.DrawArc(p,-9,-2,8,8,90,180);g.DrawArc(p,-5,-7,11,11,180,180);g.DrawArc(p,2,-2,8,8,270,180);g.DrawLine(p,-5,6,6,6);break;
    case 2:g.DrawLines(p,new[]{new Point(-8,-3),new Point(7,-3),new Point(3,-7)});g.DrawLines(p,new[]{new Point(8,3),new Point(-7,3),new Point(-3,7)});break;
    case 3:g.DrawEllipse(p,-8,-8,16,16);g.DrawEllipse(p,-5,-5,10,10);break;
    case 4:g.DrawRectangle(p,-7,-8,10,16);g.DrawLine(p,-7,-1,3,-1);g.DrawLines(p,new[]{new Point(3,2),new Point(5,2),new Point(5,6),new Point(8,6),new Point(8,-4),new Point(5,-7)});break;
    case 5:g.DrawRectangle(p,-8,-7,16,12);g.DrawLine(p,0,5,0,8);g.DrawLine(p,-4,8,4,8);break;
    case 6:g.DrawRectangle(p,-9,-5,16,10);g.DrawLine(p,10,-2,10,2);g.DrawLine(p,-6,0,1,0);break;
    default:g.DrawEllipse(p,-8,-8,16,16);g.DrawLines(p,new[]{new Point(0,-5),Point.Empty,new Point(4,2)});break;
   }
  }g.Restore(st);
 }
 Point pressed=new Point(-1,-1);
 void ButtonAt(Graphics g,string label,int x,int y,int w,int h,Action op,bool primary=false,bool sel=false){
  bool hot=Over(x,y,w,h)&&op!=null;
  bool down=hot&&new Rectangle(x,y-lift,w,h).Contains(pressed);
  Color body=primary?accent:sel?tint:soft;
  if(hot&&!primary&&!sel)body=Mix(body,down?bg:fg,down?16:6);
  int inset=down?1:0;
  Glass(g,op==null?card:body,x+inset,y+inset,w-2*inset,h-2*inset,h/2,true,hot);
  Txt(g,label,x+2,y+inset,w-4,h,op==null?muted:primary?bg:sel?accent:fg,w<41?16:13,primary||sel,true);
  Target(g,x,y,w,h,label,op);
 }
 void Toggle(Graphics g,int x,int y,bool on){
  Glass(g,on?Color.FromArgb(15,174,106):Mix(card,fg,21),x-5,y-2,44,25,13,true,Over(x-5,y-2,44,25));
  int left=x+(on?16:-3);
  Fill(g,Color.FromArgb(45,Color.Black),left,y+2,21,21,11);
  Fill(g,Color.White,left,y,21,21,11);
 }

 void Row(Graphics g,int y,string label,string detail,bool on,Action op){
  Glass(g,Over(20,y,408,53)?soft:card,20,y,408,53,16);
  Txt(g,label,34,y+4,336,22,fg,13,true);Txt(g,detail,34,y+25,336,20,muted,11);
  Toggle(g,378,y+16,on);Target(g,20,y,408,53,label,op);}
 void Rule(Graphics g,int y){Fill(g,Color.FromArgb(24,fg),73,y,338,1,1);}
 bool docked;
 Point freePosition;
 // The strip follows the reserved taskbar edge, keeping the user's horizontal anchor.
 static Point BarPosition(Rectangle bounds,Rectangle work,Size size,int x){
  int bottom=bounds.Bottom-work.Bottom,top=work.Top-bounds.Top;
  int y=bottom>=size.Height?work.Bottom+(bottom-size.Height)/2:
   top>=size.Height?bounds.Top+(top-size.Height)/2:work.Bottom-size.Height-4;
  return ClampBox(new Point(x,y),size,new Rectangle(work.Left,bounds.Top,work.Width,bounds.Height));
 }
 Point DockPosition(){
  var screen=Screen.FromRectangle(Bounds);
  return BarPosition(screen.Bounds,screen.WorkingArea,Size,Left);
 }
 void ToggleDock(){
  drag=false;Capture=false;
  if(docked){docked=false;Location=Fit(freePosition);}
  else{freePosition=Location;docked=true;Location=DockPosition();}
  if(!testing)Sample();
  PlacePanel();Save();DrawPanel();
 }
 [DllImport("user32.dll")]static extern uint GetWindowThreadProcessId(IntPtr h,out uint pid);
 bool localMenu;
 static bool ShouldDismiss(bool modal,bool menu,bool own,bool minimized){
  return !modal&&!menu&&(!own||minimized);
 }
 void CheckFocus(Form sheet){
  if(sheet==null||sheet!=panel||sheet.IsDisposed||!sheet.Visible)return;
  IntPtr window=GetForegroundWindow();uint pid=0;
  if(window==IntPtr.Zero)return;
  GetWindowThreadProcessId(window,out pid);
  if(ShouldDismiss(choosing||!sheet.Enabled,localMenu,pid==processId,sheet.WindowState==FormWindowState.Minimized))
   sheet.Close();
 }
 readonly int processId=Process.GetCurrentProcess().Id;
 void CheckLater(Form sheet){
  if(!IsDisposed&&IsHandleCreated)BeginInvoke((Action)(()=>CheckFocus(sheet)));
 }
 void BringPanel(){
  if(choosing)return;
  if(inTray)ShowWidget();
  if(panel==null)Open(false);
  if(panel!=null){panel.WindowState=FormWindowState.Normal;panel.Activate();}
 }
 const string wakeName="Pusula.Panel.Show.v17";
 void LayoutTests(List<string> log){
  var size=new Size(246,34);
  var screen=new Rectangle(-1920,0,1920,1080);
  if(BarPosition(screen,new Rectangle(-1920,0,1920,1032),size,-15)!=new Point(-246,1039)||
     BarPosition(screen,new Rectangle(-1920,40,1920,1040),size,-1600)!=new Point(-1600,3)||
     BarPosition(screen,screen,size,-1920).Y!=1042)throw new Exception("bar geometry");
  var saved=Snapshot();var prior=Location;var pin=target;
  ToggleDock();var pinned=Snapshot();Restore(pinned);
  if(!docked||Location!=DockPosition())throw new Exception("dock persistence");
  ToggleDock();if(Location!=prior||target!=pin)throw new Exception("undock");
  Restore(saved.Take(18).ToArray());if(docked)throw new Exception("upgrade");
  if(!ShouldDismiss(false,false,false,false)||ShouldDismiss(true,false,false,false)||ShouldDismiss(false,true,false,false)||ShouldDismiss(false,false,true,false))throw new Exception("focus");
  Restore(saved);
  log.Add("Taskbar edges / secondary screen / restore / focus and menu guards OK");
 }

 void Navigation(Graphics g){
  Glass(g,card,20,601,408,54,27);
  string[] symbols={"\uE80F","\uE8A9","\uE790","\uE713","\uE896"};
  for(int i=0;i<5;i++){
   int n=i,x=24+80*i;bool selected=i==page;
   bool hot=Over(x,605,80,46);
   if(selected||hot)Glass(g,selected?tint:soft,x,605,80,46,23,true,hot);
   Color ink=selected?accent:fg;
   using(var f=new Font("Segoe MDL2 Assets",D(17),FontStyle.Regular,GraphicsUnit.Pixel))
   using(var b=new SolidBrush(ink))
   using(var format=new StringFormat{Alignment=StringAlignment.Center,LineAlignment=StringAlignment.Center})
    g.DrawString(symbols[i],f,b,Box(x,609,80,20),format);
   Txt(g,tabs[i],x,629,80,19,ink,11,selected,true);
   if(i==4&&upgrade!=null)Fill(g,accent,x+53,611,6,6,3);
   Target(g,x,605,80,46,tabs[i],()=>SetPage(n));
  }
 }
 void PanelPaint(Graphics g){
  zones.Clear();g.SmoothingMode=SmoothingMode.AntiAlias;g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
  Canvas(g);Compass(g,20,12,40);
  Txt(g,"Pusula",71,7,167,28,fg,21,true);
  Txt(g,inTray?"Tepside  ·  "+PlaceLabel():PlaceLabel(),72,33,178,20,muted,12);
  ButtonAt(g,"Konum",252,15,83,34,Choose);
  ButtonAt(g,inTray?"↑":"−",346,15,34,34,inTray?(Action)ShowWidget:ToTray);
  ButtonAt(g,"×",394,15,34,34,()=>{if(panel!=null)panel.Close();});
  var st=g.Save();lift=54;g.TranslateTransform(0,-D(lift));
  if(page==0)Summary(g);else if(page==1)Cards(g);else if(page==2)Appearance(g);else if(page==3)Options(g);else Updates(g);
  ButtonAt(g,"Değerlendir",20,607,126,34,Review);
  if(page==0){ButtonAt(g,"Kaynaklar",154,607,113,34,Sources);ButtonAt(g,"Yenile",275,607,153,34,RefreshNow,true);}
  else{Txt(g,VersionTag(CurrentBuild),150,607,131,34,muted,12,false,true);
   ButtonAt(g,"Bitti",292,607,136,34,()=>{if(panel!=null)panel.Close();},true);}
  g.Restore(st);lift=0;Navigation(g);
 }
 void Horizon(Graphics g){
  if(SystemInformation.HighContrast)return;
  var st=g.Save();using(var clip=Lens(21,125,406,124,22))g.SetClip(clip,CombineMode.Intersect);
  g.TranslateTransform(D(20),D(124));g.ScaleTransform(scale,scale);
  using(var sunset=new LinearGradientBrush(new Rectangle(0,0,408,125),Color.FromArgb(0,card),Color.FromArgb(176,dark?Color.FromArgb(83,144,181):Color.FromArgb(137,203,237)),0f))
   g.FillRectangle(sunset,0,0,408,125);
  Glow(g,new Rectangle(241,-26,204,159),Color.FromArgb(210,255,194,139));
  using(var disk=new SolidBrush(Color.FromArgb(248,255,246,220)))g.FillEllipse(disk,323,32,34,34);
  for(int k=0;k<3;k++)using(var m=new GraphicsPath()){
   int y=63+k*13;
   m.AddBezier(132,y+27,225,y+22,236,y-18+k*11,281,y-5);
   m.AddBezier(281,y-5,338,y+15,358,y-32+k*4,412,y-25);
   m.AddLine(412,y-25,412,128);m.AddLine(412,128,132,128);m.CloseFigure();
   using(var shade=new LinearGradientBrush(new Rectangle(130,0,286,130),Color.FromArgb(0,card),Color.FromArgb(180+k*32,dark?Color.FromArgb(20,51,81):Color.FromArgb(115,162,186)),0f))g.FillPath(shade,m);
  }
  using(var fog=new LinearGradientBrush(new Rectangle(0,44,408,85),Color.FromArgb(0,card),Color.FromArgb(244,card),90f))g.FillRectangle(fog,0,45,408,82);
  g.Restore(st);
 }
 void RightText(Graphics g,string label,int x,int y,int w,int h,Color ink,int size,bool bold){
  using(var f=new Font("Segoe UI Semibold",D(size),FontStyle.Regular,GraphicsUnit.Pixel))
  using(var b=new SolidBrush(ink))
  using(var fmt=new StringFormat{Alignment=StringAlignment.Far,LineAlignment=StringAlignment.Center,FormatFlags=StringFormatFlags.NoWrap,Trimming=StringTrimming.EllipsisCharacter})
   g.DrawString(label,f,b,Box(x,y,w,h),fmt);
 }
 void Summary(Graphics g){
  bool local=LocalCards()&&place==null;
  bool prayer=place!=null&&seconds[0]>0;
  Glass(g,Mix(card,accent,6),20,124,408,126,22);
  if(prayer){
  Horizon(g);
  string[] parts=(values[0]??"Bekleniyor").Split(new[]{"   "},StringSplitOptions.None);
  Txt(g,"Sıradaki vakit   ·   "+Now.ToString("d MMMM dddd",tr),36,130,299,22,muted,12);
  Txt(g,parts[0],35,149,144,35,fg,23,true);
  if(parts.Length>1)Txt(g,parts[1],181,154,153,29,fg,14,true);
  Txt(g,Status(0),36,182,270,18,muted,11);
  if(seconds[0]>0&&days.ContainsKey(Now.Date))for(int i=0;i<6;i++){
   bool next=values[0]!=null&&values[0].StartsWith(names[i]+" ");
   int x=30+65*i;if(next)Glass(g,tint,x,203,62,41,15,true);
   Txt(g,names[i],x,205,62,17,next?accent:muted,11,false,true);
   Txt(g,days[Now.Date][i],x,221,62,22,next?accent:fg,13,true,true);}
  }else{
   Txt(g,active>=0?"ŞİMDİ  /  "+titles[active].ToUpper(tr):"PUSULA",36,134,250,19,accent,11,true);
   Txt(g,Now.ToString("d MMMM dddd",tr),245,134,165,19,muted,12,false,true);
   Txt(g,active>=0?caption:local?"Konum isteğe bağlı":seconds.All(x=>x==0)?"Tüm kartlar kapalı":"Veri bekleniyor",35,155,377,38,fg,22,true);
   if(local){
    Txt(g,"Yerel kartları görmek için",36,199,236,19,muted,12);
    Txt(g,"ilçe seç veya konuma izin ver.",36,217,239,19,muted,12);
    ButtonAt(g,"Konum seç",285,201,126,34,Choose,true);
   }else{
    Txt(g,seconds.Count(v=>v>0)+" kart açık  ·  "+(locked?"Kilitli":"Serbest"),36,201,235,34,muted,13);
    ButtonAt(g,"Kartları yönet",269,201,142,34,()=>SetPage(1),true);
   }
  }
  Glass(g,card,20,260,408,336,18);
  for(int k=1;k<8;k++){int i=k,y=260+(i-1)*48;
   if(i>1)Rule(g,y);if(active==i)Fill(g,tint,22,y+1,404,46);else if(Over(22,y+1,404,46))Fill(g,soft,22,y+1,404,46);
   Indicator(g,i,33,y+9);
   Txt(g,titles[i],74,y+4,118,22,fg,14,true);
   RightText(g,seconds[i]==0?"Kapalı":Missing(i)?"Konum seç  ›":values[i]??"—",195,y+4,216,25,active==i?accent:fg,14,true);
   Txt(g,seconds[i]==0?"Kartlar sekmesinden açabilirsin.":Missing(i)?"İl ve ilçe seçilene kadar beklemede":Status(i),74,y+24,337,19,muted,11);
   Target(g,22,y+1,404,46,titles[i],()=>{if(seconds[i]>0&&Missing(i)){Choose();return;}if(Ready(i)){overridePriority=true;SelectCard(i,1,Now);Invalidate();}else SetPage(1);});}
 }
 void Cards(Graphics g){
  Txt(g,"Kart akışı",20,124,147,32,fg,19,true);
  ButtonAt(g,"Tümünü aç",200,124,104,32,()=>AllCards(true));
  ButtonAt(g,"Tümünü kapat",312,124,116,32,()=>AllCards(false));
  int count=seconds.Count(v=>v>0);
  Txt(g,count==0?"Kutu gizli. Bildirim alanındaki pusuladan geri açabilirsin.":count==1?"Tek kart sabit kalır. Süre çubuğu otomatik gizlendi.":count+" kart açık  •  Her kartın süresini 2–60 sn arasında ayarla.",20,161,410,23,muted,12);
  Glass(g,card,20,193,408,400,18);
  for(int k=0;k<8;k++){int i=k,y=193+i*50;bool on=seconds[i]>0;
   if(i>0)Rule(g,y);
   if(Over(24,y,190,49))Fill(g,soft,24,y+3,190,44);
   Indicator(g,i,32,y+10);bool wait=on&&Missing(i);
   Txt(g,i==4?"Akaryakıt":titles[i],74,y+(wait?4:0),136,wait?23:50,on?fg:muted,14,true);
   if(wait)Txt(g,"Konum bekliyor",74,y+26,136,17,muted,11);
   Target(g,24,y+1,190,48,titles[i],()=>SetCard(i,seconds[i]==0));
   if(on){
    ButtonAt(g,"−",218,y+10,33,30,()=>Adjust(i,-1));
    Txt(g,seconds[i]+" sn",252,y+10,68,30,fg,13,true,true);
    ButtonAt(g,"+",321,y+10,33,30,()=>Adjust(i,1));}
   else Txt(g,"Kapalı",218,y,136,50,muted,12,false,true);
   Toggle(g,378,y+15,on);Target(g,364,y+2,60,46,titles[i],()=>SetCard(i,!on));}
 }
 void Options(Graphics g){
  Txt(g,"Davranış",20,118,390,35,fg,18,true);
  Row(g,157,"Öncelikli kartlar","Ezanda son 10 dk, yüksek yağış olasılığı ve düşük pil",auto,()=>{auto=!auto;overridePriority=false;});
  Row(g,215,"Fare tekerleği","Göstergenin üzerinde önceki veya sonraki karta geç.",scrollCards,()=>{scrollCards=!scrollCards;wheelDelta=0;});
  Row(g,273,"Tam ekranda gizle","Tam ekran uygulamalarda kutuyu geçici olarak gizle.",hideFull,()=>hideFull=!hideFull);
  Row(g,331,"Windows ile başlat","Oturum açıldığında son görünümle devam et.",started,Startup);
  Txt(g,"Ekrandaki yer",20,392,250,29,fg,17,true);
  Glass(g,card,20,425,408,117,18);
  Txt(g,docked?"Çubuğa sabitlendi":locked?"Konum kilitli":"Serbest konum",34,432,226,23,fg,14,true);
  Txt(g,target.HasValue?"Dönüş noktası   "+target.Value.X+" × "+target.Value.Y:"Dönüş noktası kaydedilmedi",34,455,236,20,muted,12);
  ButtonAt(g,docked?"Sabit":locked?"Kilidi aç":"Kilitle",302,440,113,33,docked?null:(Action)ToggleLock,!docked);
  ButtonAt(g,target.HasValue?"Noktayı değiştir":"Burayı kaydet",33,491,181,36,Remember);
  ButtonAt(g,"Belirlenen yere git",223,491,192,36,target.HasValue?(Action)Go:null);

  ButtonAt(g,docked?"Çubuktan ayır":"Görev çubuğuna sabitle",20,552,241,40,ToggleDock,false,docked);
  ButtonAt(g,"Konumu sıfırla",269,552,159,40,()=>{Home();PlacePanel();Sample();});}
 void Appearance(Graphics g){
  Glass(g,card,20,123,408,90,18);
  Txt(g,"ÖNİZLEME",32,129,130,21,accent,11,true);
  Txt(g,"Örnek veriler",304,129,110,21,muted,11,false,true);
  var area=Box(101,160,246,34);var st=g.Save();g.SetClip(area);g.TranslateTransform(area.X,area.Y);
  using(var a=StripImage(7,"12:32:15   1 Oca Cum"))using(var b=StripImage(5,"CPU %24    RAM %52")){
   if(preview.IsRunning)Transition(g,a,b,motion?style:0,preview.Elapsed.TotalMilliseconds/speed,1);
   else g.DrawImageUnscaled(b,0,0);}
  g.Restore(st);
  Txt(g,"Geçiş efekti",20,219,240,32,fg,16,true);
  ButtonAt(g,"Tekrar oynat",308,221,120,28,Play,false,true);
  for(int k=0;k<5;k++){int i=k;ButtonAt(g,effects[i],20+82*i,257,i==4?80:78,35,()=>{motion=i!=0;if(i!=0)style=i;EndMotion();Play();},false,(motion?style:0)==i);}
  DrawSlider(g,1,304,"Geçiş süresi",speed+" ms",(speed-150)/550f);
  DrawSlider(g,2,368,"Gösterge opaklığı","%"+alpha,(alpha-40)/60f);
  Txt(g,"Panel teması",20,438,136,34,fg,14,true);
  for(int k=0;k<3;k++){int i=k;ButtonAt(g,new[]{"Windows","Koyu","Açık"}[i],158+91*i,438,88,34,()=>{mode=i;Theme();Sample();},false,mode==i);}
  Row(g,482,"Zemin rengine uyum","Kutunun çevresinden renk al ve yazı kontrastını ayarla.",adapt,()=>{adapt=!adapt;Sample();});
  Row(g,541,"Süre çubuğu","Sadece otomatik geçiş yapılabildiğinde göster.",showBar,()=>showBar=!showBar);}
 void DrawSlider(Graphics g,int kind,int y,string name,string value,float t){
  Glass(g,card,20,y,408,59,16);
  Txt(g,name,34,y+5,273,23,fg,13,true);Txt(g,value,337,y+5,80,23,accent,13,true,true);
  int w=(int)Math.Round(370*t);
  Fill(g,soft,39,y+39,370,5,3);if(w>0)Fill(g,accent,39,y+39,w,5,3);
  Glass(g,Color.White,25+w,y+32,29,19,10,true);
  Target(g,27,y+26,394,32,name,()=>{if(kind==1)speed=speed>=700?150:speed+10;else alpha=alpha>=100?40:alpha+1;});}
 void SetSlider(int x){
  double t=Math.Max(0,Math.Min(1,(x-39)/370.0));
  if(slider==1)speed=150+(int)Math.Round(55*t)*10;
  else if(slider==2){alpha=40+(int)Math.Round(t*60);if(Opacity>0)Opacity=alpha/100.0;}
  DrawPanel();}
 void Play(){preview.Restart();previewTimer.Start();DrawPanel();}
 Timer previewTimer=new Timer();
 void Adjust(int i,int dx){seconds[i]=Math.Min(60,Math.Max(2,seconds[i]+dx));if(i==active){duration=seconds[i];elapsed.Restart();until=Now.AddSeconds(duration);}}
 void SetPage(int i){page=i;focus=-1;preview.Reset();previewTimer.Stop();if(i==2)Play();DrawPanel();}
 void RefreshNow(){for(int i=0;i<4;i++)if(Enumerable.Range(0,8).Any(j=>seconds[j]>0&&src[j]==i))RefreshFeed(i);}
 void Startup(){
  try{using(var key=Registry.CurrentUser.CreateSubKey(run)){if(started)key.DeleteValue("Pusula",false);else key.SetValue("Pusula","\""+Application.ExecutablePath+"\"");started=!started;}}
  catch{MessageBox.Show("Başlangıç ayarı kaydedilemedi.");}}
 void InvokeZone(Zone zone){
  if(zone==null)return;
  zone.Run();if(IsDisposed)return;Save();Tick();if(panel!=null)panel.Refresh();}
 void ClickPanel(int x,int y){InvokeZone(zones.FirstOrDefault(z=>z.Rect.Contains(x,y)));}

 void Sources(){
 var m=new ContextMenuStrip();
 string[] labels={"Diyanet","Open-Meteo","Trunçgil Finans","Döviz.com"};
 for(int i=0;i<4;i++){var address=i==1?"https://open-meteo.com/":links[i];m.Items.Add(labels[i],null,(o,e)=>{try{Process.Start(address);}catch{}});}
 localMenu=true;m.Closed+=(o,e)=>{localMenu=false;m.Dispose();CheckLater(panel);};m.Show(Cursor.Position);}

 void Open(bool options){
  if(panel!=null){if(options&&page!=1)SetPage(1);else panel.Close();return;}
  SetPage(options?1:0);hover=new Point(-1,-1);
  panel=new Sheet{Text="PUSULA 1.8.0",FormBorderStyle=FormBorderStyle.None,StartPosition=FormStartPosition.Manual,ShowInTaskbar=false,Icon=this.Icon,TopMost=true,BackColor=bg,KeyPreview=true};
  panel.ClientSize=new Size(D(448),D(664));PlacePanel();
  using(var path=new System.Drawing.Drawing2D.GraphicsPath()){
   int w=panel.Width,h=panel.Height,r=D(52);
   path.AddArc(0,0,r,r,180,90);path.AddArc(w-r,0,r,r,270,90);path.AddArc(w-r,h-r,r,r,0,90);path.AddArc(0,h-r,r,r,90,90);path.CloseFigure();panel.Region=new Region(path);}
  panel.Paint+=(o,e)=>PanelPaint(e.Graphics);
  panel.MouseDown+=(o,e)=>{
   if(e.Button!=MouseButtons.Left)return;
   pressed=new Point((int)(e.X/scale),(int)(e.Y/scale));DrawPanel();
   if(page!=2)return;
   int y=(int)(e.Y/scale)+54,x=(int)(e.X/scale);
   if(x<25||x>425)return;
   slider=y>=330&&y<360?1:y>=394&&y<425?2:0;
   if(slider!=0){panel.Capture=true;SetSlider(x);}};
  panel.MouseMove+=(o,e)=>{
   hover=new Point((int)(e.X/scale),(int)(e.Y/scale));
   if(!SystemInformation.HighContrast)optics.Start();
   if(slider>0)SetSlider(hover.X);
   panel.Cursor=zones.Any(z=>z.Rect.Contains(hover))?Cursors.Hand:Cursors.Default;if(!optics.Enabled)DrawPanel();};
  panel.MouseLeave+=(o,e)=>{hover=new Point(-1,-1);optics.Start();DrawPanel();};
  panel.MouseUp+=(o,e)=>{
   if(e.Button!=MouseButtons.Left)return;
   Point start=pressed;pressed=new Point(-1,-1);DrawPanel();
   if(slider!=0){SetSlider((int)(e.X/scale));if(slider==1)Play();slider=0;panel.Capture=false;Save();return;}
   var end=new Point((int)(e.X/scale),(int)(e.Y/scale));InvokeZone(zones.FirstOrDefault(z=>z.Rect.Contains(start)&&z.Rect.Contains(end)));};
  panel.KeyDown+=(o,e)=>{
   if(e.Control&&e.KeyCode==Keys.M){e.SuppressKeyPress=true;ToTray();return;}
   if(e.KeyCode==Keys.Escape){panel.Close();return;}
   if(zones.Count==0)return;
   if(e.KeyCode==Keys.Tab){focus=focus<0?(e.Shift?zones.Count-1:0):(focus+(e.Shift?-1:1)+zones.Count)%zones.Count;DrawPanel();e.SuppressKeyPress=true;}
   if((e.KeyCode==Keys.Enter||e.KeyCode==Keys.Space)&&focus>=0&&focus<zones.Count){e.SuppressKeyPress=true;InvokeZone(zones[focus]);}
   if(e.KeyCode==Keys.Left||e.KeyCode==Keys.Right)SetPage((page+(e.KeyCode==Keys.Left?4:1))%5);};
  Form sheet=panel;
  sheet.Deactivate+=(o,e)=>CheckLater(sheet);
  sheet.Resize+=(o,e)=>{if(sheet.WindowState==FormWindowState.Minimized)CheckLater(sheet);};
  sheet.FormClosed+=(o,e)=>{optics.Stop();glint=0;ReleaseGlass();previewTimer.Stop();preview.Reset();slider=0;pressed=new Point(-1,-1);panel=null;Save();};
  sheet.Show(this);sheet.Activate();}

 void Home(){docked=false;var s=Screen.PrimaryScreen;int h=s.Bounds.Bottom-s.WorkingArea.Bottom;
 Location=new Point(s.Bounds.Left+Math.Min(190,s.Bounds.Width/7),h>=Height?s.WorkingArea.Bottom+(h-Height)/2:s.WorkingArea.Bottom-Height-4);}
 bool locked,motion=true,hideFull=true;
 Point? target;
 int[] durations={12,5,5,5,5,4,4,3};
 void PlacePanel(){
 if(panel==null)return;
 var s=Screen.FromRectangle(Bounds).WorkingArea;
 int py=Top-panel.Height-7;
 if(py<s.Top&&Bottom+panel.Height+7<=s.Bottom)py=Bottom+7;
 int px=Math.Max(s.Left,Math.Min(Left,s.Right-panel.Width));
 if(py<s.Top){if(Right+panel.Width+7<=s.Right)px=Right+7;else if(Left-panel.Width-7>=s.Left)px=Left-panel.Width-7;}
 panel.Location=new Point(px,Math.Max(s.Top,Math.Min(py,s.Bottom-panel.Height)));}
 void SetCard(int i,bool on){
 if(seconds[i]>0)durations[i]=seconds[i];seconds[i]=on?durations[i]:0;until=DateTime.MinValue;
 if(!on)EndMotion();}
 void AllCards(bool on){for(int i=0;i<8;i++)SetCard(i,on);Save();Tick();}
 void ToggleLock(){if(docked){ToggleDock();return;}drag=false;locked=!locked;Save();DrawPanel();Invalidate();}
 void Remember(){target=Location;Save();DrawPanel();}
 void Go(){if(!target.HasValue)return;docked=false;drag=false;Location=Fit(target.Value);Sample();PlacePanel();Save();DrawPanel();}
 DateTime displayCheck;
 static Point ClampBox(Point pt,Size size,Rectangle s){
 return new Point(Math.Max(s.Left,Math.Min(s.Right-size.Width,pt.X)),Math.Max(s.Top,Math.Min(s.Bottom-size.Height,pt.Y)));}
 Point Fit(Point pt){return ClampBox(pt,Size,Screen.FromRectangle(new Rectangle(pt,Size)).Bounds);}
 void MoveBox(Point p){if(!locked&&drag){Location=p;if(adapt&&!testing&&colorDelay.ElapsedMilliseconds>85){Sample();colorDelay.Restart();}DrawPanel();}}
 void FinishDrag(Point cursor){
 if(!drag)return;drag=false;Capture=false;
 if(Math.Abs(cursor.X-origin.X)+Math.Abs(cursor.Y-origin.Y)>3){
 Point wanted=new Point(initial.X+cursor.X-origin.X,initial.Y+cursor.Y-origin.Y);
 Location=ClampBox(wanted,Size,Screen.FromPoint(cursor).Bounds);Sample();Save();PlacePanel();}
 else Location=initial;}
 void MoveToScreen(Screen dest){
 if(locked)return;
 var from=Screen.FromRectangle(Bounds).Bounds;var to=dest.Bounds;
 double x=(Left-from.Left)/(double)Math.Max(1,from.Width-Width);
 double y=(Top-from.Top)/(double)Math.Max(1,from.Height-Height);
 Location=ClampBox(new Point(to.Left+(int)Math.Round(x*(to.Width-Width)),to.Top+(int)Math.Round(y*(to.Height-Height))),Size,to);Sample();
 Save();PlacePanel();DrawPanel();}
 string[] Snapshot(){return new[]{Left+"",Top+"",mode+"",auto+"",string.Join(",",seconds),locked+"",target.HasValue?target.Value.X+","+target.Value.Y:"",string.Join(",",durations),motion+"",hideFull+"",style+"",speed+"",alpha+"",adapt+"",showBar+"",scrollCards+"","False",inTray+"",docked+"",freePosition.X+"",freePosition.Y+""};}
 void Save(){if(testing)return;try{PersistSettings();}catch{}}
 void Restore(string[] p){
 Location=Fit(new Point(int.Parse(p[0]),int.Parse(p[1])));
 mode=Math.Max(0,Math.Min(2,int.Parse(p[2])));auto=bool.Parse(p[3]);
 var v=p[4].Split(',').Select(x=>int.Parse(x)).ToArray();if(v.Length==8&&v.All(x=>x==0||x>=2&&x<=60))seconds=v;
 if(p.Length<8)return;
 locked=bool.Parse(p[5]);target=null;
 if(p[6]!=""){var xy=p[6].Split(',');target=new Point(int.Parse(xy[0]),int.Parse(xy[1]));}
 var times=p[7].Split(',').Select(x=>int.Parse(x)).ToArray();
 if(times.Length==8&&times.All(x=>x>=2&&x<=60))durations=times;
 if(p.Length>=10){motion=bool.Parse(p[8]);hideFull=bool.Parse(p[9]);}
 if(p.Length>=16){style=Math.Min(4,Math.Max(1,int.Parse(p[10])));speed=Math.Min(700,Math.Max(150,int.Parse(p[11])));alpha=Math.Min(100,Math.Max(40,int.Parse(p[12])));adapt=bool.Parse(p[13]);showBar=bool.Parse(p[14]);scrollCards=bool.Parse(p[15]);}
 // Keep slot 16 reserved so previous layouts and tray state stay intact.
 inTray=p.Length>=18&&bool.Parse(p[17]);
 docked=p.Length>=21&&bool.Parse(p[18]);
 if(docked){freePosition=new Point(int.Parse(p[19]),int.Parse(p[20]));Location=DockPosition();}}

 public Vakit(bool test){
 testing=test;simulation=test;
 if(!test)try{Directory.CreateDirectory(dir);}catch{dir=AppDomain.CurrentDomain.BaseDirectory;}
 if(test){SwitchPlace(places.Single(p=>p.key=="konya-karatay"));Read(seed);}else LoadPlace();
 FormBorderStyle=FormBorderStyle.None;ShowInTaskbar=false;TopMost=true;DoubleBuffered=true;StartPosition=FormStartPosition.Manual;
 using(var g=CreateGraphics())scale=Math.Min(g.DpiX/96f,Screen.AllScreens.Min(m=>m.WorkingArea.Height)/676f);
 Size=new Size(D(246),D(34));Home();
 if(!test)try{Restore(File.ReadAllLines(dir+"ayar.ini"));}catch{try{Restore(File.ReadAllLines(dir+"ayar.ini.bak"));}catch{}}
 try{started=String.Equals(Convert.ToString(Registry.GetValue(@"HKEY_CURRENT_USER\"+run,"Pusula",null)).Trim('"'),Application.ExecutablePath,StringComparison.OrdinalIgnoreCase);}catch{}
 if(!started&&!test&&!Environment.GetCommandLineArgs().Contains("--updated"))inTray=false;
 if(inTray)Opacity=0;
 progress.Interval=20;progress.Tick+=(o,e)=>Frame();
 Theme();Palette(bg);anim.Interval=16;anim.Tick+=(o,e)=>{if(sw.ElapsedMilliseconds>=speed)EndMotion();Invalidate();};
 optics.Interval=16;optics.Tick+=(o,e)=>FollowLight();
 previewTimer.Interval=16;previewTimer.Tick+=(o,e)=>{if(preview.ElapsedMilliseconds>=speed){previewTimer.Stop();preview.Reset();}if(panel!=null)panel.Invalidate(Box(20,68,408,92));};
  if(!test){
 Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath)??SystemIcons.Application;
 var tray=new NotifyIcon{Text="PUSULA 1.8.0 • Türkiye",Icon=this.Icon,Visible=true};
 var ctx=new ContextMenuStrip();
 var visibility=ctx.Items.Add("Tepsiye gizle",null,(o,e)=>{if(inTray)ShowWidget();else ToTray();});
 ctx.Items.Add("Şimdi yenile",null,(o,e)=>{if(inTray)ShowWidget();RefreshNow();});
 ctx.Items.Add(new ToolStripSeparator());ctx.Items.Add("Konum seç",null,(o,e)=>Choose());ctx.Items.Add("Özet",null,(o,e)=>Open(false));ctx.Items.Add("Ayarlar",null,(o,e)=>Open(true));ctx.Items.Add("Tümünü aç",null,(o,e)=>AllCards(true));ctx.Items.Add("Tümünü kapat",null,(o,e)=>AllCards(false));
 ctx.Items.Add(new ToolStripSeparator());
 var dockItem=ctx.Items.Add("Görev çubuğuna sabitle",null,(o,e)=>ToggleDock());
 var toggle=ctx.Items.Add("Kilitle",null,(o,e)=>ToggleLock());
 var savePoint=ctx.Items.Add("Burayı kaydet",null,(o,e)=>Remember());
 var jump=ctx.Items.Add("Belirlenen yere git",null,(o,e)=>Go());
 ctx.Items.Add("Konumu sıfırla",null,(o,e)=>{Home();PlacePanel();Save();});
 ctx.Items.Add(new ToolStripSeparator());
 var ma=(ToolStripMenuItem)ctx.Items.Add("Geçiş animasyonu",null,(o,e)=>{motion=!motion;EndMotion();Save();});
 var hf=(ToolStripMenuItem)ctx.Items.Add("Tam ekranda gizle",null,(o,e)=>{hideFull=!hideFull;Save();});
 var move=new ToolStripMenuItem("Ekrana taşı");ctx.Items.Add(move);
 ctx.Opening+=(o,e)=>{visibility.Text=inTray?"Göstergeyi aç":"Tepsiye gizle";move.DropDownItems.Clear();move.Enabled=!locked&&!docked;
 int screenIndex=0;
 foreach(var mon in Screen.AllScreens){
 var dest=mon;var bounds=dest.Bounds;
 string label="Ekran "+(++screenIndex)+"   "+bounds.Width+" × "+bounds.Height+(dest.Primary?"   (Ana)":"");
 var option=new ToolStripMenuItem(label);option.Checked=Screen.FromRectangle(Bounds).DeviceName==dest.DeviceName;
 option.Click+=(sender,args)=>MoveToScreen(dest);move.DropDownItems.Add(option);}
 ma.Checked=motion;hf.Checked=hideFull;dockItem.Text=docked?"Çubuktan ayır":"Görev çubuğuna sabitle";toggle.Enabled=!docked;toggle.Text=locked?"Kilidi aç":"Kilitle";savePoint.Text=target.HasValue?"Noktayı değiştir":"Burayı kaydet";jump.Enabled=target.HasValue;};
 notice=tray;
 ctx.Items.Add("Güncellemeler",null,(o,e)=>UpdatePage());
 ctx.Items.Add("Bizi değerlendir",null,(o,e)=>Review());
 ctx.Items.Add(new ToolStripSeparator());ctx.Items.Add("Tamamen çık",null,(o,e)=>ExitApp());
 tray.ContextMenuStrip=ctx;tray.MouseClick+=(o,e)=>{if(e.Button==MouseButtons.Left)TrayClick();};
 FormClosed+=(o,e)=>{if(panel!=null)panel.Close();timer.Stop();EndMotion();progress.Stop();optics.Dispose();ReleaseGlass();previewTimer.Stop();tray.Visible=false;tray.Dispose();ctx.Dispose();};}
 Cursor=Cursors.Hand;
 MouseDown+=(o,e)=>{origin=Cursor.Position;initial=Location;drag=!docked&&!locked&&e.Button==MouseButtons.Left;if(drag)Capture=true;};
 MouseMove+=(o,e)=>{if(drag&&Math.Abs(Cursor.Position.X-origin.X)+Math.Abs(Cursor.Position.Y-origin.Y)>3)MoveBox(new Point(initial.X+Cursor.Position.X-origin.X,initial.Y+Cursor.Position.Y-origin.Y));};
 MouseUp+=(o,e)=>{Point cursor=Cursor.Position;FinishDrag(cursor);if(e.Button==MouseButtons.Right||Math.Abs(cursor.X-origin.X)+Math.Abs(cursor.Y-origin.Y)<=3){if(e.Button==MouseButtons.Left&&active<0&&place==null&&LocalCards())Choose();else Open(e.Button==MouseButtons.Right);}};
 MouseCaptureChanged+=(o,e)=>{if(drag&&!Capture)FinishDrag(Cursor.Position);};
 Shown+=(o,e)=>{Tick();timer.Interval=1000;timer.Tick+=(x,y)=>Tick();timer.Start();};}


 // Only district centres and the selected district key are used by data providers.
 sealed class Place {
  public string city,town,id,key,lat,lon,area;
  public bool central;
  public double y,x;
  public string Label {get{return city+" / "+town;}}
  public string Prayer {get{return "https://namazvakitleri.diyanet.gov.tr/tr-TR/"+id+"/namaz-vakitleri";}}
  public string Weather {get{return "https://api.open-meteo.com/v1/forecast?latitude="+lat+"&longitude="+lon+"&current=temperature_2m,weather_code&hourly=precipitation_probability&forecast_days=2&timezone=Europe%2FIstanbul";}}
  public string Fuel {get{return "https://www.doviz.com/akaryakit-fiyatlari/"+area+"/"+Slug(town);}}
  public Place(string line){
   var a=line.Split('|');city=a[0];town=a[1];lat=a[2];lon=a[3];id=a[4];central=a[5]=="1";
   x=double.Parse(lon,CultureInfo.InvariantCulture);y=double.Parse(lat,CultureInfo.InvariantCulture);
   area=Slug(city);key=area+"-"+Slug(town);
   if(area=="istanbul")area+=("adalar atasehir beykoz cekmekoy kadikoy kartal maltepe pendik sancaktepe sultanbeyli sile tuzla umraniye uskudar".Split(' ').Contains(Slug(town))?"-anadolu":"-avrupa");
  }
 }
 static string Slug(string name){
  return Regex.Replace(name.ToLower(tr).Normalize(System.Text.NormalizationForm.FormD).Replace("ı","i"),@"\p{Mn}","").Replace(" ","-");}
 static Place[] Catalog(){
  using(var stream=typeof(Vakit).Assembly.GetManifestResourceStream("ilceler.txt"))
  using(var reader=new StreamReader(stream))return reader.ReadToEnd().Split(new[]{'\r','\n'},StringSplitOptions.RemoveEmptyEntries).Select(l=>new Place(l)).ToArray();}
 Place[] places=Catalog();
 Place place;
 bool locate,locating,choosing,unverified;
 int revision,requestNo;
 DateTime nextFix;

 static double Distance(Place p,double y,double x){
  double dx=(p.x-x)*Math.Cos(y*Math.PI/180)*111.32,dy=(p.y-y)*111.32;
  return Math.Sqrt(dx*dx+dy*dy);}
 Place Nearest(double y,double x,double accuracy){
  if(!(accuracy>=0&&accuracy<=15000&&y>=35.7&&y<=42.2&&x>=25.5&&x<=45))return null;
  var best=places.OrderBy(p=>Distance(p,y,x)).First();
  return Distance(best,y,x)<=45?best:null;}
 string CachePath(int i){return dir+(i==2?"2":place.key+"-"+place.id+"-"+i)+".cache";}
 void SwitchPlace(Place selected){
  if(place==selected)return;
  revision++;place=selected;days.Clear();rain=false;urgent=false;active=-1;EndMotion();caption="";
  links[0]=selected==null?"https://namazvakitleri.diyanet.gov.tr/":selected.Prayer;
  links[1]=selected==null?"https://open-meteo.com/":selected.Weather;
  links[3]=selected==null?"https://www.doviz.com/akaryakit-fiyatlari":selected.Fuel;
  foreach(int i in new[]{0,1,3}){
   values[i==3?4:i]=null;data[i]=null;stamp[i]=due[i]=DateTime.MinValue;fetching[i]=failed[i]=false;
   if(!testing&&selected!=null)LoadFeed(i);}
  Invalidate();DrawPanel();}
 void LoadFeed(int i){
  try{
   var lines=File.ReadAllText(CachePath(i)).Split(new[]{'\n'},2);
   var dt=new DateTime(long.Parse(lines[0]));if(dt>Now)return;
   Apply(i,lines[1]);stamp[i]=dt;Schedule(i);
   if(i==0&&!days.ContainsKey(Now.Date))due[i]=DateTime.MinValue;
  }catch{}}
 void SavePlace(){
  if(testing)return;
  string file=dir+"bolge.txt",temp=file+"."+Guid.NewGuid().ToString("N");
  try{File.WriteAllLines(temp,new[]{place==null?"":place.key,locate.ToString()});
   if(File.Exists(file))File.Replace(temp,file,file+".bak");else File.Move(temp,file);}
  catch{MessageBox.Show("Konum seçimi bu oturumda geçerli. Kayıt klasörüne yazılamadı.");}finally{RemoveTemp(temp);}}
 void LoadPlace(){
  foreach(string file in new[]{"bolge.txt","bolge.txt.bak"})try{
   var a=File.ReadAllLines(dir+file);var saved=places.FirstOrDefault(p=>p.key==a[0]);
   if(saved==null)continue;locate=bool.Parse(a[1]);unverified=locate;SwitchPlace(saved);break;
  }catch{}
  LoadFeed(2);}
 Place WindowsFix(){
  try{
   using(var watcher=new GeoCoordinateWatcher(GeoPositionAccuracy.Default)){
    if(!watcher.TryStart(false,TimeSpan.FromSeconds(10)))return null;
    for(int i=0;i<40;i++){
     var pos=watcher.Position;
     if(pos!=null&&!pos.Location.IsUnknown&&Math.Abs((DateTimeOffset.UtcNow-pos.Timestamp).TotalMinutes)<30)
      return Nearest(pos.Location.Latitude,pos.Location.Longitude,pos.Location.HorizontalAccuracy);
     if(watcher.Permission==GeoPositionPermission.Denied)break;
     System.Threading.Thread.Sleep(200);
    }
   }
  }catch{}
  return null;}
 async void Locate(){
  if(testing||!locate||locating||choosing)return;
  locating=true;int token=++requestNo;nextFix=Now.AddMinutes(15);
  var found=await Task.Run(()=>WindowsFix());
  if(IsDisposed||token!=requestNo)return;locating=false;
  if(choosing||!locate||!LocalCards())return;
  unverified=found==null;
  if(found!=null&&place!=found){SwitchPlace(found);SavePlace();}
  
  DrawPanel();}
 string PlaceLabel(){
  return (place==null?seconds.Count(x=>x>0)+" kart açık  ·  "+(locked?"Kilitli":"Serbest"):place.Label)+(locating?" · Aranıyor":!locate?"":unverified?" · Son kayıt":" · Yaklaşık");}
 void Choose(){
  if(choosing)return;
  choosing=true;requestNo++;locating=false;
  if(panel!=null)panel.Close();
  using(var f=new Form()){f.ShowInTaskbar=false;
   f.Text="PUSULA 1.8.0  •  Konum";f.TopMost=true;f.StartPosition=FormStartPosition.CenterParent;
   f.FormBorderStyle=FormBorderStyle.FixedDialog;f.MaximizeBox=false;f.MinimizeBox=false;
   f.Font=new Font("Segoe UI",10);f.BackColor=bg;f.ForeColor=fg;f.ClientSize=new Size(D(456),D(428));
   var title=new Label{Text="İl ve ilçe seçimi",Bounds=Box(22,19,405,34),Font=new Font("Segoe UI",14,FontStyle.Bold),ForeColor=accent};
   var info=new Label{Text="Otomatik mod, Windows konumunu yaklaşık 15 dakikada bir kontrol eder. En yakın ilçe merkezini önerir. Sınıra yakınsan elle seç. Cihaz koordinatın kaydedilmez. Hava servisine ilçe merkezinin koordinatları gönderilir.",Bounds=Box(22,56,410,102)};
   var detect=new Button{Text="Windows ile konumumu bul",Bounds=Box(22,158,410,38),ForeColor=bg,BackColor=accent,FlatStyle=FlatStyle.Flat};
   var cities=new ComboBox{Bounds=Box(22,223,197,30),DropDownStyle=ComboBoxStyle.DropDownList};
   var towns=new ComboBox{Bounds=Box(231,223,201,30),DropDownStyle=ComboBoxStyle.DropDownList};
   var track=new CheckBox{Text="Otomatik konum değişimini takip et",Bounds=Box(22,261,412,30),Checked=locate};
   var status=new Label{Bounds=Box(22,296,412,67),ForeColor=muted};
   var save=new Button{Text="Uygula",Bounds=Box(236,372,196,36),ForeColor=bg,BackColor=accent,FlatStyle=FlatStyle.Flat,DialogResult=DialogResult.OK};
   var cancel=new Button{Text="Vazgeç",Bounds=Box(22,372,195,36),ForeColor=fg,BackColor=card,FlatStyle=FlatStyle.Flat,DialogResult=DialogResult.Cancel};
   f.Controls.AddRange(new Control[]{title,info,detect,cities,towns,track,status,save,cancel,new Label{Text="İl",Bounds=Box(22,200,195,22)},new Label{Text="İlçe",Bounds=Box(231,200,195,22)}});
   f.AcceptButton=save;f.CancelButton=cancel;
   bool filling=true;Place candidate=null;
   Action show=()=>{candidate=places.FirstOrDefault(p=>p.city==cities.Text&&p.town==towns.Text);save.Enabled=candidate!=null;
    status.Text=candidate==null?"İl ve ilçe seçin veya Windows ile konumunuzu bulun.":candidate.Label+"\n"+(candidate.central?"İlçeye ait ayrı kayıt yok. İl merkezi takvimi kullanılacak.":"Diyanet takvimi • "+candidate.id);};
   cities.SelectedIndexChanged+=(o,e)=>{towns.Items.Clear();towns.Items.AddRange(places.Where(p=>p.city==cities.Text).Select(p=>p.town).OrderBy(x=>x,StringComparer.Create(tr,true)).ToArray());if(!filling)track.Checked=false;show();};
   towns.SelectedIndexChanged+=(o,e)=>{if(!filling)track.Checked=false;show();};
   cities.Items.AddRange(places.Select(p=>p.city).Distinct().OrderBy(x=>x,StringComparer.Create(tr,true)).ToArray());
   if(place!=null){cities.SelectedItem=place.city;towns.SelectedItem=place.town;}
   filling=false;show();
   if(unverified)status.Text="Konum doğrulanamadı. Windows konum iznini kontrol et veya elle seç.";
   detect.Click+=async(o,e)=>{
    detect.Enabled=cities.Enabled=towns.Enabled=track.Enabled=save.Enabled=false;status.Text="Windows konumu aranıyor…";
    var found=testing?null:await Task.Run(()=>WindowsFix());
    if(f.IsDisposed||!f.Visible)return;
    detect.Enabled=cities.Enabled=towns.Enabled=track.Enabled=true;
    if(found==null){track.Checked=false;save.Enabled=candidate!=null;status.Text="Konum alınamadı. Windows konum iznini kontrol et veya elle seç.";return;}
    filling=true;cities.SelectedItem=found.city;towns.SelectedItem=found.town;track.Checked=true;filling=false;show();
    status.Text="Yaklaşık • "+status.Text;};
   string failure=null;
   if(testing)f.Shown+=(sender,args)=>{
    try{
     detect.PerformClick();
     if(track.Checked||!status.Text.Contains("alınamadı"))throw new Exception("denied");
     cities.SelectedItem="İstanbul";towns.SelectedItem="Kadıköy";
     if(candidate==null||candidate.key!="istanbul-kadikoy"||!save.Enabled)throw new Exception("manual");
     track.Checked=true;cities.SelectedItem="Konya";
     if(track.Checked||save.Enabled)throw new Exception("change city");
     towns.SelectedItem="Karatay";
     if(!save.Enabled||candidate.key!="konya-karatay")throw new Exception("town");
     using(var bmp=new Bitmap(f.Width,f.Height)){f.DrawToBitmap(bmp,new Rectangle(0,0,f.Width,f.Height));bmp.Save("test-location.png");}
     f.DialogResult=DialogResult.OK;
    }catch(Exception ex){failure=ex.ToString();f.DialogResult=DialogResult.Cancel;}
   };
   if(f.ShowDialog(this)==DialogResult.OK&&candidate!=null){
    locate=track.Checked;unverified=false;nextFix=Now;SwitchPlace(candidate);SavePlace();}
   if(failure!=null)throw new Exception(failure);
  }
  choosing=false;Tick();}

 void Probe(){
  simulation=false;
  var results=new List<string>();
  foreach(var k in new[]{"konya-karatay","istanbul-kadikoy","izmir-konak","bolu-merkez"}){
   SwitchPlace(places.Single(p=>p.key==k));
   foreach(var i in new[]{0,1,3}){
    try{string html=Get(links[i]);string raw=Extract(i,html);Apply(i,raw);results.Add(k+" feed "+i+" OK "+(i==0?days.Count+" days":""));}
    catch(Exception ex){results.Add(k+" feed "+i+" unavailable "+ex.GetType().Name+" "+ex.Message);}
   }
  }
  try{var verified=Latest(true);results.Add("GitHub releases OK"+(verified==null?"":" / EXE + SHA256 OK "+VersionTag(verified.build)));}catch(Exception ex){results.Add("GitHub unavailable "+ex.Message);}
  File.WriteAllLines("probe.txt",results);}
 
 void RenderPage(int index,string name){
  page=index;preview.Reset();using(var bmp=new Bitmap(448,664,System.Drawing.Imaging.PixelFormat.Format24bppRgb))using(var g=Graphics.FromImage(bmp)){
   g.Clear(bg);PanelPaint(g);
   foreach(var z in zones)if(!new Rectangle(0,0,448,664).Contains(z.Rect))throw new Exception("outside "+z.Name);
   if(name!=null)bmp.Save(name+".png");}}
 void Press(int index,int x,int y){y-=54;RenderPage(index,null);if(!zones.Any(z=>z.Rect.Contains(x,y)))throw new Exception("button "+index+"/"+x+"/"+y);ClickPanel(x,y);}
 void ExperienceTests(){
  var state=Snapshot();auto=false;urgent=false;active=0;alpha=100;AllCards(false);SetCard(0,true);Tick();
  if(Bar()||active!=0)throw new Exception("solo");
  ScrollBy(120);if(active!=0)throw new Exception("wheel single");
  SetCard(1,true);Tick();active=0;
  if(!Bar())throw new Exception("two");
  ScrollBy(-60);if(active!=0)throw new Exception("partial wheel");
  ScrollBy(-60);if(active!=1)throw new Exception("wheel next");
  OnMouseWheel(new MouseEventArgs(MouseButtons.None,0,10,10,120));if(active!=0)throw new Exception("wheel reverse");
  auto=true;urgent=true;overridePriority=false;if(Bar())throw new Exception("urgent");
  ScrollBy(-120);if(active!=1||!overridePriority)throw new Exception("manual override");
  EndMotion();using(var a=StripImage(0,"A"))using(var b=StripImage(1,"B"))
  using(var bitmap=new Bitmap(246,34))using(var g=Graphics.FromImage(bitmap)){
   for(int i=0;i<5;i++)foreach(int d in new[]{-1,1})foreach(double t in new[]{0,.04,.36,.5,.77,.99,1})Transition(g,a,b,i,t,d);}
  Press(2,388,274);if(style!=4||!motion)throw new Exception("cube");
  slider=2;SetSlider(39);if(alpha!=40)throw new Exception("opacity min");
  SetSlider(409);if(alpha!=100)throw new Exception("opacity max");slider=0;
  Press(2,62,274);if(motion)throw new Exception("no motion");
  Press(2,139,274);if(style!=1||!motion)throw new Exception("soft");
  Press(2,150,566);if(showBar)throw new Exception("bar switch");
  var saved=Snapshot();showBar=true;Restore(saved);if(showBar)throw new Exception("persist appearance");
  Restore(state);overridePriority=false;previewTimer.Stop();preview.Reset();Theme();Tick();}

 void Test(){
 if(places.Length!=973||places.Select(p=>p.city).Distinct().Count()!=81||places.Select(p=>p.key).Distinct().Count()!=973)throw new Exception("catalog");
 foreach(var p in places){
  if(!Regex.IsMatch(p.key,"^[a-z0-9-]+$")||!Regex.IsMatch(p.id,"^[0-9]+$")||!p.Weather.Contains(p.lat)||!p.Prayer.Contains(p.id)||!p.Fuel.EndsWith("/"+Slug(p.town))||Nearest(p.y,p.x,100)!=p)throw new Exception("district "+p.key);
 }
 if(Nearest(51,12,2)!=null||Nearest(37.8,32.5,90000)!=null)throw new Exception("accuracy");
 if(!places.Single(p=>p.key=="istanbul-kadikoy").Fuel.Contains("istanbul-anadolu")||!places.Single(p=>p.key=="istanbul-besiktas").Fuel.Contains("istanbul-avrupa"))throw new Exception("istanbul");
 var original=place;var oldCache=CachePath(0);int previous=revision;values[4]="old";values[1]="old";
 SwitchPlace(places.Single(p=>p.key=="ankara-cankaya"));
 if(days.Count!=0||values[4]!=null||values[1]!=null||revision==previous||CachePath(0)==oldCache||!place.central)throw new Exception("isolation");
 SwitchPlace(original);Read(seed);
 if(!links[0].Contains("17872")||!links[3].EndsWith("konya/karatay"))throw new Exception("karatay");
 if(Remaining(0,5)!=1||Remaining(2.5,5)!=0.5||Remaining(5.1,5)!=0||Remaining(0.02,5)>=1)throw new Exception("progress");
 if(ClampBox(new Point(-140,99),new Size(246,34),new Rectangle(-1920,0,1920,1080))!=new Point(-246,99)||ClampBox(new Point(1900,-200),new Size(246,34),new Rectangle(1920,-100,1280,720))!=new Point(1920,-100))throw new Exception("display");
 var log=new List<string>();string b;
 DateTime n=new DateTime(2027,1,1,12,50,0);
 if(Next(n,out b)!="Öğle 12:58"||!urgent)throw new Exception("priority");
 if(Next(n.AddMinutes(8),out b)!="İkindi 15:27"||urgent)throw new Exception("transition");
 if(Next(n.AddHours(8),out b)!="İmsak 06:32")throw new Exception("tomorrow");
 if(!Parse("<tr><td>01 Ocak 2027 Cuma</td> 23 Recep 1448 06:32 07:59 12:58 15:27 17:48 19:10</tr>").Contains("12:58"))throw new Exception("parse");
 Apply(1,Extract(1,@"{""current"":{""temperature_2m"":-2,""weather_code"":71}}"));
 Apply(2,Extract(2,@"{""USD"":{""Selling"":12.34},""EUR"":{""Selling"":23.45},""GRA"":{""Selling"":1234.56}}"));
 Apply(3,Extract(3,"<tr><td>Petrol Ofisi</td><td>₺12,10</td><td>₺34,50</td><td>₺30,20</td><td>01.01.2027</td></tr>"));
 if(!values[4].Contains("34,50")||!values[3].Contains("1.234,56")||!values[1].Contains("Karlı"))throw new Exception("feed");
 scale=1;mode=1;Theme();SystemInfo();System.Threading.Thread.Sleep(220);Tick();
 log.AddRange(values);if(values[5]==null)throw new Exception("CPU");
 Palette(bg);RenderPage(0,"test-panel");
 hover=new Point(310,568);glint=1;glintX=310;glintY=568;RenderPage(0,"test-reflection");
 using(var normal=new Bitmap("test-panel.png"))using(var lit=new Bitmap("test-reflection.png")){
  int changed=0;
  for(int yy=554;yy<587;yy+=2)for(int xx=278;xx<425;xx+=2)if(normal.GetPixel(xx,yy)!=lit.GetPixel(xx,yy))changed++;
  if(changed<80||normal.GetPixel(37,219)!=lit.GetPixel(37,219))throw new Exception("reflection bounds");
 }
 hover=new Point(-1,-1);glint=0;
 for(int tab=0;tab<5;tab++){ClickPanel(64+80*tab,628);if(page!=tab)throw new Exception("navigation");RenderPage(page,null);}
 RenderPage(1,"test-settings");RenderPage(2,"test-appearance");RenderPage(3,"test-options");
 mode=2;Theme();RenderPage(2,"test-light");mode=1;Theme();ExperienceTests();
 log.Add("5 effects / 70 frames / single card / wheel / opacity / persistence OK");
 Press(1,334,215);if(seconds[0]!=13)throw new Exception("settings");
 auto=false;active=0;until=DateTime.MinValue;Tick();if(active!=1)throw new Exception("rotate");
 var a1=new Point(10,10);var a2=new Point(120,120);Location=a1;Press(3,78,510);
 if(target!=a1)throw new Exception("save point");
 drag=true;MoveBox(a2);Press(3,337,450);drag=true;MoveBox(a1);
 if(!locked||Location!=a2||target!=a1)throw new Exception("lock current");
 Press(3,288,510);if(Location!=a1||!locked)throw new Exception("return");
 Press(3,337,450);drag=true;MoveBox(a2);drag=false;Press(3,78,510);Location=a1;
 Press(3,337,450);Press(1,355,140);
 if(seconds.Any(x=>x>0)||active!=-1||Opacity!=0)throw new Exception("all off");
 var state=Snapshot();locked=false;target=null;Location=a2;AllCards(true);Restore(state);Tick();
 if(!locked||target!=a2||Location!=a1||active!=-1)throw new Exception("persist");
 Press(1,234,140);if(seconds.Any(x=>x==0)||seconds[0]!=13||Opacity==0)throw new Exception("all on");
 for(int i=0;i<8;i++)Press(1,55,215+50*i);
 if(seconds.Any(x=>x>0)||active!=-1)throw new Exception("last card");
 Press(1,55,215);if(active!=0||seconds[0]!=13)throw new Exception("individual restore");
 AllCards(true);Go();if(Location!=a2)throw new Exception("new target");
 Choose();log.Add("Location dialog / simulated permission denial / manual city switch OK");
 log.Add("81 provinces, 973 locations, routing, isolation, accuracy OK");log.Add("lock / go / change / restore / all / individual OK");

 LayoutTests(log);UpdateTest(log);
 var keep=Snapshot();SwitchPlace(null);locate=false;Tick();
 if(Ready(0)||Ready(1)||Ready(4)||!Ready(7)||active<0||NeedsLocation(active))throw new Exception("optional location");
 RenderPage(0,"test-welcome");RenderPage(1,"test-cards");
 ToTray();Tick();if(Opacity!=0||!inTray)throw new Exception("tray");
 var hidden=Snapshot();inTray=false;Restore(hidden);if(!inTray)throw new Exception("tray persistence");
 TrayClick();if(inTray||Opacity==0||!seconds.SequenceEqual(keep[4].Split(',').Select(x=>int.Parse(x))))throw new Exception("tray resume");
 AllCards(false);SetCard(0,true);Tick();if(active!=-1||Bar())throw new Exception("location placeholder");
 Restore(keep.Take(17).ToArray());if(inTray)throw new Exception("legacy settings");
 log.Add("Optional location, tray resume, v1.6.0 settings OK");
 File.WriteAllLines("results.txt",log.Concat(new[]{"PASS"}));}
 [STAThread]static void Main(string[] args){
 SetProcessDPIAware();Application.EnableVisualStyles();ServicePointManager.SecurityProtocol=SecurityProtocolType.Tls12;
 if(args.Length==1&&args[0]=="verify-release"){
  try{var release=ParseRelease(Manifest(),new Version(0,0,0,0));ValidateBuild(Application.ExecutablePath,release);}
  catch{Environment.ExitCode=1;}return;
 }
 if(args.Length>0&&args[0]=="probe"){new Vakit(true).Probe();return;}
 if(args.Length>0&&args[0]=="test"){try{new Vakit(true).Test();}catch(Exception ex){File.WriteAllText("results.txt",ex.ToString());}return;}
 if(args.Length>0&&args[0]=="--apply"){ApplyUpgrade(args);return;}
 bool fresh;using(var mutex=new System.Threading.Mutex(true,"PusulaKonya1",out fresh)){if(fresh){
  using(var wake=new System.Threading.EventWaitHandle(false,System.Threading.EventResetMode.AutoReset,wakeName)){
  var app=new Vakit(false);
  app.timer.Tick+=(sender,e)=>{if(wake.WaitOne(0))app.BringPanel();};
  if(args.Length==2&&(args[0]=="--updated"||args[0]=="--restored")&&ValidId(args[1]))
   app.Shown+=(sender,e)=>{ConfirmStart(args[1]);app.updateInfo=args[0]=="--updated"?"Güncelleme tamamlandı":"Önceki sürüme dönüldü";app.UpdatePage();};
  Application.Run(app);}
 }else try{WakeExisting();}catch{MessageBox.Show("PUSULA zaten açık. Bildirim alanından eski sürümü kapatıp yeni sürümü yeniden aç.","PUSULA 1.8.0");}}}}