using System;using System.IO;using System.Linq;using System.Collections;using System.Collections.Generic;using COW;using COW.GamePlay;using UnityEngine;
public struct ResourceValidityR53 {public int Value;public bool IsValid {get{return Value>0&&Value!=99;}}}
unsafe static partial class MizzeRuntimeTest {
 static void R53Cull(){Time.Frame++;Time.Now+=.016f;R11Before(Camera.main);}
 static void R53Aim(){Time.Frame++;Time.Now+=.02f;Run("MzRunAim");}
 static void NativeR1453Checks(string[] args) {
  int before=Checks;Player local,enemy;R11Setup(out local,out enemy);Run("MzCosInit");var c=CollectionDataManager.instance;var gm=OLNGGBOMAAE.instance;
  gm.Weapons[1]=new JLKLCBKGBAO{Id=1,PMPCPJMKEAD=new MzDefaultItemDouble()};var fist=new WeaponSkinData{iID=3000,WeaponID=1,SkinLevel=5,inGameRes3P=900,SecondaryMesh=901};c.Skins[3000]=fist;
  local.DualRightBone=new GameObject("r53-right").transform;local.DualLeftBone=new GameObject("r53-left").transform;local.OutfitAvatar=new AvatarManager{AvatarId=123,Ready=false};
  local.Weapon=new LLKBKJNHFAO{Owner=local,Base=gm.Weapons[1]};Run("MzCosRefresh");CosDrain();Run("MzCosChoose",3,0);
  UIModelAvatar.Ready=false;var pending=new List<DownloadResourceDouble>{new DownloadResourceDouble{Recipe=1,Part=99}};
  Set("MzSkinAssetJobs",new Hashtable{{3000U,new object[]{fist,GCommon.UIModelManager.OptionalDownloads,pending,true,false,0,Time.Now+120}}});VisualTick();
  var right=Get<GameObject>("MzDualRight");var left=Get<GameObject>("MzDualLeft");
  Check(right!=null&&left!=null,"both hand models load even while unrelated optional FX remain pending");
  Check(!(bool)Run("MzSkinAssetsReady",fist)&&pending.Count==1,"the optional resource job is actually still pending rather than bypassed in the fixture");
  Check(!(bool)Run("MzAppearanceReady",local.OutfitAvatar),"independent hand bones work while the unrelated UMA readiness flag is false");
  Check(left.transform.localRotation.y==1&&left.transform.localRotation.w==0&&left.transform.Parent==local.DualLeftBone,"the supplied module's left bone and Y180 pose are retained");
  Check(!(bool)Run("MzDualResource",new ResourceValidityR53{Value=99})&&(bool)Run("MzDualResource",new ResourceValidityR53{Value=12}),"native-style IsValid wins over a nonzero boxed resource value");
  int observer=0;Camera.CameraCallback other=delegate(Camera camera){observer++;};Camera.onPreCull=other;Run("MzCosmeticRenderTick");Check(Get<bool>("MzCosRenderBound")&&Camera.onPreCull.GetInvocationList().Length==2,"cosmetic pre-cull listener is registered alongside the existing listener");
  int creates=GCommon.ResourceManager.Creates,reads=GCommon.UIModelManager.OptionalDownloads.ReadChecks;
  bool all=true;for(int i=0;i<120;i++){
   right.SetActive(false);left.SetActive(false);left.transform.localRotation=new Quaternion{x=1};foreach(var renderer in left.GetComponentsInChildren(typeof(Renderer),true).Cast<Renderer>())renderer.enabled=false;
   R53Cull();all=all&&right.activeSelf&&left.activeSelf&&left.transform.localRotation.y==1&&left.GetComponentsInChildren(typeof(Renderer),true).Cast<Renderer>().Any(x=>x.enabled);
  }
  Check(all,"120 native visibility/LOD resets are repaired before each camera frame without waiting for the half-second GUI timer");
  Check(GCommon.ResourceManager.Creates==creates&&GCommon.UIModelManager.OptionalDownloads.ReadChecks==reads,"stable pre-cull repair performs no model creation or download polling");
  left.SetActive(false);Time.Frame++;R11Before(new Camera{gameObject=new GameObject("secondary-r53")});Check(!left.activeSelf,"secondary cameras cannot apply cosmetic state");R11Before(Camera.main);Check(left.activeSelf,"the main camera can still repair that same frame");
  var oldLeft=left;local.DualLeftBone=new GameObject("r53-new-left").transform;Time.Now+=.3f;R53Cull();left=Get<GameObject>("MzDualLeft");right=Get<GameObject>("MzDualRight");Check(oldLeft.Destroyed&&left!=null&&left.transform.Parent==local.DualLeftBone,"bone replacement is rebound by the camera path without a GUI repaint");
  UIModelAvatar.Ready=true;
  gm.Weapons[10]=new JLKLCBKGBAO{Id=10,PMPCPJMKEAD=new MzDefaultItemDouble()};c.Skins[1000]=new WeaponSkinData{iID=1000,WeaponID=10,SkinLevel=7,inGameRes3P=700,BackRes=710};
  var gun=new LLKBKJNHFAO{Owner=local,Base=gm.Weapons[10],ODFDGMOCJLL=77,Ammo=31,NativeDamage=42};local.RenderInventory=new RenderInventoryDouble{Weapons=new[]{gun,local.Weapon}};
  var native=ReferenceFxModel("r53-back");var nativeRenderer=new MeshRenderer{gameObject=native,enabled=true};native.Components.Add(nativeRenderer);local.OutfitAvatar.BackModels[77]=native;
  Run("MzCosRefresh");CosDrain();Run("MzCosChoose",2,0);VisualTick();var rows=Get<Hashtable>("MzBackSkinRows");var clone=(GameObject)((object[])rows[gun])[1];creates=GCommon.ResourceManager.Creates;
  var lodObject=new GameObject("r53-new-lod");lodObject.transform.gameObject=lodObject;lodObject.transform.Parent=native.transform;native.transform.Children.Add(lodObject.transform);var lod=new MeshRenderer{gameObject=lodObject,enabled=true};lodObject.Components.Add(lod);
  all=true;for(int i=0;i<120;i++){
   clone.SetActive(false);nativeRenderer.enabled=true;lod.enabled=true;R53Cull();all=all&&!nativeRenderer.enabled&&!lod.enabled&&clone.activeSelf&&clone.GetComponentsInChildren(typeof(Renderer),true).Cast<Renderer>().All(x=>x.enabled);
  }
  Check(all,"native and newly added LOD meshes are hidden before every frame while our selected back skin stays enabled");
  Check(GCommon.ResourceManager.Creates==creates,"120 back visibility resets never recreate a stable back prefab");
  var inventory=local.RenderInventory;local.RenderInventory=null;Run("MzBackSkinTick",local);Check(rows.Count==1&&!clone.Destroyed,"temporary unavailable inventory cannot destroy the selected back skin");local.RenderInventory=inventory;
  var previousInventory=inventory.Weapons;inventory.Weapons=new[]{local.Weapon};Run("MzBackSkinTick",local);Time.Now+=.1f;Run("MzBackSkinTick",local);Check(rows.Count==1&&!clone.Destroyed,"one transient empty inventory interval retains the back skin");inventory.Weapons=previousInventory;Run("MzBackSkinTick",local);
  local.OutfitAvatar.BackModels.Remove(77);R53Cull();Check(rows.Count==1&&!clone.Destroyed,"a temporary native back-cache miss retains the old owned model");
  var replacement=ReferenceFxModel("r53-back-recycled");var replacementRenderer=new MeshRenderer{gameObject=replacement,enabled=true};replacement.Components.Add(replacementRenderer);local.OutfitAvatar.BackModels[77]=replacement;R53Cull();
  var newClone=(GameObject)((object[])rows[gun])[1];Check(clone.Destroyed&&newClone!=clone&&!replacementRenderer.enabled&&nativeRenderer.enabled&&lod.enabled,"a recycled back socket is replaced before rendering and old native meshes are restored");
  Check(gun.SkinId==0&&gun.Ammo==31&&gun.NativeDamage==42,"camera repair never alters gun identity, ammunition or damage");
  Run("MzCosToggle",2);Run("MzCosToggle",3);Run("MzCosmeticRenderTick");Check(rows.Count==0&&Get<GameObject>("MzDualLeft")==null&&Camera.onPreCull==other,"disabling cosmetics removes only owned models and its own callback");
  Check(observer>=240,"preexisting camera listeners still execute throughout cosmetic maintenance");Camera.onPreCull=null;
  // Real VM aim execution: head/neck, idle, cover, firing, failure and preferences.
  Run("MzSelectAim",1);Run("MzAimActivationSet",0);local.Firing=false;int turns=local.AimCalls;R53Aim();Check(local.AimCalls==turns,"existing fire-only preference remains available");
  Run("MzAimActivationSet",1);R53Aim();Check(local.AimCalls==turns+1,"always-head mode rotates to an in-FOV enemy without requiring a shot");
  Run("MzSelectAim",2);R53Aim();Check(Get<Player>("MzAimTarget")==enemy&&Vector3.Distance(Get<Vector3>("MzAimPoint"),enemy.NeckBone.position)<.001f,"always-neck mode uses the real neck bone rather than relabeling head aim");
  Run("MzAimActivationSet",2);turns=local.AimCalls;local.Firing=false;Physics.TestHits=new[]{new RaycastHit{collider=new Collider{gameObject=new GameObject("r53-wall")},distance=1}};R53Aim();Check(local.AimCalls==turns,"behind-cover mode stays idle until firing");
  local.Firing=true;R53Aim();Check(local.AimCalls==turns,"covered enemy cannot activate neck pinning");turns=local.AimCalls;
  Physics.TestHits=null;R53Aim();Check(local.AimCalls==turns+1&&Get<Player>("MzAimTarget")==enemy,"a visible firing target can activate neck aim");turns=local.AimCalls;
  Physics.Query=delegate{throw new Exception("physics unavailable");};R53Aim();Check(local.AimCalls==turns,"unavailable physics cannot be mistaken for a wall");Physics.Query=null;
  Physics.TestHits=new[]{new RaycastHit{collider=new Collider{gameObject=new GameObject("r53-wall-2")},distance=1}};Run("MzSelectAim",1);R53Aim();Check(local.AimCalls==turns,"the selectable head bone also rejects cover");Physics.TestHits=null;R53Aim();Check(local.AimCalls==turns+1&&Vector3.Distance(Get<Vector3>("MzAimPoint"),enemy.GetHeadTF().position)<.001f,"visible head targeting still works");
  Run("MzAimActivationSet",1);Set("MzAimActivation",0);Run("MzAimActivationLoad");Check(Get<int>("MzAimActivation")==1,"activation preference reloads independently without changing credentials");
  Run("MzSelectAim",0);turns=local.AimCalls;R53Aim();Check(local.AimCalls==turns,"always preference does not activate an unselected aim feature");
  Run("MzSelectAim",2);Run("MzAimActivationSet",2);Set("MzOpen",true);Set("MzOpenAnim",1f);Set("MzChooseLanguage",false);Set("MzTab",1);Set("MzTabAnim",1f);Frame(EventType.Repaint);Get<float[]>("MzScroll")[1]=0;Get<float[]>("MzScrollTarget")[1]=0;Frame(EventType.Repaint);
  Check(GUI.Calls.Any(x=>x.Text=="Đầu / cổ: Khi bắn · không xuyên tường"),"activation selector is visible in the actual scrollable AIM interface");NativePng(Path.Combine(Path.GetDirectoryName(args[0]),"preview-aim-activation-r1453.png"));
  Physics.TestHits=null;Run("MzAimActivationSet",0);Run("MzSelectAim",0);
  File.WriteAllText(Path.Combine(Path.GetDirectoryName(args[0]),"native-r1453-checks.json"),new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(new{checks=Checks-before,actualVm=true,preCullVisibilityResets=240,unrelatedFxDoNotBlockHands=true,recursiveNativeLodFixture=true,selectableHeadNeckConditions=true,physicalDeviceVerified=false}));Console.WriteLine("PASS: R14.53 "+(Checks-before)+" camera, partial-resource, back LOD and aim condition checks.");
 }
}
