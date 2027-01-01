using System;
using System.IO;
using System.Windows.Forms;
using System.Net;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Linq;
using System.Drawing;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Reflection;

partial class Vakit {
 const string Releases="https://github.com/Muyucu/Pusula/releases/";
 static readonly Version CurrentBuild=typeof(Vakit).Assembly.GetName().Version;
 static string VersionTag(Version v){return "v"+v.ToString(3);}
 public class Asset {public string name{get;set;} public string digest{get;set;} public long size{get;set;}}
 public class Release {public string tag_name{get;set;} public bool draft{get;set;} public bool prerelease{get;set;} public Asset[] assets{get;set;}}
 class Upgrade {public Version build;public string hash;public long bytes;}
 static Upgrade ParseRelease(string body,Version current){
  var r=new JavaScriptSerializer().Deserialize<Release>(body);
  if(r==null||r.draft||r.prerelease||!Regex.IsMatch(r.tag_name??"",@"\Av\d{1,5}\.\d{1,5}\.\d{1,5}\z"))throw new InvalidDataException();
  var v=new Version(r.tag_name.Substring(1)+".0");
  if(v<=current)return null;
  var a=r.assets.Single(x=>x.name=="Pusula.exe");
  if(a.size<=0||a.size>16777216||!Regex.IsMatch(a.digest??"",@"\Asha256:[0-9a-f]{64}\z"))throw new InvalidDataException();
  return new Upgrade{build=v,hash=a.digest.Substring(7),bytes=a.size};
 }
 static string Manifest(){
  var uri=new Uri(Releases+"latest/download/update.json");
  for(int hop=0;hop<5;hop++){
   if(uri.Scheme!="https"||!uri.IsDefaultPort||uri.UserInfo!=""||
    !(uri.Host=="github.com"||uri.Host=="release-assets.githubusercontent.com"||uri.Host=="objects.githubusercontent.com"))throw new InvalidDataException();
   if(uri.Host=="github.com"&&!uri.AbsolutePath.StartsWith("/Muyucu/Pusula/releases/",StringComparison.Ordinal))throw new InvalidDataException();
   var q=(HttpWebRequest)WebRequest.Create(uri);
   q.AllowAutoRedirect=false;q.Timeout=q.ReadWriteTimeout=10000;q.UserAgent="Pusula/"+CurrentBuild;
   using(var res=(HttpWebResponse)q.GetResponse()){
    int status=(int)res.StatusCode;
    if(status>=300&&status<400){uri=new Uri(uri,res.Headers["Location"]);continue;}
    if(status!=200||res.ContentLength>8192)throw new InvalidDataException();
    using(var reader=new StreamReader(res.GetResponseStream())){
     var buf=new char[8193];int n=reader.ReadBlock(buf,0,buf.Length);
     if(n==buf.Length)throw new InvalidDataException();
     return new string(buf,0,n);
    }
   }
  }
  throw new InvalidDataException();
 }
 static DateTime RetryTime(DateTime now,string delay,string remaining,string reset){
  long seconds,epoch;DateTime until=now;
  if(long.TryParse(delay,out seconds)&&seconds>0&&seconds<31536000)until=now.AddSeconds(seconds);
  if(remaining=="0"&&long.TryParse(reset,out epoch)&&epoch>0&&epoch<253402300799L){
   var t=new DateTime(1970,1,1,0,0,0,DateTimeKind.Utc).AddSeconds(epoch);
   if(t>until)until=t;
  }
  return until>now?until.AddSeconds(1):now.AddMinutes(5);
 }
 DateTime apiPause;
 static string ReadChannel(Func<string> primary,Func<string> backup){
  try{return primary();}
  catch(WebException e){
   var response=e.Response as HttpWebResponse;
   if(response!=null)using(response){
    int code=(int)response.StatusCode;
    if(code!=404&&code!=403&&code!=429&&code<500)throw new InvalidDataException();
   }
   if(e.Status==WebExceptionStatus.TrustFailure||e.Status==WebExceptionStatus.SecureChannelFailure)throw;
   return backup();
  }
 }
 static string ApiData(){
  var q=(HttpWebRequest)WebRequest.Create("https://api.github.com/repos/Muyucu/Pusula/releases/latest");
  q.UserAgent="Pusula/"+CurrentBuild;q.AllowAutoRedirect=false;q.Timeout=q.ReadWriteTimeout=15000;
  using(var res=q.GetResponse())using(var reader=new StreamReader(res.GetResponseStream()))return reader.ReadToEnd();
 }
 static Upgrade Latest(bool verifyDownload=false){
    string data=ReadChannel(Manifest,ApiData);
    var result=ParseRelease(data,CurrentBuild);
    if(verifyDownload){
     var published=ParseRelease(data,new Version(1,5,0,0));
     if(published!=null){
      var path=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString("N")+".tmp");
      try{DownloadBuild(published,path);Console.WriteLine("Verified release "+VersionTag(published.build));}finally{RemoveTemp(path);}
      return published;
     }
    }
    return result;
 }
 static string Digest(string path){
  using(var file=File.OpenRead(path))using(var sha=SHA256.Create())
   return BitConverter.ToString(sha.ComputeHash(file)).Replace("-","").ToLowerInvariant();
 }
 static void ValidateBuild(string file,Upgrade u){
  if(new FileInfo(file).Length!=u.bytes||Digest(file)!=u.hash||AssemblyName.GetAssemblyName(file).Version!=u.build)
   throw new InvalidDataException();
 }
 static void DownloadBuild(Upgrade u,string path){
  var uri=new Uri(Releases+"download/"+VersionTag(u.build)+"/Pusula.exe");
  for(int hop=0;hop<4;hop++){
   if(uri.Scheme!="https"||!uri.IsDefaultPort||!(uri.Host=="github.com"||uri.Host=="release-assets.githubusercontent.com"||uri.Host=="objects.githubusercontent.com"))throw new InvalidDataException();
   var q=(HttpWebRequest)WebRequest.Create(uri);q.UserAgent="Pusula/"+CurrentBuild;
   q.AllowAutoRedirect=false;q.Timeout=q.ReadWriteTimeout=30000;
   using(var res=(HttpWebResponse)q.GetResponse()){
    if((int)res.StatusCode>=300&&(int)res.StatusCode<400){uri=new Uri(uri,res.Headers["Location"]);continue;}
    if(res.StatusCode!=HttpStatusCode.OK)throw new InvalidDataException();
    using(var input=res.GetResponseStream())using(var output=new FileStream(path,FileMode.CreateNew,FileAccess.Write,FileShare.None)){
     var buf=new byte[32768];int n;
     while((n=input.Read(buf,0,buf.Length))>0){if(output.Length+n>u.bytes)throw new InvalidDataException();output.Write(buf,0,n);}
    }
    ValidateBuild(path,u);return;
   }
  }
  throw new InvalidDataException();
 }
 static void RemoveTemp(string p){try{File.Delete(p);}catch{}}
 static Process LaunchValidated(string file,Upgrade u,string args){
  ValidateBuild(file,u);
  return Launch(file,args);
 }
 static Process Launch(string file,string args){
  return Process.Start(new ProcessStartInfo(file,args){UseShellExecute=false,WorkingDirectory=Path.GetDirectoryName(file)});
 }
 static string ReadyName(string id){return "PusulaReady"+id;}
 static string HelperPath(string id){return Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Pusula."+id+".update.exe");}
 static bool ValidId(string id){return Regex.IsMatch(id,@"\A[0-9a-f]{32}\z");}
 static void ConfirmStart(string id){
  try{using(var signal=System.Threading.EventWaitHandle.OpenExisting(ReadyName(id)))signal.Set();}catch{}
  Task.Run(()=>{for(int i=0;i<25&&File.Exists(HelperPath(id));i++){System.Threading.Thread.Sleep(400);RemoveTemp(HelperPath(id));}});
 }
 static void Swap(string file,string helper,string hash,Func<bool> start,Func<bool> confirmed){

  string backup=file+".previous",stage=helper+".stage";
  try{
   File.Copy(helper,stage);
   if(Digest(stage)!=hash)throw new InvalidDataException();
   File.Replace(stage,file,backup);
   try{if(!start())throw new IOException();}
   catch{File.Replace(backup,file,null);throw;}
   // Keep rollback available if launch timed out without a positive startup signal.
   if(confirmed()){
    for(int attempt=0;attempt<10&&File.Exists(backup);attempt++){
     RemoveTemp(backup);if(File.Exists(backup))System.Threading.Thread.Sleep(200);
    }
   }
  }finally{RemoveTemp(stage);}
 }
 static void ApplyUpgrade(string[] args){
  if(args.Length!=4||!ValidId(args[1])||!Regex.IsMatch(args[3],@"\A[a-f0-9]{64}\z"))return;
  string id=args[1],helper=HelperPath(id),file=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Pusula.exe");
  if(!String.Equals(helper,Application.ExecutablePath,StringComparison.OrdinalIgnoreCase))return;
  try{
   if(Digest(helper)!=args[3]||AssemblyName.GetAssemblyName(file).Version>=CurrentBuild)return;
   using(var parent=Process.GetProcessById(int.Parse(args[2]))){
    if(!String.Equals(parent.MainModule.FileName,file,StringComparison.OrdinalIgnoreCase))return;
    using(var signal=System.Threading.EventWaitHandle.OpenExisting(ReadyName(id)+"Parent"))signal.Set();
    if(!parent.WaitForExit(20000))return;
   }
  }catch{return;}
  try{
   using(var ready=new System.Threading.EventWaitHandle(false,System.Threading.EventResetMode.ManualReset,ReadyName(id))){
    Swap(file,helper,args[3],delegate{
     using(var child=Launch(file,"--updated "+id)){
      for(int i=0;i<100;i++){if(ready.WaitOne(200))return true;if(child.HasExited)return false;}
      return !child.HasExited;
     }
    },()=>ready.WaitOne(0));
   }
  }catch{
   try{Launch(file,"--restored "+id);}catch{}
   MessageBox.Show("Güncelleme tamamlanamadı. Dosya izinlerini ve Pusula.exe.previous yedeğini kontrol edin.","PUSULA");
  }
 }
 bool checking,installing;
 Upgrade upgrade;
 NotifyIcon notice;
 string updateInfo="Henüz kontrol edilmedi";

 void UpdatePage(){
  if(panel==null)Open(true);SetPage(4);
 }
 void Updates(Graphics g){
  Txt(g,"Güncellemeler",20,118,390,35,fg,18,true);
  Glass(g,card,20,163,408,168,18);
  Txt(g,"YÜKLÜ SÜRÜM",36,176,350,20,accent,11,true);
  Txt(g,"PUSULA  "+VersionTag(CurrentBuild),36,198,370,32,fg,21,true);
  Txt(g,updateInfo,36,232,375,21,muted,12);
  if(apiPause>DateTime.UtcNow)Txt(g,"Tekrar deneyebilirsin  ·  "+apiPause.ToLocalTime().ToString("dd MMM HH:mm:ss",tr),36,253,375,19,accent,12,true);
  ButtonAt(g,checking?"Kontrol ediliyor…":apiPause>DateTime.UtcNow?"Sınır doldu":"Şimdi kontrol et",36,276,170,38,checking||installing||apiPause>DateTime.UtcNow?null:(Action)(()=>CheckRelease()));
  ButtonAt(g,installing?"İndiriliyor…":upgrade==null?"Güncelle":VersionTag(upgrade.build)+" yükle",214,276,198,38,upgrade==null||installing||checking?null:(Action)Install,upgrade!=null&&!checking&&!installing);
  Txt(g,"Güncelleme adımları",20,348,408,35,fg,18,true);
  Glass(g,card,20,391,408,137,22);
  string[] steps={"Yeni sürümü istediğin zaman kontrol et.","İndirmek için sürüm numarasına bas.","Doğrulamadan sonra Pusula yeniden açılır."};
  for(int i=0;i<3;i++){
   int y=397+i*41;
   if(i>0)Rule(g,y);
   Fill(g,tint,34,y+8,25,25,13);
   Txt(g,(i+1).ToString(),34,y+8,25,25,accent,12,true,true);
   Txt(g,steps[i],72,y,346,41,fg,13);
  }
  Txt(g,"T A S A R I M",254,542,173,17,muted,10,false,true);
  using(var signature=new Font("Georgia",D(19),FontStyle.Italic,GraphicsUnit.Pixel))
  using(var ink=new SolidBrush(fg))
  using(var center=new StringFormat{Alignment=StringAlignment.Center,LineAlignment=StringAlignment.Center})
   g.DrawString("Mücahit",signature,ink,Box(254,559,173,31),center);
   ButtonAt(g,"GitHub’da sürümleri gör",20,555,211,35,()=>{try{Process.Start(Releases);}catch{}});
 }
 async void CheckRelease(){
  if(testing||checking||installing)return;
  if(apiPause>DateTime.UtcNow){DrawPanel();return;}
  checking=true;updateInfo="GitHub kontrol ediliyor…";DrawPanel();
  try{
   var next=await Task.Run(()=>Latest());
   if(IsDisposed)return;
   upgrade=next;
   updateInfo=next==null?"Güncelsin  ·  "+Now.ToString("dd MMM HH:mm",tr):VersionTag(next.build)+" güncellemesi hazır";
  }catch(Exception failure){
   var web=failure as WebException;
   var response=web==null?null:web.Response as HttpWebResponse;
   if(response!=null){
    using(response){
     int status=(int)response.StatusCode;
     if(status==429||status==403&&(response.Headers["X-RateLimit-Remaining"]=="0"||response.Headers["Retry-After"]!=null)){
      apiPause=RetryTime(DateTime.UtcNow,response.Headers["Retry-After"],response.Headers["X-RateLimit-Remaining"],response.Headers["X-RateLimit-Reset"]);
      updateInfo="GitHub sorgu sınırına ulaşıldı.";
     }else updateInfo="GitHub yanıtı alınamadı (HTTP "+status+").";
    }
   }else if(web==null)updateInfo="GitHub sürüm bilgisi doğrulanamadı.";
   else if(web.Status==WebExceptionStatus.Timeout)updateInfo="GitHub zamanında yanıt vermedi. Tekrar dene.";
   else if(web.Status==WebExceptionStatus.TrustFailure||web.Status==WebExceptionStatus.SecureChannelFailure)updateInfo="GitHub ile güvenli bağlantı kurulamadı.";
   else updateInfo="GitHub’a ulaşılamadı. Bağlantını kontrol et.";}
  finally{checking=false;if(!IsDisposed)DrawPanel();}
 }
 async void Install(){
  if(testing||checking||installing||upgrade==null)return;
  string id=Guid.NewGuid().ToString("N"),path=HelperPath(id);
  installing=true;updateInfo="İndiriliyor ve doğrulanıyor…";DrawPanel();
  try{
   if(!String.Equals(Path.GetFileName(Application.ExecutablePath),"Pusula.exe",StringComparison.OrdinalIgnoreCase))throw new UnauthorizedAccessException();
   await Task.Run(()=>DownloadBuild(upgrade,path));
   if(IsDisposed||choosing)throw new IOException();
   PersistSettings();
   using(var lockedDownload=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read))
   using(var ready=new System.Threading.EventWaitHandle(false,System.Threading.EventResetMode.ManualReset,ReadyName(id)+"Parent"))
   using(var helper=LaunchValidated(path,upgrade,"--apply "+id+" "+Process.GetCurrentProcess().Id+" "+upgrade.hash)){
    if(!await Task.Run(()=>ready.WaitOne(12000)))throw new IOException();
    if(IsDisposed)return;
    ExitApp();
   }
  }catch(Exception err){
   RemoveTemp(path);installing=false;
   updateInfo=err is UnauthorizedAccessException?"Pusula.exe için yazılabilir bir klasör seç.":err is InvalidDataException?"Dosya doğrulanamadı. Güncelleme durduruldu.":"Güncellenemedi. Bağlantıyı ve klasör izinlerini kontrol et.";
   if(!IsDisposed)DrawPanel();
  }
 }

 void PersistSettings(){
  string file=dir+"ayar.ini",temp=file+"."+Guid.NewGuid().ToString("N");
  try{
   File.WriteAllLines(temp,Snapshot());
   if(File.Exists(file))File.Replace(temp,file,file+".bak");else File.Move(temp,file);
  }finally{RemoveTemp(temp);}
 }
 void UpdateTest(System.Collections.Generic.List<string> log){
  string root=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString("N"));
  Directory.CreateDirectory(root);
  string path=Path.Combine(root,"Pusula.exe"),candidate=Application.ExecutablePath,hash=Digest(candidate);
  var u=new Upgrade{build=CurrentBuild,bytes=new FileInfo(candidate).Length,hash=hash};ValidateBuild(candidate,u);
  string body="{\"tag_name\":\"v1.10.0\",\"assets\":[{\"name\":\"Pusula.exe\",\"digest\":\"sha256:"+hash+"\",\"size\":1234}]}";
  var now=new DateTime(2027,1,1,13,0,0,DateTimeKind.Utc);
  if(RetryTime(now,null,"0","1798808680")!=now.AddSeconds(281)||RetryTime(now,"400","0","1798808680")!=now.AddSeconds(401)||RetryTime(now,null,"0","bad")!=now.AddMinutes(5))throw new Exception("retry headers");
  if(ReadChannel(()=>body,()=>{throw new Exception("unnecessary API request");})!=body||
     ReadChannel(()=>{throw new WebException("offline");},()=>body)!=body)throw new Exception("channel");
  log.Add("Direct manifest, API fallback, reset and retry headers OK");
  if(ParseRelease(body,new Version(1,9,0,0))==null||ParseRelease(body,new Version(1,10,0,0))!=null||ParseRelease(body,new Version(2,0,0,0))!=null)throw new Exception("version compare");
  foreach(var bad in new[]{body.Replace(hash,"bad"),body.Replace("1.10.0","1.10.0-beta"),body.Replace("{\"tag","{\"prerelease\":true,\"tag")}){
   try{ParseRelease(bad,new Version(1,0,0,0));throw new Exception("invalid release");}catch(InvalidDataException){}
  }
  string prevDir=dir;dir=root+Path.DirectorySeparatorChar;
  try{
   File.WriteAllText(path,"old");File.WriteAllText(dir+"bolge.txt","konya-karatay");
   PersistSettings();PersistSettings();
   var settings=File.ReadAllText(dir+"ayar.ini");
   var local=dir+"fixture.exe";File.Copy(candidate,local);
   try{Swap(path,local,"bad",()=>true,()=>true);throw new Exception("digest");}catch(InvalidDataException){}
   try{Swap(path,local,hash,()=>false,()=>false);throw new Exception("rollback");}catch(IOException){}
   if(File.ReadAllText(path)!="old")throw new Exception("restore");
   Swap(path,local,hash,()=>true,()=>false);
   if(File.ReadAllText(path+".previous")!="old")throw new Exception("missing unconfirmed rollback");
   File.Replace(path+".previous",path,null);
   Swap(path,local,hash,()=>true,()=>true);
   log.Add("Unconfirmed restart keeps backup, confirmed restart cleanup tested");
   if(Digest(path)!=hash||File.Exists(path+".previous")||File.ReadAllText(dir+"ayar.ini")!=settings||File.ReadAllText(dir+"bolge.txt")!="konya-karatay")throw new Exception("settings");
   var legacy=File.ReadAllLines(dir+"ayar.ini");legacy[16]="True";Restore(legacy);
   if(Snapshot()[16]!="False"||!Snapshot().Skip(17).SequenceEqual(legacy.Skip(17)))throw new Exception("manual updates only");
   log.Add("Manual only, legacy automatic preference ignored, tray and dock preserved OK");
   Restore(Snapshot().Take(16).ToArray());
   RenderPage(4,"test-update");
   log.Add("Version ordering, digest rejection, rollback, replacement, settings + location OK");
  }finally{dir=prevDir;foreach(string p in Directory.GetFiles(root))RemoveTemp(p);Directory.Delete(root);}
 }
}
