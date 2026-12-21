using System;
using System.IO;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using COW;
using COW.GamePlay;
unsafe static partial class MizzeRuntimeTest {
 static void R43Render(){Time.Frame++;Time.Now+=.016f;R11Before(Camera.main);}
 static float R43SmoothFps(int fps){float error=20;for(int i=0;i<fps;i++){var v=(Vector2)Run("MzMagnetSmooth",100f,0f,error,1f/fps);error-=v.x*100;}return error;}
 static void NativeR1443Checks(string[] args){
  int before=Checks;Player local,target;R11Setup(out local,out target);Run("MzCosInit");
  var clothes=new List<uint>{1101,301,401,501};foreach(uint id in new uint[]{1101,1102,301,302,401,402,501})OutfitFixtureItem(id,id>=1100?(byte)11:(byte)(id/100));
  CollectionDataManager.instance.Skins[99]=new WeaponSkinData{iID=99,WeaponID=99};Run("MzCosRefresh");CosDrain();
  local.OutfitAvatar=new AvatarManager{AvatarId=789,RealRenderSemantics=true,Ready=false,HCKAJAKHCNJ=new UmaClothesDouble{Ids=new List<uint>(clothes)}};
  var avatar=local.OutfitAvatar;avatar.m_PAvatarData.IKPNCCINCCM=new List<uint>(clothes);
  Check((bool)Run("MzAppearanceReady",avatar),"loaded UMA is usable while DynamicAvatarReady is false");
  Run("MzOutfitPick",3);PersistFrames(2);Check(avatar.Rendered!=null&&avatar.Rendered.Contains(302)&&!avatar.m_PAvatarData.IKPNCCINCCM.Contains(302),"actual render list changes while game-owned avatar data stays original");
  int builds=avatar.Builds;PersistFrames(60);Check(builds==1&&avatar.Builds==builds,"unchanged original profile cannot cause sixty repeated wardrobe rebuilds");
  avatar.HCKAJAKHCNJ.Loading=true;Check(!(bool)Run("MzAppearanceReady",avatar),"an asynchronously rebuilding UMA is not treated as ready");PersistFrames(3);Check(avatar.Builds==builds,"UMA loading leaves current clothes alone");avatar.HCKAJAKHCNJ.Loading=false;
  avatar.HCKAJAKHCNJ.Ids=new List<uint>(clothes);PersistFrames(3);Check(avatar.Builds==builds+1&&avatar.Rendered.Contains(302),"a real rendered-slot reset triggers one bounded repair");
  Run("MzOutfitRestore");Check(avatar.Rendered.Contains(301)&&!Get<bool[]>("MzCosEnabled")[1],"wardrobe restore uses original character clothing");
  var c=CollectionDataManager.instance;var gm=OLNGGBOMAAE.instance;
  for(uint i=0;i<2;i++){uint wid=10+i,id=110+i,skin=1000+i;gm.Weapons[wid]=new JLKLCBKGBAO{Id=wid,ENDGMIAMJMJ=id,PMPCPJMKEAD=new MzDefaultItemDouble{ItemID=wid,KPEDHHLFHOA=(int)wid}};c.Skins[id]=new WeaponSkinData{iID=id,WeaponID=wid,inGameRes3P=(int)wid};c.Skins[skin]=new WeaponSkinData{iID=skin,WeaponID=wid,SkinLevel=7,inGameRes3P=700+(int)i,inGameRes1P=800+(int)i,previewRes=900+(int)i,FireEffect=50+(int)i};}
  Run("MzCosRefresh");CosDrain();Run("MzCosChoose",2,0);Run("MzCosChoose",2,1);
  var a=new LLKBKJNHFAO{Owner=local,Base=new JLKLCBKGBAO{Id=10,ENDGMIAMJMJ=110,PMPCPJMKEAD=new MzDefaultItemDouble{KPEDHHLFHOA=10,DLMIEFLMLFP=10}},Visual=new WeaponSkinData{iID=110,WeaponID=10,inGameRes3P=10},Ammo=23,NativeDamage=40};
  var b=new LLKBKJNHFAO{Owner=local,Base=new JLKLCBKGBAO{Id=11,ENDGMIAMJMJ=111,PMPCPJMKEAD=new MzDefaultItemDouble{KPEDHHLFHOA=11,DLMIEFLMLFP=11}},Visual=new WeaponSkinData{iID=111,WeaponID=11,inGameRes3P=11},Ammo=25,NativeDamage=50};
  local.RenderInventory=new RenderInventoryDouble{Weapons=new[]{a,b}};local.Weapon=a;PersistFrames(3);
  Check(a.Base.PMPCPJMKEAD.KPEDHHLFHOA==700&&b.Base.PMPCPJMKEAD.KPEDHHLFHOA==701&&b.Visual.FireEffect==51,"both held and holstered inventory weapons receive their own chosen resources");
  local.Weapon=b;PersistFrames(3);Check(a.Base.PMPCPJMKEAD.KPEDHHLFHOA==700&&a.Visual.FireEffect==50,"switching to the second gun retains resources on the first gun");
  int weaponBuilds=avatar.WeaponRebuilds,backBuilds=avatar.BackRebuilds;PersistFrames(30);Check(avatar.WeaponRebuilds==weaponBuilds&&avatar.BackRebuilds==backBuilds,"steady inventory does not rebuild held or back mounts periodically");
  var oldCache=a.Visual;for(int i=0;i<60;i++){a.Visual=new WeaponSkinData{iID=110,WeaponID=10,inGameRes3P=10};PersistFrames(1);}Check(oldCache.inGameRes3P==10&&Get<Hashtable>("MzLiveBindings").Count==2&&avatar.WeaponRebuilds==weaponBuilds,"cache churn releases old resources with a two-weapon journal and no mesh rebuild loop");
  local.RenderInventory.Weapons=new[]{b};PersistFrames(1);Check(a.Base.PMPCPJMKEAD.KPEDHHLFHOA==10&&a.Visual.inGameRes3P==10&&b.Visual.inGameRes3P==701,"dropping a gun restores that gun while the remaining gun keeps its resources");
  Check(a.SkinId==0&&b.SkinId==0&&a.Ammo==23&&b.NativeDamage==50,"inventory rendering does not modify live IDs, ammo or damage");Run("MzCosToggle",2);Check(b.Visual.inGameRes3P==11&&Get<Hashtable>("MzLiveBindings").Count==0,"turning skin mods off restores and releases every live weapon binding");
  // Actual IFix delegate adaptation and native camera callback invocation.
  Check(!Get<bool>("MzMagnetRenderBound")&&Camera.onPreCull==null,"disabled Magnet has no camera subscription");
  target.Root.position=new Vector3(1.2f,-.5f,10);target.Head.Parent=target.Root;target.Head.localPosition=new Vector3(0,1.7f,0);local.Scoped=false;
  int otherCalls=0;Camera.CameraCallback other=delegate(Camera cam){otherCalls++;};Camera.onPreCull=other;
  Run("MzMagnetEnable",true);Run("MzMagnetTick");Check(Get<bool>("MzMagnetRenderBound")&&Camera.onPreCull.GetInvocationList().Length==2,"lazy reflected camera hook binds the VM delegate and preserves another listener");
  var start=target.Root.position;R43Render();Check(Vector3.Distance(start,target.Root.position)==0,"enabled but unscoped Magnet never moves another actor");
  local.Scoped=true;R43Render();var first=target.Root.position;Check(first.x<start.x&&first.y==start.y&&Vector3.Distance(first,start)<=8*.016f+.001f,"scope acquires the in-FOV actor with bounded horizontal movement and unchanged height");
  R11Before(Camera.main);Check(Vector3.Distance(first,target.Root.position)==0,"a repeated camera callback cannot advance a second step in one frame");
  var extra=new Camera{gameObject=new GameObject("secondary-camera")};Run("MzMagnetBeforeRender",extra);Check(Vector3.Distance(first,target.Root.position)==0,"secondary cameras cannot move the target");
  var second=Enemy(.1f);GameFacade.Match.Players.Add(second);R43Render();Check(System.Object.ReferenceEquals(Get<Player>("MzMagnetTarget"),target),"a closer actor entering FOV cannot steal the active lock");
  Camera.main.transform.rotation=new Quaternion{y=.1f,w=(float)Math.Sqrt(.99)};for(int i=0;i<90;i++)R43Render();Check(Vector3.Distance(target.Root.position,start)<=3.001f,"camera motion remains inside the configured horizontal anchor radius");
  var end=target.Root.position;local.Scoped=false;R43Render();Check(Vector3.Distance(end,target.Root.position)==0&&!Get<bool>("MzMagnetOwned"),"closing scope releases without writing an old position back");
  GameFacade.Match.Players.Remove(second);Camera.main.transform.rotation=new Quaternion{y=(float)Math.Sqrt(.5),w=(float)Math.Sqrt(.5)};target.Root.position=new Vector3(10,-.5f,-1.2f);local.Scoped=true;R43Render();var yaw=target.Root.position;Check(Get<bool>("MzMagnetOwned")&&!Get<bool>("MzMagnetBlocked")&&yaw.z>-1.2f&&Math.Abs(yaw.x-10)<.03f,"a camera facing world X smoothly corrects world Z instead of failing its X slope");
  target.Root.position+=new Vector3(3,0,0);var correction=target.Root.position;R43Render();Check(Get<bool>("MzMagnetBlocked")&&Vector3.Distance(correction,target.Root.position)==0,"a strong game position correction stops the burst without fighting or teleporting back");
  local.Scoped=false;R43Render();Check(!Get<bool>("MzMagnetBlocked"),"closing scope clears a corrected burst before reacquisition");
  local.Scoped=true;R43Render();target.HP=0;R43Render();Check(Get<bool>("MzMagnetBlocked")&&!Get<bool>("MzMagnetOwned"),"dead targets release the lock and wait for a new scope gesture");target.HP=100;
  Run("MzMagnetEnable",false);Check(Camera.onPreCull==other&&!Get<bool>("MzMagnetRenderBound"),"Magnet off removes only its own callback");
  Run("MzSelectAim",1);Run("MzMagnetEnable",true);Check((int)Run("MzAimMode")==0,"Magnet activation releases camera aim modes");Run("MzSelectAim",2);Check(!Get<bool>("MzMagnetEnabled"),"selecting camera aim turns Magnet off");
  var horizontal=(Vector2)Run("MzMagnetSmooth",0f,100f,100f,.016f);Check(horizontal.x==0&&horizontal.y>0&&horizontal.y<=.1281f,"smooth solver handles zero world-X slope with a speed cap");
  var invalid=(Vector2)Run("MzMagnetSmooth",float.NaN,0f,10f,.016f);Check(invalid.x==0&&invalid.y==0,"nonfinite derivatives cannot emit a coordinate write");
  Check(Math.Abs(R43SmoothFps(30)-R43SmoothFps(60))<.001f&&Math.Abs(R43SmoothFps(60)-R43SmoothFps(120))<.001f,"exponential smoothing converges consistently at 30, 60 and 120 FPS");
  // Preview uses the same native overlay renderer as the patch, with offline fixture actors.
  Camera.onPreCull=null;Camera.main.transform.rotation=new Quaternion{w=1};Camera.main.transform.position=new Vector3();GameFacade.Match.Players.Clear();
  var human=Enemy(-1.7f,1.6f,12);human.Nick="Mizze · Người chơi";var bot=Enemy(1.8f,1.6f,12);bot.Nick="Bot luyện tập";bot.IsClientBot=true;GameFacade.Match.Players.Add(human);GameFacade.Match.Players.Add(bot);
  var sw=Get<bool[]>("MzSwitch");Array.Clear(sw,0,sw.Length);foreach(int i in new[]{0,1,2,4,5,6,7,10})sw[i]=true;Set("MzOpen",false);GUI.Calls.Clear();GUI.color=new Color(1,1,1,1);GUI.contentColor=new Color(1,1,1,1);GUI.matrix=Matrix4x4.identity;Set("MzUiPaint",true);Render();Check(Get<int>("MzPeople")==1&&Get<int>("MzBots")==1&&GUI.Calls.Any(d=>d.Text=="NGƯỜI CHƠI")&&GUI.Calls.Any(d=>d.Text=="BOT"),"balanced counter retains distinct human and bot counts");
  Check(Get<int>("MzQuadCount")<=512&&Get<int>("MzCommandCount")<=512,"name plates, distance chips and ESP stay within fixed geometry budgets");NativePng(Path.Combine(Path.GetDirectoryName(args[0]),"preview-esp-r1443.png"));
  Set("MzOpen",true);Set("MzOpenAnim",1f);Set("MzTab",1);Set("MzTabAnim",1f);if(Get<float[]>("MzScroll")==null){Set("MzScroll",new float[2]);Set("MzScrollTarget",new float[2]);}Get<float[]>("MzScroll")[1]=0;Get<float[]>("MzScrollTarget")[1]=0;Frame(EventType.Repaint);Check(GUI.Calls.Any(d=>d.Text=="Aim Magnet · Kéo địch"),"AIM choices expose the scope Magnet row");NativePng(Path.Combine(Path.GetDirectoryName(args[0]),"preview-magnet-r1443.png"));
  File.WriteAllText(Path.Combine(Path.GetDirectoryName(args[0]),"native-r1443-checks.json"),new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(new{checks=Checks-before,actualVm=true,realNativeClothingSemantics=true,heldAndHolstered=true,cameraCallbackAdaptation=true,smoothXZ=true,serverPositionDamageVerified=false,physicalDeviceVerified=false}));Console.WriteLine("PASS: R14.43 "+(Checks-before)+" stability, inventory, Magnet and HUD checks.");
 }
}
