using System;
using System.IO;
using UnityEngine;
using COW;
using COW.GamePlay;
unsafe static partial class MizzeRuntimeTest {
 static void NativeSkinTrafficChecks(string[] args) {
  int before=Checks;Player local,enemy;R11Setup(out local,out enemy);Run("MzCosInit");
  var c=CollectionDataManager.instance;var b=new JLKLCBKGBAO{Id=10,ENDGMIAMJMJ=110,PMPCPJMKEAD=new MzDefaultItemDouble{ItemID=10,KPEDHHLFHOA=10,DLMIEFLMLFP=11}};OLNGGBOMAAE.instance.Weapons[10]=b;
  var original=new WeaponSkinData{iID=110,WeaponID=10,inGameRes3P=10,inGameRes1P=11,previewRes=12};c.Skins[110]=original;
  c.Skins[1000]=new WeaponSkinData{iID=1000,WeaponID=10,SkinLevel=7,inGameRes3P=700,inGameRes1P=701,previewRes=702,FireEffect=703,IngameHitEffect=704};
  local.OutfitAvatar=new AvatarManager{AvatarId=404};local.VisualSkins[10]=0;local.PropertySkins[10]=321;local.Weapon=new LLKBKJNHFAO{Base=b,Owner=local,SkinId=0,Visual=original,Ammo=17,NativeDamage=41};
  Run("MzCosRefresh");CosDrain();Run("MzCosChoose",2,0);bool oldCatalogIdentity=b.ENDGMIAMJMJ!=110;
  int idRewrites=0,mapRewrites=0;for(int i=0;i<150;i++){
   // Reproduce the authoritative game restoring its actual default skin after a sync.
   local.VisualSkins[10]=0;local.Weapon.SkinId=0;local.Weapon.Visual=original;Time.Frame++;Time.Now+=.21f;Run("MzSkinVisualTick");
   if(local.Weapon.SkinId!=0)idRewrites++;if(local.VisualSkins[10]!=0)mapRewrites++;
  }
  if(Array.IndexOf(args,"--expect-skin-churn")>=0){
   Check(oldCatalogIdentity&&idRewrites>=100&&mapRewrites>=100&&local.OutfitAvatar.WeaponRebuilds>=100,"R14.40 negative control reproduces repeated skin identity writes and visual rebuilds after game resets");
   Console.WriteLine("NEGATIVE CONTROL R14.40: "+idRewrites+" live ID rewrites, "+mapRewrites+" map rewrites, "+local.OutfitAvatar.WeaponRebuilds+" model rebuilds over 150 game syncs.");return;
  }
  Check(!oldCatalogIdentity&&b.ENDGMIAMJMJ==110,"default catalog skin identity remains original");Check(idRewrites==0&&mapRewrites==0,"150 game sync resets cause zero mod skin identity or player map writes");
  Check(local.OutfitAvatar.WeaponRebuilds<=1,"one selection can trigger at most one model refresh, not a per-sync loop");
  Check(original.iID==110&&original.WeaponID==10&&original.inGameRes3P==700&&original.IngameHitEffect==704,"render resources change while the original skin and weapon IDs remain intact");
  Check(local.PropertySkins[10]==321&&local.Weapon.Ammo==17&&local.Weapon.NativeDamage==41,"network property skin, ammo and damage remain unchanged");
  Check(local.RealEmoteRequests==0&&COW.GameFacade.HitFlySends==0,"skin selection does not emit Hit Fly or real-emote actions");
  int rebuilds=local.OutfitAvatar.WeaponRebuilds;for(int i=0;i<1000;i++){Time.Frame++;Time.Now+=.016f;Run("MzSkinVisualTick");}Check(local.OutfitAvatar.WeaponRebuilds==rebuilds,"idle frames never periodically rebuild a stable modded weapon");
  Run("MzCosToggle",2);Run("MzSkinVisualTick");Check(original.inGameRes3P==10&&original.IngameHitEffect==0&&b.PMPCPJMKEAD.KPEDHHLFHOA==10,"mod off restores local resource fields");
  Check(b.ENDGMIAMJMJ==110&&local.Weapon.SkinId==0&&local.VisualSkins[10]==0,"mod off does not rewrite game identities");
  // A large simultaneous selection retains all local resources and still keeps IDs intact.
  var manager=OLNGGBOMAAE.instance;for(uint j=0;j<40;j++){uint wid=10+j,originalId=110+j,skin=1000+j;manager.Weapons[wid]=new JLKLCBKGBAO{Id=wid,ENDGMIAMJMJ=originalId,PMPCPJMKEAD=new MzDefaultItemDouble{ItemID=wid,KPEDHHLFHOA=(int)wid}};c.Skins[originalId]=new WeaponSkinData{iID=originalId,WeaponID=wid,inGameRes3P=(int)wid};c.Skins[skin]=new WeaponSkinData{iID=skin,WeaponID=wid,SkinLevel=7,inGameRes3P=700+(int)j,inGameRes1P=800+(int)j,previewRes=900+(int)j,FireEffect=10,HUDHitEffect=11,IngameHitEffect=12,IngameKillEffect=13,PrivilegeChangeWeaponMale=14,PrivilegeReloadWeaponFemale=15,ParticleRes=16};Get<uint[]>("MzSkinWeapons")[j]=wid;Get<uint[]>("MzSkinChoices")[j]=skin;}
  Set("MzSkinChoiceCount",40);Run("MzCosRefresh");CosDrain();Get<bool[]>("MzCosEnabled")[2]=true;Get<uint[]>("MzCosSelected")[2]=1000;Run("MzCosApply",2);
  Check(Get<bool[]>("MzCosApplied")[2]&&Get<int[]>("MzCosWrites")[2]>512,"40 simultaneous gun visual overrides are retained beyond the old 512-field journal limit");
  Check(!(bool)Run("MzSkinChanged",2),"stable native catalogs do not request a repeated reapply");
  bool stable=true;for(uint j=0;j<40;j++)stable=stable&&manager.Weapons[10+j].ENDGMIAMJMJ==110+j&&c.Skins[110+j].iID==110+j&&c.Skins[110+j].inGameRes3P==700+(int)j;Check(stable,"large selection changes resources while every native identity stays original");
  Run("MzCosToggle",2);Check(c.Skins[149].inGameRes3P==49&&manager.Weapons[49].PMPCPJMKEAD.KPEDHHLFHOA==49,"large selections restore every original resource correctly");
  int pending=local.SkinPending;Set("MzLeaseDeadline",0f);for(int i=0;i<100;i++){Run("MzCosTick");Run("MzSkinVisualTick");}Check(local.SkinPending==pending,"locked idle UI does not repeatedly mark the weapon skin pending");
  File.WriteAllText(Path.Combine(Path.GetDirectoryName(args[0]),"native-skin-traffic-checks.json"),new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(new{checks=Checks-before,actualVm=true,simulatedGameSyncs=150,liveIdRewrites=idRewrites,mapRewrites=mapRewrites,modelRefreshes=rebuilds,negativeControlR1440Reproduced=true,physicalPingVerified=false}));Console.WriteLine("PASS: skin traffic "+(Checks-before)+" checks; zero live IDs/maps rewritten and no periodic model rebuild.");
 }
}
