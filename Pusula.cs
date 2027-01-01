using System;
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
[assembly: System.Reflection.AssemblyVersion("1.4.0.0")]
[assembly: System.Reflection.AssemblyProduct("PUSULA")]
class Vakit:Form {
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
 if(Opacity==0||active<0||!motion)return;
 if(elapsed.Elapsed.TotalSeconds>=duration){Tick();return;}
 Invalidate(Box(0,31,246,3));}
 
 Timer anim=new Timer();
 Stopwatch sw=new Stopwatch();
 string prior="",caption="";
 int prev;
 float scale;
 Form panel;
 Color bg,card,fg,muted,accent;
 JavaScriptSerializer json=new JavaScriptSerializer();
 static string Clean(string s){return Regex.Replace(WebUtility.HtmlDecode(Regex.Replace(s,"<[^>]*>"," ")) ,@"\s+"," ").Trim();}
 static string Get(string address){
 var req=(HttpWebRequest)WebRequest.Create(address);req.Timeout=10000;req.ReadWriteTimeout=10000;req.UserAgent="Mozilla/5.0 (Windows NT 10.0; Win64; x64) Pusula/1.4";req.AutomaticDecompression=DecompressionMethods.GZip;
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
 bool Ready(int i){return seconds[i]>0&&values[i]!=null;}
 void Tick(){
 var n=Now;
 if(n>=themeTime){Theme();themeTime=n.AddSeconds(20);}
 if(seconds[5]>0||seconds[6]>0)SystemInfo();string b;string a=Next(n,out b);
 values[0]=place==null?"Konum seç":a+"   "+b;
 if(locate&&!choosing&&!locating&&n>=nextFix)Locate();values[7]=n.ToString("HH:mm:ss    d MMM ddd",tr);
 for(int j=0;j<4;j++)if(n>=due[j]&&Enumerable.Range(0,8).Any(x=>src[x]==j&&seconds[x]>0))RefreshFeed(j);
 int pick=active;
 if(auto&&urgent&&Ready(0))pick=0;
 else if(active<0||!Ready(active)||n>=until||elapsed.Elapsed.TotalSeconds>=duration){
 pick=-1;
 for(int j=1;j<=8;j++){int i=(active+j)%8;if(Ready(i)){pick=i;break;}}
 
 }
 if(pick<0){active=-1;anim.Stop();caption="";}
 else if(active!=pick||until<=n||elapsed.Elapsed.TotalSeconds>=duration){
 if(motion&&active>=0&&pick!=active&&Ready(active)){prior=caption;prev=active;sw.Restart();anim.Start();}
 active=pick;
 duration=seconds[pick]+(!auto?0:pick==1&&rain&&!Stale(1)||pick==6&&low?6:0);
 elapsed.Restart();until=n.AddSeconds(duration);}
 if(active>=0)caption=values[active];Invalidate();DrawPanel();
 if(!drag&&Now>=displayCheck){displayCheck=Now.AddSeconds(3);Point here=Fit(Location);if(here!=Location){Location=here;PlacePanel();}}
 Rectangle r;var s=Screen.FromRectangle(Bounds).Bounds;
 IntPtr win=GetForegroundWindow();
 bool full=win!=IntPtr.Zero&&win!=GetShellWindow()&&GetWindowRect(win,out r)&&r.X<=s.Left&&r.Y<=s.Top&&r.Width>=s.Right&&r.Height>=s.Bottom;
 if(!drag){if(seconds.All(x=>x==0)||(hideFull&&full&&panel==null)){if(Opacity!=0)Opacity=0;}else{if(Opacity!=1)Opacity=1;if(!testing&&!choosing&&panel==null)SetWindowPos(Handle,new IntPtr(-1),0,0,0,0,19);}}}
 [DllImport("user32.dll")]static extern IntPtr GetShellWindow();

 int D(float x){return (int)Math.Round(x*scale);}
 Rectangle Box(int x,int y,int w,int h){return new Rectangle(D(x),D(y),D(w),D(h));}
 void Theme(){
 try{dark=mode==1||mode==0&&(int)Registry.GetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize","SystemUsesLightTheme",0)==0;}catch{dark=mode!=2;}
 bg=ColorTranslator.FromHtml(dark?"#101C29":"#EAF1F6");card=ColorTranslator.FromHtml(dark?"#1C2D40":"#FFFFFF");fg=dark?Color.White:Color.FromArgb(18,39,55);muted=ColorTranslator.FromHtml(dark?"#A9BDCE":"#486276");accent=ColorTranslator.FromHtml(dark?"#65E7C3":"#006A55");BackColor=bg;if(panel!=null)panel.BackColor=bg;}
 Color Ink(int i){return i==0&&urgent||i==6&&low? (dark?Color.Orange:Color.DarkRed):i==1||i==2?(dark?Color.LightSkyBlue:Color.RoyalBlue):i==3?(dark?Color.Gold:Color.SaddleBrown):accent;}
 void Txt(Graphics g,string t,int x,int y,int w,int h,Color color,int size=13,bool bold=false,bool center=false){
 using(var font=new Font(t.Length==1&&t!="×"?"Segoe UI Symbol":"Segoe UI",D(size),bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel))
 TextRenderer.DrawText(g,t,font,Box(x,y,w,h),color,TextFormatFlags.VerticalCenter|TextFormatFlags.NoPadding|TextFormatFlags.SingleLine|TextFormatFlags.EndEllipsis|(center?TextFormatFlags.HorizontalCenter:TextFormatFlags.Left));}
 void Fill(Graphics g,Color c,int x,int y,int w,int h,int radius=9){
 var rect=Box(x,y,w,h);int d=Math.Min(Math.Min(rect.Height,rect.Width),D(radius*2));if(d<1)return;
 using(var brush=new SolidBrush(c))using(var p=new System.Drawing.Drawing2D.GraphicsPath()){
 p.AddArc(rect.Left,rect.Top,d,d,180,90);p.AddArc(rect.Right-d,rect.Top,d,d,270,90);p.AddArc(rect.Right-d,rect.Bottom-d,d,d,0,90);p.AddArc(rect.Left,rect.Bottom-d,d,d,90,90);p.CloseFigure();g.FillPath(brush,p);}}
 void Strip(Graphics g,int i,string t,int y){
 Txt(g,glyph[i],4,y,28,34,Ink(i),19,false,true);
 if(i==4)t="PO   "+t;
 if(i==0&&t.StartsWith("İmsak")&&Now.Hour>16)t="Yarın "+t;
 if(i==3)t="Gram   "+t;
 if(i==1&&place!=null)t=(place.town=="Merkez"?place.city:place.town)+"  "+t;
 if(i==0&&place!=null&&place.central)t="İl • "+t;
 if(unverified&&(i==0||i==1||i==4))t="~ "+t;
 Txt(g,t,36,y,190,34,fg,t.Length>24?11:13,true);
 Txt(g,Stale(i)?"•":locked?"▪":"›",226,y,15,34,Stale(i)?Color.DarkOrange:muted,17,true,true);}
 protected override void OnPaint(PaintEventArgs e){
 if(active<0){Txt(e.Graphics,"PUSULA   •   Veri bekleniyor",8,0,225,34,muted,13,true,true);return;}var g=e.Graphics;g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
 int shift=anim.Enabled?(int)(34*Math.Pow(Math.Max(0,1-sw.ElapsedMilliseconds/270.0),3)):0;
 if(shift>0)Strip(g,prev,prior,shift-34);
 Strip(g,active,caption,shift);
 double fraction=Remaining(elapsed.Elapsed.TotalSeconds,duration);
 using(var track=new SolidBrush(card))g.FillRectangle(track,9*scale,32*scale,225*scale,2*scale);
 using(var ink=new SolidBrush(Ink(active)))g.FillRectangle(ink,9*scale,32*scale,(float)(225*scale*fraction),2*scale);}
 class Sheet:Form{public Sheet(){DoubleBuffered=true;}}
 bool settings,started;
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
 void PanelPaint(Graphics g){
 g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
 Fill(g,card,14,10,106,34);Txt(g,"Konum  ›",14,10,106,34,accent,13,true,true);
 Fill(g,card,127,10,137,34);Txt(g,"★  Bizi değerlendir",127,10,137,34,accent,12,true,true);
 Txt(g,settings?"Özet":"Ayarlar",270,10,80,34,accent,13,true,true);
 Txt(g,"×",352,8,34,35,fg,21,false,true);
 if(!settings){
 Fill(g,card,14,52,364,118);
 if(seconds[0]==0){Txt(g,"Namaz vakti kapalı",26,70,330,38,muted,16,true);}else{Txt(g,values[0]??"Takvim",26,58,336,34,Ink(0),18,true);
 Txt(g,Status(0),26,92,335,18,muted,11);
 if(days.ContainsKey(Now.Date))for(int i=0;i<6;i++){
 bool next=values[0]!=null&&values[0].StartsWith(names[i]+" ");
 Txt(g,names[i],18+59*i,115,59,18,muted,11,false,true);
 Txt(g,days[Now.Date][i],18+59*i,133,59,24,next?accent:fg,14,true,true);}
 }for(int i=1;i<=7;i++){int y=178+(i-1)*47;
 Fill(g,card,14,y,364,43);Txt(g,glyph[i],19,y,32,43,Ink(i),17,false,true);
 Txt(g,titles[i],55,y,104,25,fg,12,true);
 Txt(g,seconds[i]==0?"Kapalı":values[i]??"—",162,y,210,25,fg,13,true);
 Txt(g,seconds[i]==0?"":Status(i),55,y+21,317,19,muted,11);}
 }else{
 Txt(g,"Kartlar",18,48,110,31,fg,17,true);Fill(g,card,146,48,108,31);Fill(g,card,260,48,118,31);Txt(g,"Tümünü aç",146,48,108,31,accent,12,true,true);Txt(g,"Tümünü kapat",260,48,118,31,fg,12,true,true);
 Txt(g,seconds.Any(x=>x>0)?"Kartı açmak veya kapatmak için adına tıkla.":"Kutu gizli. Bildirim alanındaki pusuladan da açabilirsin.",18,81,360,20,muted,12);
 for(int i=0;i<8;i++){int y=110+i*42;
 Fill(g,card,14,y,364,38);Txt(g,seconds[i]>0?"●":"○",22,y,24,38,seconds[i]>0?accent:muted,16,false,true);
 Txt(g,i==1?"Hava durumu":i==4?"Akaryakıt":titles[i],52,y,154,38,fg,14,true);
 if(seconds[i]>0){Txt(g,"−",222,y,40,38,accent,20,true,true);Txt(g,seconds[i]+" sn",264,y,64,38,fg,13,true,true);Txt(g,"+",332,y,40,38,accent,18,true,true);}
 else Txt(g,"Kapalı",264,y,64,38,muted,12,false,true);}
 Txt(g,"Tema     "+new[]{"Windows","Koyu","Açık"}[mode]+"   ›",20,450,180,30,accent,13,true);
 Txt(g,auto?"Öncelik açık":"Öncelik kapalı",218,450,152,30,accent,13,true,true);
 Txt(g,(started?"●   ":"○   ")+"Windows açıldığında çalıştır",20,482,350,30,fg,13,true);}
 Fill(g,card,14,517,364,99);
 Txt(g,PlaceLabel(),24,521,218,24,fg,12,true);
 Txt(g,(locked?"Kilitli":"Serbest")+(target.HasValue?"   •   Hedef "+target.Value.X+" × "+target.Value.Y:"   •   Kayıtlı nokta yok"),26,547,218,21,muted,12);
 Fill(g,bg,246,530,120,30);Txt(g,locked?"Kilidi aç":"Kilitle",246,530,120,30,accent,13,true,true);
 Fill(g,bg,24,575,163,31);Fill(g,bg,194,575,172,31);
 Txt(g,target.HasValue?"Noktayı değiştir":"Burayı kaydet",24,575,163,31,accent,12,true,true);
 Txt(g,"Belirlenen yere git",194,575,172,31,target.HasValue?accent:muted,12,true,true);
 Fill(g,card,14,626,172,36);Fill(g,card,192,626,106,36);Fill(g,card,304,626,74,36);
 Txt(g,settings?"Konumu sıfırla":"Şimdi yenile",14,626,172,36,accent,13,true,true);
 Txt(g,settings?"Bitti":"Kaynaklar",192,626,106,36,fg,12,true,true);
 Txt(g,"Çıkış",304,626,74,36,muted,12,true,true);}
 void Sources(){
 var m=new ContextMenuStrip();
 string[] labels={"Diyanet","Open-Meteo","Trunçgil Finans","Döviz.com"};
 for(int i=0;i<4;i++){var address=i==1?"https://open-meteo.com/":links[i];m.Items.Add(labels[i],null,(o,e)=>{try{Process.Start(address);}catch{}});}
 m.Closed+=(o,e)=>m.Dispose();m.Show(Cursor.Position);}
 void ClickPanel(int x,int y){
 if(y<46){if(x>=14&&x<120){Choose();return;}if(x>=127&&x<264&&y>=10&&y<44){Review();return;}if(x>350){panel.Close();return;}if(x>=265)settings=!settings;}
 else if(y>=530&&y<560&&x>=246&&x<366){ToggleLock();}
 else if(y>=575&&y<606){if(x>=24&&x<187)Remember();else if(x>=194&&x<366)Go();}
 else if(y>=626&&y<=662){
 if(x>=304){Close();return;}
 if(x<186){if(settings){Home();PlacePanel();}else for(int i=0;i<4;i++)if(Enumerable.Range(0,8).Any(j=>seconds[j]>0&&src[j]==i))RefreshFeed(i);}
 else if(settings)settings=false;else Sources();}
 else if(settings){
 if(y>=48&&y<79&&x>=146&&x<378)AllCards(x<257);
 if(y>=110&&y<446){int i=(y-110)/42;
 if(x<222){SetCard(i,seconds[i]==0);}
 else if(seconds[i]>0){if(x<264)seconds[i]=Math.Max(2,seconds[i]-1);else if(x>=330)seconds[i]=Math.Min(60,seconds[i]+1);}
 until=DateTime.MinValue;}
 if(y>=450&&y<481){if(x<210){mode=(mode+1)%3;Theme();}else auto=!auto;}
 if(y>=482&&y<515)try{using(var key=Registry.CurrentUser.CreateSubKey(run)){if(started)key.DeleteValue("Pusula",false);else key.SetValue("Pusula","\""+Application.ExecutablePath+"\"");started=!started;}}catch{MessageBox.Show("Başlangıç ayarı kaydedilemedi.");}}
 Save();Tick();}
 void Open(bool options){
 if(panel!=null){if(options&&!settings){settings=true;DrawPanel();}else panel.Close();return;}settings=options;
 panel=new Sheet{Text="PUSULA 1.4 • Türkiye",FormBorderStyle=FormBorderStyle.None,StartPosition=FormStartPosition.Manual,ShowInTaskbar=false,TopMost=true,BackColor=bg,KeyPreview=true,Cursor=Cursors.Hand};
 var s=Screen.FromRectangle(Bounds).WorkingArea;
 panel.ClientSize=new Size(D(392),Math.Min(s.Height,D(675)));panel.AutoScroll=true;panel.AutoScrollMinSize=new Size(0,D(675));
 PlacePanel();
 panel.Paint+=(o,e)=>{PanelPaint(e.Graphics);};
 panel.MouseClick+=(o,e)=>ClickPanel((int)(e.X/scale),(int)(e.Y/scale));
 panel.KeyDown+=(o,e)=>{if(e.KeyCode==Keys.Escape)panel.Close();};
 panel.FormClosed+=(o,e)=>panel=null;panel.Show(this);}
 void Home(){var s=Screen.PrimaryScreen;int h=s.Bounds.Bottom-s.WorkingArea.Bottom;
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
 if(!on)anim.Stop();}
 void AllCards(bool on){for(int i=0;i<8;i++)SetCard(i,on);Save();Tick();}
 void ToggleLock(){drag=false;locked=!locked;Save();DrawPanel();Invalidate();}
 void Remember(){target=Location;Save();DrawPanel();}
 void Go(){if(!target.HasValue)return;drag=false;Location=Fit(target.Value);PlacePanel();Save();DrawPanel();}
 DateTime displayCheck;
 static Point ClampBox(Point pt,Size size,Rectangle s){
 return new Point(Math.Max(s.Left,Math.Min(s.Right-size.Width,pt.X)),Math.Max(s.Top,Math.Min(s.Bottom-size.Height,pt.Y)));}
 Point Fit(Point pt){return ClampBox(pt,Size,Screen.FromRectangle(new Rectangle(pt,Size)).Bounds);}
 void MoveBox(Point p){if(!locked&&drag){Location=p;DrawPanel();}}
 void FinishDrag(Point cursor){
 if(!drag)return;drag=false;Capture=false;
 if(Math.Abs(cursor.X-origin.X)+Math.Abs(cursor.Y-origin.Y)>3){
 Point wanted=new Point(initial.X+cursor.X-origin.X,initial.Y+cursor.Y-origin.Y);
 Location=ClampBox(wanted,Size,Screen.FromPoint(cursor).Bounds);Save();PlacePanel();}
 else Location=initial;}
 void MoveToScreen(Screen dest){
 if(locked)return;
 var from=Screen.FromRectangle(Bounds).Bounds;var to=dest.Bounds;
 double x=(Left-from.Left)/(double)Math.Max(1,from.Width-Width);
 double y=(Top-from.Top)/(double)Math.Max(1,from.Height-Height);
 Location=ClampBox(new Point(to.Left+(int)Math.Round(x*(to.Width-Width)),to.Top+(int)Math.Round(y*(to.Height-Height))),Size,to);
 Save();PlacePanel();DrawPanel();}
 string[] Snapshot(){return new[]{Left+"",Top+"",mode+"",auto+"",string.Join(",",seconds),locked+"",target.HasValue?target.Value.X+","+target.Value.Y:"",string.Join(",",durations),motion+"",hideFull+""};}
 void Save(){if(testing)return;try{File.WriteAllLines(dir+"ayar.ini",Snapshot());}catch{}}
 void Restore(string[] p){
 Location=Fit(new Point(int.Parse(p[0]),int.Parse(p[1])));
 mode=Math.Max(0,Math.Min(2,int.Parse(p[2])));auto=bool.Parse(p[3]);
 var v=p[4].Split(',').Select(x=>int.Parse(x)).ToArray();if(v.Length==8&&v.All(x=>x==0||x>=2&&x<=60))seconds=v;
 if(p.Length<8)return;
 locked=bool.Parse(p[5]);target=null;
 if(p[6]!=""){var xy=p[6].Split(',');target=new Point(int.Parse(xy[0]),int.Parse(xy[1]));}
 var times=p[7].Split(',').Select(x=>int.Parse(x)).ToArray();
 if(times.Length==8&&times.All(x=>x>=2&&x<=60))durations=times;
 if(p.Length>=10){motion=bool.Parse(p[8]);hideFull=bool.Parse(p[9]);}}

 public Vakit(bool test){
 testing=test;simulation=test;
 if(!test)try{Directory.CreateDirectory(dir);}catch{dir=AppDomain.CurrentDomain.BaseDirectory;}
 if(test){SwitchPlace(places.Single(p=>p.key=="konya-karatay"));Read(seed);}else LoadPlace();
 FormBorderStyle=FormBorderStyle.None;ShowInTaskbar=false;TopMost=true;DoubleBuffered=true;StartPosition=FormStartPosition.Manual;
 using(var g=CreateGraphics())scale=Math.Min(g.DpiX/96f,Screen.AllScreens.Min(m=>m.WorkingArea.Height)/676f);
 Size=new Size(D(246),D(34));Home();
 if(!test)try{Restore(File.ReadAllLines(dir+"ayar.ini"));}catch{}
 try{started=Registry.GetValue(@"HKEY_CURRENT_USER\"+run,"Pusula",null)!=null;}catch{}
 progress.Interval=20;progress.Tick+=(o,e)=>Frame();
 Theme();anim.Interval=16;anim.Tick+=(o,e)=>{if(sw.ElapsedMilliseconds>=270)anim.Stop();Invalidate();};
  if(!test){
 var tray=new NotifyIcon{Text="PUSULA 1.4 • Türkiye",Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath)??SystemIcons.Application,Visible=true};
 var ctx=new ContextMenuStrip();ctx.Items.Add("Konum seç",null,(o,e)=>Choose());ctx.Items.Add("Özet",null,(o,e)=>Open(false));ctx.Items.Add("Ayarlar",null,(o,e)=>Open(true));ctx.Items.Add("Tümünü aç",null,(o,e)=>AllCards(true));ctx.Items.Add("Tümünü kapat",null,(o,e)=>AllCards(false));
 ctx.Items.Add(new ToolStripSeparator());
 var toggle=ctx.Items.Add("Kilitle",null,(o,e)=>ToggleLock());
 var savePoint=ctx.Items.Add("Burayı kaydet",null,(o,e)=>Remember());
 var jump=ctx.Items.Add("Belirlenen yere git",null,(o,e)=>Go());
 ctx.Items.Add("Konumu sıfırla",null,(o,e)=>{Home();PlacePanel();Save();});
 ctx.Items.Add(new ToolStripSeparator());
 var ma=(ToolStripMenuItem)ctx.Items.Add("Geçiş animasyonu",null,(o,e)=>{motion=!motion;anim.Stop();Save();});
 var hf=(ToolStripMenuItem)ctx.Items.Add("Tam ekranda gizle",null,(o,e)=>{hideFull=!hideFull;Save();});
 var move=new ToolStripMenuItem("Ekrana taşı");ctx.Items.Add(move);
 ctx.Opening+=(o,e)=>{move.DropDownItems.Clear();move.Enabled=!locked;
 int screenIndex=0;
 foreach(var mon in Screen.AllScreens){
 var dest=mon;var bounds=dest.Bounds;
 string label="Ekran "+(++screenIndex)+"   "+bounds.Width+" × "+bounds.Height+(dest.Primary?"   (Ana)":"");
 var option=new ToolStripMenuItem(label);option.Checked=Screen.FromRectangle(Bounds).DeviceName==dest.DeviceName;
 option.Click+=(sender,args)=>MoveToScreen(dest);move.DropDownItems.Add(option);}
 ma.Checked=motion;hf.Checked=hideFull;toggle.Text=locked?"Kilidi aç":"Kilitle";savePoint.Text=target.HasValue?"Noktayı değiştir":"Burayı kaydet";jump.Enabled=target.HasValue;};
 ctx.Items.Add("Bizi değerlendir",null,(o,e)=>Review());
 ctx.Items.Add("Çıkış",null,(o,e)=>Close());
 tray.ContextMenuStrip=ctx;tray.MouseClick+=(o,e)=>{if(e.Button==MouseButtons.Left)Open(false);};
 FormClosed+=(o,e)=>{timer.Stop();anim.Stop();progress.Stop();tray.Visible=false;tray.Dispose();ctx.Dispose();};}
 Cursor=Cursors.Hand;
 MouseDown+=(o,e)=>{origin=Cursor.Position;initial=Location;drag=!locked&&e.Button==MouseButtons.Left;if(drag)Capture=true;};
 MouseMove+=(o,e)=>{if(drag&&Math.Abs(Cursor.Position.X-origin.X)+Math.Abs(Cursor.Position.Y-origin.Y)>3)MoveBox(new Point(initial.X+Cursor.Position.X-origin.X,initial.Y+Cursor.Position.Y-origin.Y));};
 MouseUp+=(o,e)=>{Point cursor=Cursor.Position;FinishDrag(cursor);if(e.Button==MouseButtons.Right||Math.Abs(cursor.X-origin.X)+Math.Abs(cursor.Y-origin.Y)<=3)Open(e.Button==MouseButtons.Right);};
 MouseCaptureChanged+=(o,e)=>{if(drag&&!Capture)FinishDrag(Cursor.Position);};
 Shown+=(o,e)=>{if(place==null&&!locate)BeginInvoke(new Action(Choose));progress.Start();Tick();timer.Interval=1000;timer.Tick+=(x,y)=>Tick();timer.Start();};}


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
  revision++;place=selected;days.Clear();rain=false;urgent=false;active=-1;anim.Stop();prior=caption="";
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
  try{File.WriteAllLines(dir+"bolge.txt",new[]{place==null?"":place.key,locate.ToString()});}
  catch{MessageBox.Show("Konum seçimi bu oturumda geçerli. Kayıt klasörüne yazılamadı.");}}
 void LoadPlace(){
  try{var a=File.ReadAllLines(dir+"bolge.txt");locate=bool.Parse(a[1]);unverified=locate;SwitchPlace(places.FirstOrDefault(p=>p.key==a[0]));}catch{}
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
  if(choosing||!locate)return;
  unverified=found==null;
  if(found!=null&&place!=found){SwitchPlace(found);SavePlace();}
  if(found==null&&place==null)Choose();
  DrawPanel();}
 string PlaceLabel(){
  return (place==null?"İl ve ilçe seç":place.Label)+(locating?" · Aranıyor":!locate?"":unverified?" · Son kayıt":" · Yaklaşık");}
 void Choose(){
  if(choosing)return;
  choosing=true;requestNo++;locating=false;
  if(panel!=null)panel.Close();
  using(var f=new Form()){
   f.Text="PUSULA 1.4  •  Konum";f.TopMost=true;f.StartPosition=FormStartPosition.CenterParent;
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
  File.WriteAllLines("probe.txt",results);}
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
 using(var bmp=new Bitmap(392,675))using(var g=Graphics.FromImage(bmp)){g.Clear(bg);PanelPaint(g);bmp.Save("test-panel.png");settings=true;g.Clear(bg);PanelPaint(g);bmp.Save("test-settings.png");}
 using(var bmp=new Bitmap(246,34))using(var g=Graphics.FromImage(bmp)){g.Clear(bg);Strip(g,0,caption,0);bmp.Save("strip.png");}
 ClickPanel(350,122);if(seconds[0]!=13)throw new Exception("settings");
 auto=false;active=0;until=DateTime.MinValue;Tick();if(active!=1)throw new Exception("rotate");
 var a1=new Point(10,10);var a2=new Point(120,120);Location=a1;ClickPanel(75,585);
 if(target!=a1)throw new Exception("save point");
 drag=true;MoveBox(a2);ClickPanel(300,544);drag=true;MoveBox(a1);
 if(!locked||Location!=a2||target!=a1)throw new Exception("lock current");
 ClickPanel(280,588);if(Location!=a1||!locked)throw new Exception("return");
 ClickPanel(300,544);drag=true;MoveBox(a2);drag=false;ClickPanel(75,585);Location=a1;
 ClickPanel(300,544);ClickPanel(300,60);
 if(seconds.Any(x=>x>0)||active!=-1||Opacity!=0)throw new Exception("all off");
 var state=Snapshot();locked=false;target=null;Location=a2;AllCards(true);Restore(state);Tick();
 if(!locked||target!=a2||Location!=a1||active!=-1)throw new Exception("persist");
 ClickPanel(190,60);if(seconds.Any(x=>x==0)||seconds[0]!=13||Opacity==0)throw new Exception("all on");
 for(int i=0;i<8;i++)ClickPanel(55,123+42*i);
 if(seconds.Any(x=>x>0)||active!=-1)throw new Exception("last card");
 ClickPanel(55,123);if(active!=0||seconds[0]!=13)throw new Exception("individual restore");
 AllCards(true);Go();if(Location!=a2)throw new Exception("new target");
 Choose();log.Add("Location dialog / simulated permission denial / manual city switch OK");
 log.Add("81 provinces, 973 locations, routing, isolation, accuracy OK");log.Add("lock / go / change / restore / all / individual OK");
 using(var bmp=new Bitmap(392,675))using(var g=Graphics.FromImage(bmp)){g.Clear(bg);PanelPaint(g);bmp.Save("Pusula-Ayarlar.png");}
 File.WriteAllLines("results.txt",log.Concat(new[]{"PASS"}));}
 [STAThread]static void Main(string[] args){
 SetProcessDPIAware();Application.EnableVisualStyles();ServicePointManager.SecurityProtocol=SecurityProtocolType.Tls12;
 if(args.Length>0&&args[0]=="probe"){new Vakit(true).Probe();return;}
 if(args.Length>0&&args[0]=="test"){try{new Vakit(true).Test();}catch(Exception ex){File.WriteAllText("results.txt",ex.ToString());}return;}
 bool fresh;using(var mutex=new System.Threading.Mutex(true,"PusulaKonya1",out fresh)){if(fresh)Application.Run(new Vakit(false));else MessageBox.Show("PUSULA zaten açık. Bildirim alanından eski sürümü kapatıp yeni sürümü yeniden aç.","PUSULA 1.4");}}}