using COW.GamePlay;
using System;using System.IO;using System.Linq;using UnityEngine;using UnityEngine.Networking;
unsafe static partial class MizzeRuntimeTest {
 static void LiveAuthResponse(){var request=Get<UnityWebRequest>("MzAuthRequest");Check(request!=null,"VM produced live HTTPS request");
  var start=new System.Diagnostics.ProcessStartInfo(Environment.GetEnvironmentVariable("MIZZE_NODE_PATH")??"node","-e \"let s='';process.stdin.setEncoding('utf8');process.stdin.on('data',x=>s+=x);process.stdin.on('end',async()=>{try{let n=s.indexOf('\\n');let r=await fetch(s.slice(0,n),{method:'POST',headers:{'Content-Type':'application/json'},body:s.slice(n+1)});if(!r.ok)throw Error('HTTP '+r.status);process.stdout.write(await r.text())}catch(e){console.error(e.message);process.exit(1)}})\"");start.UseShellExecute=false;start.CreateNoWindow=true;start.RedirectStandardInput=true;start.RedirectStandardOutput=true;start.RedirectStandardError=true;
  using(var process=System.Diagnostics.Process.Start(start)){process.StandardInput.WriteLine(request.Url);process.StandardInput.Write(request.Body);process.StandardInput.Close();string json=process.StandardOutput.ReadToEnd();string error=process.StandardError.ReadToEnd();process.WaitForExit();Check(process.ExitCode==0,"production HTTPS response: "+error);AuthReply(200,json);}
 }
 static void LiveOnlineKeyChecks(string[] args){
  int before=Checks;Time.Now=10;Run("MzEnsure");Driver=GameObject.Find("__mizze_driver").Added;
  Check(!(bool)Run("MzAuthorized"),"live test begins locked");
  string key=Environment.GetEnvironmentVariable("MIZZE_LIVE_KEY");Check(!String.IsNullOrEmpty(key),"live test key supplied through environment");
  Run("MzFirebaseLogin",key);LiveAuthResponse();Check((bool)Run("MzAuthorized"),"actual production server response unlocks compiled VM");
  Time.Now+=46;Run("MzLicensePoll");LiveAuthResponse();Check((bool)Run("MzAuthorized"),"actual production session renews in compiled VM");
  Run("MzSharedLogout");Check(!(bool)Run("MzAuthorized"),"live test logs out");Console.WriteLine("PASS: production HTTPS + actual IFix VM "+(Checks-before)+" checks.");
 }
 static string AuthSuccess(string device=null,string nonce=null,int lease=120){return "{\"ok\":true,\"protocol\":1,\"nonce\":\""+(nonce??Get<string>("MzAuthNonce"))+"\",\"device\":\""+(device??Get<string>("MzDeviceHash"))+"\",\"token\":\""+new string('c',64)+"\",\"lease_seconds\":"+lease+",\"expires_at\":1893456000}";}
 static void AuthReply(int status,string json){var r=Get<UnityWebRequest>("MzAuthRequest");Check(r!=null,"online request exists");r.responseCode=status;r.downloadHandler=new DownloadHandler {text=json};r.isDone=true;Run("MzLicensePoll");}
 static void OnlineLogin(){Run("MzFirebaseLogin","MZ-AAAAAAAAAAAAAAAAAAAAAAAA");}
 static void BodyParityVmChecks(){
  string folder=Environment.GetEnvironmentVariable("HDOAN_BODY_VECTORS");if(String.IsNullOrEmpty(folder))throw new Exception("Missing C++ vector folder");
  var rows=File.ReadAllLines(Path.Combine(folder,"vectors.tsv"));var expected=File.ReadAllLines(Path.Combine(folder,"expected.txt"));
  object[] objects={null,new object(),new object(),new object(),new object()};int group=-1;
  for(int i=0;i<rows.Length;i++){var c=rows[i].Split('\t');int g=int.Parse(c[0]);if(g!=group){Run("MzAimBodyReset");group=g;}
   bool result=(bool)Run("MzAimBodyStep",objects[int.Parse(c[1])],objects[int.Parse(c[2])],c[3]=="1",float.Parse(c[4],System.Globalization.CultureInfo.InvariantCulture),double.Parse(c[5],System.Globalization.CultureInfo.InvariantCulture),float.Parse(c[6],System.Globalization.CultureInfo.InvariantCulture));
   Check(result==(expected[i]=="1"),"actual IFix Body/C++ parity row "+i);
  }
  Run("MzSelectAim",5);Check((int)Run("MzAimMode")==5&&Get<bool>("MzAimBodyEnabled"),"IFix Body mode enabled");Run("MzSelectAim",1);Check(!Get<bool>("MzAimBodyEnabled"),"IFix Head disables Body");Run("MzSelectAim",0);
  Console.WriteLine("PASS: "+rows.Length+" actual IFix AimBody state updates against supplied C++.");
 }
 static void EspReferenceChecks(string[] args){
  var sw=Get<bool[]>("MzSwitch");Array.Clear(sw,0,sw.Length);sw[0]=sw[1]=sw[2]=sw[4]=sw[5]=sw[6]=sw[9]=sw[10]=true;
  var human=Enemy(-.9f);human.HP=128;human.Nick="RefPlayer";var bot=Enemy(.9f);bot.IsClientBot=true;bot.HP=200;bot.Nick="RefBot";
  var match=new COW.GamePlay.HGLGCJPLLHH();match.Players.Add(human);match.Players.Add(bot);COW.GameFacade.Match=match;
  Camera.main=new Camera {gameObject=new GameObject("reference-camera")};Set("MzLineOrigin",2);Set("MzRange",150f);Set("MzOpen",false);Set("MzNextEsp",0f);Frame(EventType.Repaint);
  var hp=GUI.Calls.FirstOrDefault(d=>d.Text=="128 HP");var name=GUI.Calls.FirstOrDefault(d=>d.Text=="RefPlayer");
  Check(hp!=null&&name!=null&&hp.Rect.y<name.Rect.y&&hp.Color.g==1,"numeric green HP above the player name");
  Check(GUI.Calls.Any(d=>d.Text=="HDOAN [1] | BOT [1]"&&d.Color.r==1&&d.Color.g==0&&d.Color.b==0),"reference red HDOAN/BOT counter");
  float boxRight=550+170*.58f*.5f;
  Check(GUI.Calls.Any(d=>d.MeshQuad&&d.Color.g>.9f&&d.Color.r>.1f&&d.Color.r<.3f&&d.Rect.x>boxRight&&d.Rect.x<boxRight+10),"green health fill attached to the right edge");
  Check(!GUI.Calls.Any(d=>d.MeshQuad&&d.Color.r==1&&d.Color.g==1&&d.Color.b==0),"standing bot uses cyan instead of yellow");
  var vertices=Get<Vector3[]>("MzVertices");var colors=Get<Color[]>("MzVertexColors");int quads=Get<int>("MzQuadCount"),corners=0;bool bodyLine=false,feather=false;
  for(int q=0;q<quads;q++){int k=q*4;var a=vertices[k];var b=vertices[k+1];var d=vertices[k+3];var color=colors[k];
   for(int v=0;v<4;v++){Check(!float.IsNaN(vertices[k+v].x)&&!float.IsInfinity(vertices[k+v].y),"finite reference mesh");if(colors[k+v].a==0&&colors[k+v].g==1&&colors[k+v].b==1)feather=true;}
   if(color.r!=0||color.g!=1||color.b!=1)continue;
   float length=Vector3.Distance(a,b);if(length<40&&Math.Abs(a.y-b.y)<.01f)corners++;
   if(length>80&&colors[k+2].a==1&&colors[k+3].a==1){float startY=(a.y+d.y)*.5f,endY=(b.y+vertices[k+2].y)*.5f;if(startY>80&&endY>300&&endY<350)bodyLine=true;}
  }
  Check(corners>=8,"cyan corner arms are short rather than full rectangle edges");Check(bodyLine,"snapline begins below HUD and ends at torso instead of feet");Check(feather&&quads<=4096,"bounded antialiased diagonal geometry");
  NativePng(Path.Combine(Path.GetDirectoryName(args[0]),"HDOAN-ESP-REFERENCE.png"));
  Array.Clear(sw,0,sw.Length);COW.GameFacade.Match=null;COW.GameFacade.Local=null;
 }
 static void CompactQuickChecks(string[] args){
  Run("MzSelectAim",1);Set("MzOpen",false);Set("MzOpenAnim",0f);Frame(EventType.Repaint);
  Check(Math.Abs(Get<float>("MzScale")-1.05f)<.001f&&Get<float>("MzScaleX")==Get<float>("MzScaleY"),"original uniform menu scale restored at 720p");
  Check(GUI.Calls.Any(d=>d.Texture==Get<Texture2D>("MzBadgeTexture")&&d.Rect.width==76&&Math.Abs(d.Matrix.Scale.x-1.05f)<.001f),"launcher logo uses original 76-unit size and uniform scale");
  GestureRest(.9f);GestureTap();GestureTap();Check(Get<bool>("MzUiHidden"),"four-finger double tap hides closed menu and launcher");Frame(EventType.Repaint);Check(!GUI.Calls.Any(d=>d.Texture==Get<Texture2D>("MzBadgeTexture")),"hidden launcher logo emits no texture draw");
  GestureRest(.9f);GestureTap();GestureTap();Check(!Get<bool>("MzUiHidden")&&Get<bool>("MzOpen"),"four-finger double tap restores closed menu as open");Frame(EventType.Repaint);Check(GUI.Calls.Any(d=>d.Texture==Get<Texture2D>("MzBadgeTexture")),"restored launcher logo is drawn again");
  GestureRest(.9f);GestureFrame(Fingers(TouchPhase.Began));GestureFrame(Fingers(TouchPhase.Stationary));GestureFrame(Fingers(TouchPhase.Began),.1f);Check(Get<bool>("MzUiHidden"),"second Began hides UI when iOS skips release snapshots");GestureRest(.9f);GestureFrame(Fingers(TouchPhase.Began));GestureFrame(Fingers(TouchPhase.Stationary));GestureFrame(Fingers(TouchPhase.Began),.1f);Check(!Get<bool>("MzUiHidden")&&Get<bool>("MzOpen"),"second Began restores UI when releases are omitted");GestureRest();
  GestureRest(.9f);Frame(EventType.Repaint);GestureTap();Frame(EventType.Ignore);GestureTap();Check(Get<bool>("MzUiHidden"),"IMGUI Ignore between taps cannot erase hide gesture");GestureRest(.9f);Frame(EventType.Repaint);GestureTap();Frame(EventType.MouseLeaveWindow);GestureTap();Check(!Get<bool>("MzUiHidden"),"IMGUI MouseLeaveWindow cannot erase restore gesture");
  Screen.Width=2778;Screen.Height=1284;Set("MzOpen",true);Set("MzOpenAnim",1f);Frame(EventType.Repaint);
  Check(Math.Abs(Get<float>("MzScale")-1.8725f)<.001f&&840*Get<float>("MzScale")<Screen.width*.6f,"original compact scale at the supplied screenshot resolution");NativePng(Path.Combine(Path.GetDirectoryName(args[0]),"HDOAN-COMPACT-2778.png"));
  Screen.Width=1280;Screen.Height=720;Set("MzOpen",false);Set("MzOpenAnim",0f);Frame(EventType.Repaint);
  Click(Get<float>("MzQuickBoneX")+44,Get<float>("MzQuickBoneY")+44);Check((int)Run("MzAimMode")==6&&!Get<bool>("MzOpen"),"floating bone tap selects Chest without opening menu");
  Run("MzQuickCycleBone");Check((int)Run("MzAimMode")==2,"Chest cycles to Neck");Run("MzQuickCycleBone");Check((int)Run("MzAimMode")==5,"Neck cycles to Body");Run("MzQuickCycleBone");Check((int)Run("MzAimMode")==1,"Body cycles to Head");
  float bx=Get<float>("MzQuickBoneX"),by=Get<float>("MzQuickBoneY");Frame(EventType.MouseDown,bx+44,by+44);Frame(EventType.MouseDrag,bx-36,by+74);Frame(EventType.MouseUp,bx-36,by+74);
  Check(Get<float>("MzQuickBoneX")<bx&&(int)Run("MzAimMode")==1&&PlayerPrefs.Saved.ContainsKey("HDOAN.QuickBone.X"),"drag saves separate bone position without cycling");
  Click(Get<float>("MzQuickRangeX")+44,Get<float>("MzQuickRangeY")+44);Check(Get<int>("MzAimRangeMode")==1,"floating range tap selects 180");
  Check((float)Run("MzAimScopeScore",Screen.width+100f,360f,1f,10f)<float.MaxValue,"180 removes FOV and screen-edge restriction");
  Check((float)Run("MzAimScopeScore",640f,360f,-1f,10f)==float.MaxValue,"180 rejects behind-camera targets");
  Set("MzAimBodyHead",true);Run("MzAimRangeSet",2);Check(!Get<bool>("MzAimBodyHead"),"changing range starts a fresh Body window like the dylib");Check((float)Run("MzAimScopeScore",640f,360f,-1f,10f)<float.MaxValue,"360 accepts behind-camera targets");
  bool cover=Get<bool>("MzAimThroughWalls");Set("MzAimThroughWalls",true);var match=new COW.GamePlay.HGLGCJPLLHH();var behind=Enemy(0,1.2f,-10);match.Players.Add(behind);COW.GameFacade.Match=match;Camera.main=new Camera {gameObject=new GameObject("scope-test-camera")};
  Check(System.Object.ReferenceEquals(Run("MzPickTarget"),behind),"360 selection actually acquires a behind-camera actor");Run("MzAimRangeSet",1);Check(Run("MzPickTarget")==null,"180 selection excludes that same actor");Run("MzAimRangeSet",0);Check(Run("MzPickTarget")==null,"FOV selection excludes that same actor");
  Check((float)Run("MzAimScopeScore",Screen.width+100f,360f,1f,10f)==float.MaxValue,"FOV circle gate restored");
  Run("MzSelectAim",3);Set("MzSilentBone",0);Run("MzQuickCycleBone");Check(Get<int>("MzSilentBone")==2&&(int)Run("MzAimMode")==3,"silent cycles Head to Chest without changing aim kind");Run("MzQuickCycleBone");Check(Get<int>("MzSilentBone")==1,"silent Chest to Neck");Run("MzQuickCycleBone");Check(Get<int>("MzSilentBone")==0,"silent skips Body");
  Run("MzSelectAim",0);Run("MzQuickCycleBone");Check((int)Run("MzAimMode")==0,"cycling configured bone never enables an OFF aim");
  Set("MzAimThroughWalls",cover);COW.GameFacade.Match=null;Set("MzOpen",true);Set("MzOpenAnim",1f);Frame(EventType.Repaint);Check(!(bool)Run("MzQuickShown"),"floating controls hide while menu is open");Set("MzOpen",false);Set("MzOpenAnim",0f);Frame(EventType.Repaint);NativePng(Path.Combine(Path.GetDirectoryName(args[0]),"HDOAN-QUICK-AIM.png"));
 }
 static void FovDylibChecks(){
  float saved=Get<float>("MzFov");int width=Screen.Width,height=Screen.Height;
  Set("MzFov",500f);Screen.Width=2778;Screen.Height=1284;
  Check((float)Run("MzFovMaximum")==500f&&(float)Run("MzEffectiveFov")==1500f,"dylib FOV max reaches 1500 native pixels without viewport-height cap");
  Set("MzAimRangeMode",0);Check((float)Run("MzAimScopeScore",2389f,642f,1f,10f)<float.MaxValue,"target 1000px from center is accepted by enlarged FOV");
  Set("MzFov",200f);Check((float)Run("MzEffectiveFov")==600f,"slider 200 matches dylib radius 600 pixels");
  Check((float)Run("MzAimScopeScore",1988f,642f,1f,10f)<float.MaxValue&&(float)Run("MzAimScopeScore",1990f,642f,1f,10f)==float.MaxValue,"selection uses same 600px circle boundary");
  Set("MzFov",5f);Check((float)Run("MzEffectiveFov")==15f,"minimum dylib radius is 15px");
  Screen.Width=1280;Screen.Height=720;Set("MzFov",500f);GUI.Calls.Clear();
  Run("MzCircle",640f,360f,(float)Run("MzEffectiveFov"),1.5f);
  Check(GUI.Calls.Any(d=>d.Texture==Get<Texture2D>("MzRing")&&d.Rect.width>3000),"large FOV drawing remains valid when radius exceeds screen width");
  string key=(string)Run("MzSettingsKey"),old=PlayerPrefs.GetString(key,"");string snapshot=(string)Run("MzSettingsSnapshot");
  Check(snapshot.Split('|')[5]=="500","saved FOV stores slider value rather than triple radius");
  PlayerPrefs.SetString(key,snapshot);Set("MzFov",20f);Run("MzSettingsLoad");
  Check(Get<float>("MzFov")==500f&&(float)Run("MzEffectiveFov")==1500f,"large FOV survives settings reload without shrink or triple-again");
  PlayerPrefs.SetString(key,old);Set("MzFov",saved);Screen.Width=width;Screen.Height=height;
 }
 static void HoangHaVmChecks(string[] args){
 int before=Checks;string folder=Path.Combine(Path.GetTempPath(),"hdoan-vm-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(folder);Application.PersistentPath=folder;
 try{
  string bootstrap=new string('a',64);File.WriteAllText(Path.Combine(folder,"localConfig.json"),"{\"testCodePatch\":true,\"hdoanBootstrap\":\""+bootstrap+"\"}");
  Time.Now=10;COW.GameFacade.Match=null;COW.GameFacade.Local=null;COW.GameFacade.FailInputContext=true;
  Run("get_UIModelRole");Driver=GameObject.Find("__mizze_driver").Added;Check(Driver!=null&&Get<bool>("MzInitialized"),"lobby hook initializes immediately without match or player");
  int startupMatchReads=COW.GameFacade.MatchReads,startupLocalReads=COW.GameFacade.LocalReads;
  Frame(EventType.Repaint);Check(GUI.Calls.Any(d=>d.Text=="HDOAN · KEY"),"key panel appears on first repaint before entering a match");
  Check(Get<bool>("MzAuthPrompted")&&Get<TouchScreenKeyboard>("MzFirebaseKeyboard")!=null,"key input opens immediately after payload load");
  Check(COW.GameFacade.MatchReads==startupMatchReads&&COW.GameFacade.LocalReads==startupLocalReads,"menu startup never queries unavailable match/player APIs");
  Check(!(bool)Run("MzAuthorized")&&Get<bool[]>("MzSwitch").All(v=>!v),"early UI cannot enable gameplay without authorization");
  NativePng(Path.Combine(Path.GetDirectoryName(args[0]),"HDOAN-EARLY-KEY.png"));COW.GameFacade.FailInputContext=false;
  var earlyDriver=GameObject.Find("__mizze_driver");Run("get_UIModelRole");Check(System.Object.ReferenceEquals(earlyDriver,GameObject.Find("__mizze_driver")),"repeated early hook preserves a single menu driver");
  Check(!(bool)Run("MzAuthorized")&&Get<object>("MzAuthRequest")==null,"bootstrap cannot auto-authorize; fresh key entry required");
  Check(!File.Exists(Path.Combine(folder,"Assembly-CSharp-patch.bytes")),"fixture reproduces device: loaded menu with no patch file on disk");
  Run("MzFirebaseLogin","VALIDKEY123");var request=Get<UnityWebRequest>("MzAuthRequest");
  Check(request!=null&&request.Body.Contains(bootstrap)&&request.Body.Contains("VALIDKEY123")&&!request.Body.Contains("payload_sha256"),"activation binds bootstrap and key without any patch digest");
  AuthReply(200,AuthSuccess(null,new string('f',64)));Check(!(bool)Run("MzAuthorized"),"nonce mismatch denied");
  Run("MzFirebaseLogin","VALIDKEY123");AuthReply(200,AuthSuccess(new string('e',64)));Check(!(bool)Run("MzAuthorized"),"device mismatch denied");
  Run("MzFirebaseLogin","VALIDKEY123");AuthReply(200,AuthSuccess(null,null,10000));Check(!(bool)Run("MzAuthorized"),"oversized lease denied");
  Run("MzFirebaseLogin","VALIDKEY123");AuthReply(200,AuthSuccess());Check((bool)Run("MzAuthorized"),"valid Debian reply authorizes features");
  Check(Math.Abs(Get<float>("MzAuthNext")-100)<.01f&&!Get<bool>("MzOpen"),"90-second check scheduled without opening menu");
  BodyParityVmChecks();
  var shotLocal=Enemy(0);shotLocal.Local=true;shotLocal.Firing=true;shotLocal.AHIECPJOJOL.DBLKHBPJNBJ=new Vector3(1,1,1);shotLocal.AHIECPJOJOL.DMHAABEHJFF=new Vector3(0,0,1);
  shotLocal.BDIDJEBPDHD=new COW.GamePlay.JNHPMNJDKEN {DBLKHBPJNBJ=new Vector3(1,1,2),DMHAABEHJFF=new Vector3(0,0,1)};
  var shotTarget=Enemy(2);var shotMatch=new COW.GamePlay.HGLGCJPLLHH();COW.GameFacade.Match=shotMatch;COW.GameFacade.Local=shotLocal;
  Run("MzSelectAim",5);Set("MzAimTarget",shotTarget);Set("MzAimMatch",shotMatch);Set("MzAimStamp",Time.Now);Run("MzBodySyncShot",shotLocal);
  Vector3 chest=shotTarget.Head.position+(shotTarget.Root.position-shotTarget.Head.position)*.4f;
  var expectedDirection=Vector3.Normalize(chest-shotLocal.AHIECPJOJOL.DBLKHBPJNBJ);
  Check(Math.Abs(shotLocal.AHIECPJOJOL.DMHAABEHJFF.x-expectedDirection.x)<.0001f,"Body shot direction follows muzzle to 40-percent chest point");
  Check(shotLocal.BDIDJEBPDHD.DMHAABEHJFF.x!=0,"alternate shot info synchronized too");
  Run("MzResetAim");Check(shotLocal.AHIECPJOJOL.DMHAABEHJFF.x==0&&shotLocal.BDIDJEBPDHD.DMHAABEHJFF.x==0,"owned shot directions restored on reset");
  // Drive the actual getter callback, not just the pure timer. Keep the same
  // frame and do not repaint between the Body and Head samples.
  Run("MzSelectAim",5);Set("MzAimBodyDelayMs",180f);shotLocal.Origin=new Vector3(40,-20,30);Set("MzAimOrigin",new Vector3(1,1,1));
  Set("MzAimTarget",shotTarget);Set("MzAimMatch",shotMatch);Set("MzAimStamp",Time.Now);
  int deadlineFrame=Time.Frame;float burstStart=Time.Now;Run("MzSilent",shotLocal,shotLocal.AHIECPJOJOL);
  Check(!Get<bool>("MzAimBodyHead"),"getter starts a fresh Body window");
  Time.Now=burstStart+.120f;Set("MzAimStamp",Time.Now); // last target snapshot before deadline
  Time.Now=burstStart+.179f;shotLocal.LastPlayBulletTrackEffectTime=7;
  Run("MzSilent",shotLocal,shotLocal.AHIECPJOJOL);
  Check(!Get<bool>("MzAimBodyHead")&&Time.Frame==deadlineFrame,"179 ms stays Body without repaint; shot FX cannot skip delay");
  Check(Math.Abs(shotLocal.AHIECPJOJOL.DMHAABEHJFF.y-expectedDirection.y)<.0001f,"actual shot still points at Body before 180 ms");
  var headDirection=Vector3.Normalize(shotTarget.Head.position-shotLocal.AHIECPJOJOL.DBLKHBPJNBJ);
  Check(Math.Abs(shotLocal.LastRotation.Direction.y-expectedDirection.y)<.0001f,"camera remains on Body before 180 ms");
  int rotationsBefore=shotLocal.AimCalls;
  shotLocal.Origin=new Vector3(-40,20,-30);
  Run("MzSilent",shotLocal,shotLocal.AHIECPJOJOL);
  Check(shotLocal.AimCalls==rotationsBefore,"repeated weapon getter in same Body frame cannot rewrite camera from changing muzzle");
  Check(Math.Abs(shotLocal.LastRotation.Direction.y-expectedDirection.y)<.0001f,"camera remains aligned with camera-origin ray while muzzle origin moves");
  Time.Now=burstStart+.181f;Set("MzAimBodyDelayMs",250f); // captured delay cannot change mid-burst
  shotLocal.RotationWrite=()=>Run("MzSilent",shotLocal,shotLocal.AHIECPJOJOL);
  Run("MzSilent",shotLocal,shotLocal.AHIECPJOJOL);shotLocal.RotationWrite=null;
  Check(Get<bool>("MzAimBodyHead")&&Time.Frame==deadlineFrame,"181 ms becomes Head in weapon callback without waiting for OnGUI");
  Check(Math.Abs(shotLocal.LastRotation.Direction.y-headDirection.y)<.0001f,"camera reaches Head in the same deadline callback as the shot");
  Check(shotLocal.AimCalls==rotationsBefore+1&&!Get<bool>("MzSilentRunning"),"fresh Head rotation applied once; nested getter cannot recurse");
  Check(Math.Abs(shotLocal.AHIECPJOJOL.DMHAABEHJFF.y-headDirection.y)<.0001f,"primary shot changes to Head at captured deadline");
  var alternateHead=Vector3.Normalize(shotTarget.Head.position-shotLocal.BDIDJEBPDHD.DBLKHBPJNBJ);
  Check(Math.Abs(shotLocal.BDIDJEBPDHD.DMHAABEHJFF.y-alternateHead.y)<.0001f,"alternate shot changes to Head on the same callback");
  int afterPromotion=shotLocal.AimCalls;Run("MzSilent",shotLocal,shotLocal.AHIECPJOJOL);
  Check(shotLocal.AimCalls==afterPromotion,"repeated Head getter does not add another rotation in same frame");
  Time.Frame++;Set("MzAimRunning",true);Run("MzBodySyncShot",shotLocal);Set("MzAimRunning",false);
  Check(shotLocal.AimCalls==afterPromotion+1,"next frame main aim path shares the same Body rotation writer");
  Run("MzSilent",shotLocal,shotLocal.AHIECPJOJOL);
  Check(shotLocal.AimCalls==afterPromotion+1,"getter after main aim cannot add a second camera command");
  int allowedCalls=shotLocal.AimCalls;Time.Now=burstStart+.300f;
  Run("MzSilent",shotLocal,shotLocal.AHIECPJOJOL);
  Check(shotLocal.AimCalls==allowedCalls,"expired target snapshot cannot be rotated or extended by getter");
  Time.Now=burstStart+.700f;Set("MzAimBodyDelayMs",180f);Set("MzAimStamp",Time.Now);
  Run("MzSilent",shotLocal,shotLocal.AHIECPJOJOL);
  Check(!Get<bool>("MzAimBodyHead"),"resuming after 350 ms inactivity gets fresh Body window");
  Run("MzResetAim");
  var savedBodyCamera=Camera.main;bool savedBodyWalls=Get<bool>("MzAimThroughWalls");int savedBodyActivation=Get<int>("MzAimActivation"),savedBodyRange=Get<int>("MzAimRangeMode");
  Camera.main=new Camera {gameObject=new GameObject("body-stability-camera")};Camera.main.transform.position=new Vector3(1,1,1);
  shotMatch.Players.Add(shotTarget);Set("MzAimThroughWalls",true);Set("MzAimActivation",1);Set("MzAimRangeMode",2);
  Run("MzSelectAim",5);shotLocal.Firing=false;Time.Frame++;int idleBodyCalls=shotLocal.AimCalls;
  Run("MzRunAim");Check(shotLocal.AimCalls==idleBodyCalls+1,"actual Always Body main path still rotates while not firing");
  shotLocal.Firing=true;Run("MzSilent",shotLocal,shotLocal.AHIECPJOJOL);
  Check(shotLocal.AimCalls==idleBodyCalls+1,"actual main path then weapon callback shares one camera command");
  Time.Frame++;Run("MzRunAim");Run("MzSilent",shotLocal,shotLocal.AHIECPJOJOL);
  Check(shotLocal.AimCalls==idleBodyCalls+2,"following frame updates once across actual main and weapon paths");
  shotMatch.Players.Remove(shotTarget);Camera.main=savedBodyCamera;Set("MzAimThroughWalls",savedBodyWalls);Set("MzAimActivation",savedBodyActivation);Set("MzAimRangeMode",savedBodyRange);Run("MzResetAim");
  Run("MzSelectAim",6);Set("MzAimTarget",shotTarget);Set("MzAimMatch",shotMatch);Set("MzAimStamp",Time.Now);Run("MzBodySyncShot",shotLocal);Check(Math.Abs(shotLocal.AHIECPJOJOL.DMHAABEHJFF.x-expectedDirection.x)<.0001f,"Chest mode synchronizes actual shot direction too");Run("MzResetAim");
  Run("MzSelectAim",0);COW.GameFacade.Match=null;COW.GameFacade.Local=null;
  var knocked=Enemy();knocked.Downed=true;Set("MzIgnoreKnock",true);Check(!(bool)Run("MzAimTargetAllowed",knocked),"knocked target rejected when enabled");Set("MzIgnoreKnock",false);Check((bool)Run("MzAimTargetAllowed",knocked),"knocked target accepted when disabled");Set("MzIgnoreKnock",true);
  Check((bool)Run("MzEnemy",knocked),"knock filter does not suppress ESP");
  CompactQuickChecks(args);
  FovDylibChecks();
  EspReferenceChecks(args);
  Set("MzOpen",true);Set("MzOpenAnim",1f);Frame(EventType.Repaint);
  Check(840*Get<float>("MzScaleX")<Screen.width&&440*Get<float>("MzScaleY")<Screen.height&&Get<float>("MzScaleX")==Get<float>("MzScaleY"),"menu is compact and preserves aspect ratio");
  for(int n=0;n<6;n++){Set("MzOpen",true);Set("MzOpenAnim",1f);Frame(EventType.Repaint);Click(Get<float>("MzPanelX")+40,Get<float>("MzPanelY")+66+n*60+20);Check(Get<int>("MzTab")==n,"scaled sidebar receives touch "+n);}
  Set("MzTab",5);Set("MzOpen",true);Set("MzOpenAnim",1f);Frame(EventType.Repaint);
  Check(GUI.Calls.Any(d=>d.Text=="Thông tin")&&GUI.Calls.Any(d=>d.Text=="https://t.me/HdoanDev")&&GUI.Calls.Any(d=>d.Text=="0334425341"),"Information tab shows requested contacts");
  NativePng(Path.Combine(Path.GetDirectoryName(args[0]),"HDOAN-INFORMATION.png"));
  Set("MzTab",0);Frame(EventType.Repaint);NativePng(Path.Combine(Path.GetDirectoryName(args[0]),"HDOAN-MENU.png"));
  Time.Now=99.9f;Run("MzLicensePoll");Check(Get<object>("MzAuthRequest")==null,"no early renew");
  Time.Now=100;Set("MzOpen",false);Run("MzLicensePoll");request=Get<UnityWebRequest>("MzAuthRequest");Check(request!=null&&request.Url.EndsWith("/api/v1/renew")&&!request.Body.Contains("license_key")&&!Get<bool>("MzOpen"),"renew runs silently without sending key again");
  AuthReply(200,AuthSuccess());Check((bool)Run("MzAuthorized"),"renew succeeds");
  Time.Now=190;Run("MzLicensePoll");AuthReply(403,"{\"error\":\"key_expired\"}");Check(!(bool)Run("MzAuthorized")&&!Get<bool>("MzOpen")&&Get<string>("MzLicenseMessage").Contains("hết hạn"),"expiry locks features and reports reason without expanding menu");
  COW.GameFacade.Match=new COW.GamePlay.HGLGCJPLLHH();COW.GameFacade.Local=Enemy(0);Frame(EventType.Repaint);
  Check(GUI.Calls.Any(d=>d.Text!=null&&d.Text.Contains("hết hạn"))&&!Get<bool>("MzOpen"),"expired key reason appears in compact panel without feature menu");Check(GUI.Calls.Any(d=>d.Text=="Nhấn để nhập key…"),"key expiry exposes the input field");
  NativePng(Path.Combine(Path.GetDirectoryName(args[0]),"HDOAN-LOCKED.png"));COW.GameFacade.Match=null;COW.GameFacade.Local=null;
  Run("MzFirebaseLogin","WRONGKEY123");AuthReply(403,"{\"error\":\"key_mismatch\"}");Check(!(bool)Run("MzAuthorized")&&Get<string>("MzLicenseMessage").Contains("không khớp"),"wrong key denied");
  Run("MzFirebaseLogin","VALIDKEY123");AuthReply(200,AuthSuccess());Time.Now=311;Run("MzLicensePoll");Check(!(bool)Run("MzAuthorized"),"network cannot extend expired lease");
  Check(Get<string>("MzAuthCode")=="lease_expired","expiry code survives getters polling before OnGUI");
  Check(Get<bool[]>("MzSwitch").All(v=>!v),"all function toggles cleared on expiry");
  Run("MzFirebaseLogin","VALIDKEY123");AuthReply(200,AuthSuccess());
  Get<bool[]>("MzSwitch")[0]=true;Get<bool[]>("MzSwitch")[13]=true;Time.Now+=90;Run("MzLicensePoll");AuthReply(503,"{\"error\":\"provider_unavailable\",\"request_id\":\"fixture-ref\"}");
  Check(!(bool)Run("MzAuthorized")&&Get<bool[]>("MzSwitch").All(v=>!v)&&Get<string>("MzAuthCode")=="provider_unavailable"&&Get<long>("MzAuthHttp")==503,"503 stops every feature immediately without accusing the key");
  Frame(EventType.Repaint);Check(GUI.Calls.Any(d=>d.Text==null&&Math.Abs(d.Rect.width-840*Get<float>("MzScale"))<.1f&&Math.Abs(d.Rect.height-440*Get<float>("MzScale"))<.1f&&d.Color.r==0&&d.Color.g==0&&d.Color.b==0&&d.Color.a==1),"black error panel uses original menu size");
  Check(GUI.Calls.Any(d=>d.Text!=null&&d.Text.Contains("provider_unavailable"))&&!GUI.Calls.Any(d=>d.Text=="ESP"||d.Text=="AIM"),"only KEY and exact error remain visible");
  Check(!GUI.Calls.Any(d=>d.Text!=null&&d.Text.Contains("Nhấn để nhập key")),"server failure shows no key entry field");
  Run("MzSharedKeyboard");Check(Get<TouchScreenKeyboard>("MzFirebaseKeyboard")==null,"server error cannot open key input");
  Check((bool)Run("MzAuthCanRetry"),"verified session can retry a temporary server failure");Run("MzAuthTryAgain");Check(Get<UnityWebRequest>("MzAuthRequest")!=null&&!(bool)Run("MzAuthorized"),"retry sends network request while keeping features locked");AuthReply(503,"{\"error\":\"provider_unavailable\"}");
  NativePng(Path.Combine(Path.GetDirectoryName(args[0]),"HDOAN-SERVER-LOCKED.png"));
  Run("MzFirebaseLogin","VALIDKEY123");AuthReply(403,"{\"error\":\"session_unknown\"}");Check(!(bool)Run("MzAuthorized")&&Get<string>("MzAuthCode")=="session_unknown","missing session still denies without calling it a key error");
  Run("MzFirebaseLogin","VALIDKEY123");AuthReply(200,AuthSuccess());Check((bool)Run("MzAuthorized")&&!File.Exists(Path.Combine(folder,"Assembly-CSharp-patch.bytes")),"valid key activates while the patch file is absent");
  Time.Now+=90;Run("MzLicensePoll");Check(Get<UnityWebRequest>("MzAuthRequest")!=null&&!Get<UnityWebRequest>("MzAuthRequest").Body.Contains("payload_sha256"),"90-second renewal does not read or send a patch digest");
  AuthReply(200,AuthSuccess().Replace("\"ok\":true","\"payload_sha256\":\"ignored-legacy-field\",\"ok\":true"));Check((bool)Run("MzAuthorized"),"an extra legacy hash field cannot lock the menu");
  Set("MzFov",247f);Get<bool[]>("MzSwitch")[0]=true;Run("MzSettingsSave");
  string retainedPath=Path.Combine(folder,"HDOAN.menu-state.json"),retainedState=File.ReadAllText(retainedPath),retainedPrefs=PlayerPrefs.GetString((string)Run("MzSettingsKey"),"");
  Check(retainedState.Contains("VALIDKEY123"),"successful activation persists key and settings");
  Run("MzAuthFail","provider_unavailable",503L);Run("MzSettingsSave");
  Check(File.ReadAllText(retainedPath)==retainedState&&PlayerPrefs.GetString((string)Run("MzSettingsKey"),"")==retainedPrefs,"locked feature switches cannot overwrite saved settings");
  Run("MzFirebaseLogin","VALIDKEY123");AuthReply(200,AuthSuccess());
  Check(Get<bool[]>("MzSwitch")[0]&&Get<float>("MzFov")==247f,"reauthorization restores saved settings only after valid lease");
  File.Delete(Path.Combine(folder,"localConfig.json"));File.Delete(retainedPath);
  Time.Now+=90;Run("MzLicensePoll");AuthReply(200,AuthSuccess());
  Check((bool)Run("MzAuthorized")&&Get<bool[]>("MzSwitch")[0],"loaded menu keeps its RAM bootstrap and lease after Uninject removes config and key files");
  File.WriteAllText(retainedPath,retainedState);File.WriteAllText(Path.Combine(folder,"localConfig.json"),"{\"testCodePatch\":true,\"hdoanBootstrap\":\""+bootstrap+"\"}");
  Run("MzLicenseInit");Check(!(bool)Run("MzAuthorized")&&Get<UnityWebRequest>("MzAuthRequest")!=null&&Get<UnityWebRequest>("MzAuthRequest").Body.Contains("VALIDKEY123"),"restored key automatically requests new authorization after reinject");
  Run("MzSettingsSave");Check(File.ReadAllText(retainedPath)==retainedState,"startup lock preserves restored settings file");AuthReply(200,AuthSuccess());
  Check((bool)Run("MzAuthorized")&&Get<bool[]>("MzSwitch")[0]&&Get<float>("MzFov")==247f,"reinject restores key and setting without granting offline rights");
  Run("MzFirebaseLogin","WRONGKEY123");AuthReply(403,"{\"error\":\"key_mismatch\"}");Check(!(bool)Run("MzAuthorized")&&Get<bool[]>("MzSwitch").All(v=>!v),"removing SHA does not bypass a wrong key");
  Console.WriteLine("PASS: key lease without patch hashing, compact UI and quick aim: "+(Checks-before)+" actual IFix VM checks.");
 }finally{Application.PersistentPath=null;Directory.Delete(folder,true);}
 }
}
