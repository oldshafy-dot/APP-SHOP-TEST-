using System;using System.IO;using System.Collections.Generic;using COW;using COW.GamePlay;using UnityEngine;
unsafe static partial class MizzeRuntimeTest {
 static GameObject ReferenceFxModel(string name){var root=new GameObject(name);root.transform.gameObject=root;var child=new GameObject("Effect");child.transform.gameObject=child;child.transform.Parent=root.transform;root.transform.Children.Add(child.transform);return root;}
 static void ReferenceFxTick(){Time.Now+=.5f;Time.Frame++;Run("MzReferenceFxTick");}
 static void NativeR1451ReferenceChecks(string[] args){
  int before=Checks;Player local,enemy;R11Setup(out local,out enemy);enemy.HitFlyId=456;Run("MzCosInit");var c=CollectionDataManager.instance;var gm=OLNGGBOMAAE.instance;
  gm.Weapons[10]=new JLKLCBKGBAO{Id=10,ENDGMIAMJMJ=110,PMPCPJMKEAD=new MzDefaultItemDouble()};c.Skins[110]=new WeaponSkinData{iID=110,WeaponID=10};
  c.Skins[1000]=new WeaponSkinData{iID=1000,WeaponID=10,SkinLevel=7,inGameRes3P=700,ParticleRes=701,SecondaryParticle=702,IngameHitEffect=703,Announcement=1,AnnouncementType=704};
  var hit=new HitFxPipelineDouble{HitEffect=12};var gun=new LLKBKJNHFAO{Owner=local,Base=gm.Weapons[10],SkinId=0,HitPipeline=hit,ODFDGMOCJLL=77,HeldModel=ReferenceFxModel("held"),SecondaryModel=ReferenceFxModel("dual"),Ammo=18,NativeDamage=42};local.Weapon=gun;local.RenderInventory=new RenderInventoryDouble{Weapons=new[]{gun}};local.OutfitAvatar=new AvatarManager{AvatarId=123};local.OutfitAvatar.BackModels[77]=ReferenceFxModel("back");
  Run("MzCosRefresh");CosDrain();Run("MzCosChoose",2,0);ReferenceFxTick();
  Check(GCommon.ResourceManager.Creates==3&&hit.HitEffect==703,"reference particle attachments cover primary, secondary and back models and use the real native hit resource field");
  int creates=GCommon.ResourceManager.Creates;for(int i=0;i<20;i++)ReferenceFxTick();Check(GCommon.ResourceManager.Creates==creates,"stable reference FX does not clone repeatedly");
  var prior=local.OutfitAvatar.BackModels[77];local.OutfitAvatar.BackModels[77]=ReferenceFxModel("back-after-swap");ReferenceFxTick();Check(GCommon.ResourceManager.Creates==creates+1,"a recycled back model gets its own effect once");
  var controller=new UIHudKillNotificationController();var note=new PendingNotification{WeaponID=10,KillerId=local.PlayerID,InfoType=0};Run("AddPendingNotificationToQueue",controller,note);Check(note.SkinItemId==1000&&controller.Skinned==1&&controller.Regular==0,"actual local kill presentation routes selected skin into the native skinned notification queue");
  var remote=new PendingNotification{WeaponID=10,KillerId=enemy.PlayerID,InfoType=0};Run("AddPendingNotificationToQueue",controller,remote);Check(remote.SkinItemId==0&&controller.Regular==1,"other players are not assigned our cosmetic kill notice");
  var genuine=new PendingNotification{WeaponID=10,SkinItemId=9000,KillerId=local.PlayerID,InfoType=0};Run("AddPendingNotificationToQueue",controller,genuine);Check(genuine.SkinItemId==9000,"native genuine kill skin remains unchanged");
  controller.OnlySelf=true;remote.SkinItemId=9000;Run("AddPendingNotificationToQueue",controller,remote);Check(controller.Regular==2,"only-self native notification policy remains intact");
  Run("MzCosToggle",2);ReferenceFxTick();Check(hit.HitEffect==12&&Get<object>("MzHitFxOwner")==null,"turning off restores the original hit resource");
  Check(gun.SkinId==0&&gun.Ammo==18&&gun.NativeDamage==42,"reference FX makes no weapon identity/ammo/damage changes");
  gm.Weapons[1]=new JLKLCBKGBAO{Id=1,PMPCPJMKEAD=new MzDefaultItemDouble()};c.Skins[3000]=new WeaponSkinData{iID=3000,WeaponID=1,SkinLevel=5,inGameRes3P=900,SecondaryMesh=901,FireEffect=902,SecondFireEffect=903,PrimaryFireSound=904,SecondFireSound=905};c.Skins[4000]=new WeaponSkinData{iID=4000,WeaponID=1,SkinLevel=5,inGameRes3P=910,SecondaryMesh=911,FireEffect=912,SecondFireEffect=913,PrimaryFireSound=914,SecondFireSound=915};
  Run("MzCosRefresh");CosDrain();Set("MzFistHand",2);Run("MzCosChoose",3,0);Set("MzFistHand",1);Run("MzCosChoose",3,1);VisualTick();var props=(AvatarPropManager)Get<object>("MzFistProps");
  Check(Get<uint>("MzFistRightChoice")==3000&&Get<uint>("MzFistLeftChoice")==4000&&props.Right==900&&props.Left==911,"left and right selectors build their independent skin models");
  var fistWeapon=new LLKBKJNHFAO{Owner=local,Base=gm.Weapons[1],SkinId=0};local.Weapon=fistWeapon;VisualTick();var mixed=(WeaponSkinData)Run("AODNHLEDDMK",fistWeapon);
  Check(mixed!=c.Skins[3000]&&mixed.FireEffect==902&&mixed.SecondFireEffect==913&&mixed.SecondFireSound==915,"native fist event metadata combines right primary with the chosen left secondary effects/audio");
  Check(c.Skins[3000].SecondFireEffect==903&&c.Skins[3000].SecondFireSound==905,"per-hand mixture never mutates the shared source skin record");
  Check(fistWeapon.PrimaryAudio==904&&fistWeapon.SecondaryAudio==915,"native audio caches follow the independent right/left choices");
  Set("MzFistRightChoice",0U);Set("MzFistLeftChoice",0U);Run("MzFistHandsLoad");Check(Get<uint>("MzFistRightChoice")==3000&&Get<uint>("MzFistLeftChoice")==4000,"separate hand choices survive preference reload");
  GameFacade.Match=null;GameFacade.Local=null;var lobby=new UIMaleAvatar{State=new UIAvatarState{AvatarID=444,IsLocalAvatar=true},Hand=3000};var oldLobbyLeft=new MzFistVisibilityDouble();lobby.NativeProps=new MzFistNativeManagerDouble{m_PropSecondaryWeapon=oldLobbyLeft};UIMaleAvatar.Local=lobby;VisualTick();props=(AvatarPropManager)Get<object>("MzFistProps");Check(props!=null&&props.Right==900&&props.Left==911,"independent left selection is also built when the lobby already holds the selected right skin");Check(!oldLobbyLeft.Active,"a rendered mixed lobby hand suppresses the previous native left glove");Run("MzCosToggle",3);Check(oldLobbyLeft.Active,"turning mixed fists off restores the native lobby left glove");
  GameFacade.Match=new HGLGCJPLLHH();GameFacade.Local=local;
  Set("MzFistHand",0);Run("MzCosChoose",3,0);VisualTick();Check(Get<uint>("MzFistRightChoice")==3000&&Get<uint>("MzFistLeftChoice")==3000,"both-hands selection intentionally updates both choices");
  Set("MzChooseLanguage",false);Set("MzOpen",true);Set("MzOpenAnim",1f);Set("MzTab",6);Set("MzTabAnim",6f);Set("MzSkinCategory",1);Frame(EventType.Repaint);
  float px=Get<float>("MzPanelX")+104,py=Get<float>("MzPanelY")+80;
  Click(px+176,py+40);Frame(EventType.Repaint);Check(Get<int>("MzFistHand")==1,"actual pointer selects left-hand category");Click(px+90,py+92+35+15);VisualTick();Check(Get<uint>("MzFistLeftChoice")==4000&&Get<uint>("MzFistRightChoice")==3000,"actual left-hand skin row changes only the left choice");
  Frame(EventType.Repaint);NativePng(Path.Combine(Path.GetDirectoryName(args[0]),"preview-independent-fists-r1451.png"));
  File.WriteAllText(Path.Combine(Path.GetDirectoryName(args[0]),"native-r1451-reference-checks.json"),new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(new{checks=Checks-before,actualVm=true,independentHands=true,referenceHeldAndBackParticle=true,referenceHitPipeline=true,nativeKillNotificationQueue=true,physicalDeviceVerified=false}));Console.WriteLine("PASS: R14.51 "+(Checks-before)+" reference FX and independent hands checks.");
 }
}
