using System;using System.IO;using System.Collections;using System.Collections.Generic;using UnityEngine;using COW;using COW.GamePlay;
unsafe static partial class MizzeRuntimeTest {
 static void NativeR1452Checks(string[] args) {
  int before=Checks;Player local,enemy;R11Setup(out local,out enemy);Run("MzCosInit");var c=CollectionDataManager.instance;var gm=OLNGGBOMAAE.instance;GCommon.ResourceManager.IncludeEffectSocket=true;
  gm.Weapons[1]=new JLKLCBKGBAO{Id=1,PMPCPJMKEAD=new MzDefaultItemDouble()};
  c.Skins[3000]=new WeaponSkinData{iID=3000,WeaponID=1,inGameRes3P=900,SecondaryMesh=901,ParticleRes=902,SecondaryParticle=903,SkinLevel=5};
  c.Skins[4000]=new WeaponSkinData{iID=4000,WeaponID=1,inGameRes3P=910,SecondaryMesh=0,SkinLevel=5};
  local.DualRightBone=new GameObject("right-bone").transform;local.DualLeftBone=new GameObject("left-bone").transform;local.OutfitAvatar=new AvatarManager{AvatarId=123};
  local.Weapon=new LLKBKJNHFAO{Owner=local,Base=gm.Weapons[1]};Run("MzCosRefresh");CosDrain();Run("MzCosChoose",3,0);VisualTick();
  var right=Get<GameObject>("MzDualRight");var left=Get<GameObject>("MzDualLeft");
  Check(right!=null&&left!=null&&right!=left,"ported direct fist path creates two independent owned models");
  Check(right.transform.Parent==local.DualRightBone&&left.transform.Parent==local.DualLeftBone,"separate native getter-only hand bones own the pair");
  Check(GCommon.ResourceManager.Loaded.Contains(900)&&GCommon.ResourceManager.Loaded.Contains(901),"distinct genuine primary and secondary resources are loaded");
  Check(left.transform.localRotation.y==1&&left.transform.localRotation.w==0&&right.transform.localRotation.w==1,"left uses fixed Y180 while right stays identity");
  Check(Get<object>("MzDualRightParticle")!=null&&Get<object>("MzDualLeftParticle")!=null&&GCommon.ResourceManager.Loaded.Contains(902)&&GCommon.ResourceManager.Loaded.Contains(903),"direct fists retain genuine ambient particle resources on both hands");
  Check(local.DualDummyReads==0&&Get<object>("MzFistProps")==null,"direct path never reads rotated dummy bone or creates a second prop manager");
  int creates=GCommon.ResourceManager.Creates;local.Weapon=new LLKBKJNHFAO{Owner=local,Base=new JLKLCBKGBAO{Id=10}};for(int i=0;i<10;i++)VisualTick();
  Check(GCommon.ResourceManager.Creates==creates&&right.activeInHierarchy&&left.activeInHierarchy,"drawing a gun and stable frames keep both fist instances");
  right.SetActive(false);left.SetActive(false);VisualTick();Check(right.activeInHierarchy&&left.activeInHierarchy,"native visibility changes cannot strand the owned pair inactive");
  left.transform.localRotation=new Quaternion{x=1};VisualTick();Check(left.transform.localRotation.y==1&&left.transform.localRotation.w==0,"Y180 is reapplied without a model rebuild");
  local.DualLeftBone=new GameObject("rebuilt-left-bone").transform;VisualTick();Check(right.Destroyed&&left.Destroyed&&Get<GameObject>("MzDualLeft").transform.Parent==local.DualLeftBone,"avatar bone replacement rebuilds both models on current bones");
  Set("MzFistHand",0);Run("MzCosChoose",3,1);VisualTick();right=Get<GameObject>("MzDualRight");left=Get<GameObject>("MzDualLeft");
  Check(left.transform.localScale.x<0&&right.transform.localScale.x>0,"a skin without secondary mesh gets a mirrored left instance");
  Set("MzFistHand",1);Run("MzCosChoose",3,0);VisualTick();Check(Get<GameObject>("MzDualRight").name=="FX-910"&&Get<GameObject>("MzDualLeft").name=="FX-901","independent left/right UI selections survive the direct renderer port");
  Run("MzCosToggle",3);Check(Get<GameObject>("MzDualRight")==null&&Get<GameObject>("MzDualLeft")==null,"mod off removes both models");
  GCommon.ResourceManager.FailResource=901;Set("MzFistHand",0);Run("MzCosChoose",3,0);VisualTick();
  Check(Get<GameObject>("MzDualRight")==null&&Get<GameObject>("MzDualLeft")==null&&Get<string>("MzFistStatus").StartsWith("F12"),"secondary load failure rolls back the primary model and reports F12");
  creates=GCommon.ResourceManager.Creates;Time.Now+=.51f;Run("MzSkinVisualTick");Check(GCommon.ResourceManager.Creates==creates,"partial load failure has a real retry delay");
  GCommon.ResourceManager.FailResource=0;Time.Now+=2.1f;VisualTick();Check(Get<GameObject>("MzDualRight")!=null&&Get<GameObject>("MzDualLeft")!=null,"the full pair recovers when assets arrive");
  right=Get<GameObject>("MzDualRight");left=Get<GameObject>("MzDualLeft");local.Downed=true;VisualTick();Check(right.Destroyed&&left.Destroyed,"dead/invalid actor cleanup destroys the pair");local.Downed=false;
  local.DualLeftFallback=local.DualLeftBone;local.DualLeftBone=null;VisualTick();Check(Get<GameObject>("MzDualLeft")!=null&&Get<GameObject>("MzDualLeft").transform.Parent==local.DualLeftFallback,"left weapon attachment fallback works without using the dummy");
  Set("MzLeaseDeadline",0f);VisualTick();Check(Get<GameObject>("MzDualRight")==null&&Get<GameObject>("MzDualLeft")==null,"authorization expiry cleans both attachments");Set("MzLeaseDeadline",100000f);Run("MzCosToggle",3);
  // The game's cached back object is deliberately still a plain gun. Only its mesh is replaced locally.
  gm.Weapons[10]=new JLKLCBKGBAO{Id=10,PMPCPJMKEAD=new MzDefaultItemDouble()};c.Skins[1000]=new WeaponSkinData{iID=1000,WeaponID=10,SkinLevel=7,inGameRes3P=700,BackRes=710};
  var back=ReferenceFxModel("native-plain-back");var renderer=new MeshRenderer{gameObject=back,enabled=true};back.Components.Add(renderer);
  var gun=new LLKBKJNHFAO{Owner=local,Base=gm.Weapons[10],ODFDGMOCJLL=77,Ammo=19,NativeDamage=42};local.Weapon=new LLKBKJNHFAO{Owner=local,Base=new JLKLCBKGBAO{Id=12}};local.RenderInventory=new RenderInventoryDouble{Weapons=new[]{gun,local.Weapon}};local.OutfitAvatar.BackModels[77]=back;
  Run("MzCosRefresh");CosDrain();Run("MzCosChoose",2,0);VisualTick();var rows=Get<Hashtable>("MzBackSkinRows");var row=(object[])rows[gun];
  Check(row!=null&&((GameObject)row[1]).name=="FX-710"&&((GameObject)row[1]).transform.Parent==back.transform,"holstered plain gun gets the selected native BackRes at its original socket");
  Check(!renderer.enabled&&back.activeInHierarchy,"original mesh hides while native socket/collider object remains active");
  creates=GCommon.ResourceManager.Creates;for(int i=0;i<30;i++)VisualTick();Check(GCommon.ResourceManager.Creates==creates,"stable back gun never recreates the cosmetic prefab");
  var clone=(GameObject)row[1];clone.SetActive(false);renderer.enabled=true;VisualTick();Check(clone.activeInHierarchy&&!renderer.enabled,"native renderer/visibility reset repairs the owned back model without a new instance");local.Weapon=gun;VisualTick();local.Weapon=new LLKBKJNHFAO{Owner=local,Base=new JLKLCBKGBAO{Id=12}};VisualTick();Check(!clone.Destroyed&&rows.Count==1,"switching held slot does not undo the holstered gun skin");
  var next=ReferenceFxModel("recycled-native-back");var nextRenderer=new MeshRenderer{gameObject=next,enabled=true};next.Components.Add(nextRenderer);local.OutfitAvatar.BackModels[77]=next;VisualTick();
  Check(clone.Destroyed&&renderer.enabled&&!nextRenderer.enabled&&rows.Count==1,"recycled native back object restores old renderers and rebinds the selected skin");
  Check(gun.SkinId==0&&gun.Base.ENDGMIAMJMJ==0&&gun.Ammo==19&&gun.NativeDamage==42,"back synchronization changes no identity, ammunition or damage");
  local.RenderInventory.Weapons=new[]{local.Weapon};VisualTick();VisualTick();Check(rows.Count==0&&nextRenderer.enabled,"dropping gun removes owned model and restores native mesh");
  local.RenderInventory.Weapons=new[]{gun};VisualTick();Run("MzCosToggle",2);Check(rows.Count==0&&nextRenderer.enabled,"turning gun mods off restores the complete back mesh");
  // A transient renderer list during asynchronous outfit construction must settle before repair.
  var clothes=new List<uint>{301,401,501};foreach(uint id in new uint[]{301,302,401,501})OutfitFixtureItem(id,(byte)(id/100));
  var avatar=new AvatarManager{AvatarId=789,RealRenderSemantics=true,HCKAJAKHCNJ=new UmaClothesDouble{Ids=new List<uint>(clothes)}};avatar.m_PAvatarData.IKPNCCINCCM=new List<uint>(clothes);local.OutfitAvatar=avatar;Run("MzCosRefresh");CosDrain();Run("MzOutfitPick",3);PersistFrames(3);
  var applied=new List<uint>(Get<List<uint>>("MzOutfitApplied"));int builds=avatar.Builds;
  avatar.HCKAJAKHCNJ.Ids=new List<uint>(clothes);PersistFrames(1);avatar.HCKAJAKHCNJ.Ids=new List<uint>(applied);PersistFrames(1);Check(avatar.Builds==builds,"one transient outfit mismatch never triggers a new build");
  avatar.HCKAJAKHCNJ.Ids=new List<uint>(clothes);PersistFrames(6);Check(avatar.Builds==builds+1&&avatar.Rendered.Contains(302),"stable reverted outfit gets a single delayed repair");
  builds=avatar.Builds;for(int i=0;i<30;i++){avatar.HCKAJAKHCNJ.Loading=true;PersistFrames(1);}Check(avatar.Builds==builds,"asynchronous UMA loading does not cause rebuild loops");avatar.HCKAJAKHCNJ.Loading=false;
  Set("MzOutfitRebindAttempts",3);Set("MzOutfitNextRebind",Time.Now);avatar.HCKAJAKHCNJ.Ids=new List<uint>(clothes);PersistFrames(6);Check(avatar.Builds>builds,"an earlier retry count of three no longer permanently disables outfit recovery");
  Run("MzOutfitRestore");Check(!local.DualRightBone.Destroyed&&!local.DualLeftFallback.Destroyed,"cleanup preserves original avatar bones");
  File.WriteAllText(Path.Combine(Path.GetDirectoryName(args[0]),"native-r1452-checks.json"),new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(new{checks=Checks-before,actualVm=true,directDualFists=true,fixedLeftY180=true,backSkinInstance=true,outfitSettling=true,phoneVerified=false}));Console.WriteLine("PASS: R14.52 "+(Checks-before)+" dual-fist, back model and outfit synchronization checks.");
 }
}
