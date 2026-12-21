using System;
using System.IO;
using UnityEngine;
using COW;
using COW.GamePlay;
unsafe static partial class MizzeRuntimeTest {
 static void VisualTick(){Time.Frame++;Time.Now+=1.1f;Run("MzSkinVisualTick");}
 static void NativeSkinVisualChecks(string[] args) {
  int before=Checks;Player local,enemy;R11Setup(out local,out enemy);Run("MzCosInit");
  var c=CollectionDataManager.instance;var gm=OLNGGBOMAAE.instance;
  gm.Weapons[10]=new JLKLCBKGBAO{Id=10,ENDGMIAMJMJ=110,PMPCPJMKEAD=new MzDefaultItemDouble{ItemID=10,KPEDHHLFHOA=10}};
  gm.Weapons[1]=new JLKLCBKGBAO{Id=1,ENDGMIAMJMJ=0,PMPCPJMKEAD=new MzDefaultItemDouble{ItemID=1}};
  var original=new WeaponSkinData{iID=110,WeaponID=10,inGameRes3P=10,inGameRes1P=11};c.Skins[110]=original;
  var gun=new WeaponSkinData{iID=1000,WeaponID=10,SkinLevel=7,inGameRes3P=700,inGameRes1P=701,previewRes=702,FireEffect=703,IngameHitEffect=704,HUDHitEffect=705,IngameKillEffect=706,PrivilegeChangeWeaponMale=707,PrivilegeReloadWeaponFemale=708};
  var fist=new WeaponSkinData{iID=3000,WeaponID=1,SkinLevel=5,inGameRes3P=900,inGameRes1P=901,previewRes=902,SecondaryMesh=903,ParticleRes=904,SecondaryParticle=905,FireEffect=906,MeleeEffect=907,ForeArm=true,ZInverse=true};c.Skins[1000]=gun;c.Skins[3000]=fist;
  Run("MzCosRefresh");CosDrain();Run("MzCosChoose",2,0);Run("MzCosChoose",3,0);
  local.OutfitAvatar=new AvatarManager{AvatarId=404};local.VisualSkins[10]=0;local.PropertySkins[10]=321;local.Weapon=new LLKBKJNHFAO{Base=gm.Weapons[10],Owner=local,SkinId=110,Visual=original,Ammo=17,NativeDamage=41};
  VisualTick();Check(local.VisualSkins[10]==0&&!local.VisualSkins.ContainsKey(1),"native visual skin map stays game-owned for gun and fists");Check(local.PropertySkins[10]==321,"property skin mapping remains unchanged");
  Check(local.Weapon.SkinId==110&&System.Object.ReferenceEquals(local.Weapon.Visual,original)&&original.iID==110,"weapon retains its native skin identity and cache while resources are changed");
  Check(local.Weapon.Visual.IngameHitEffect==704&&local.Weapon.Visual.FireEffect==703&&local.Weapon.Visual.PrivilegeChangeWeaponMale==707&&local.Weapon.Visual.PrivilegeReloadWeaponFemale==708,"hit, fire and animation resources are the genuine selected Lv7 data");
  Check(local.Weapon.Ammo==17&&local.Weapon.NativeDamage==41&&local.Weapon.Base.Id==10,"native visuals do not change ammo, damage or weapon identity");
  Check(local.OutfitAvatar.WeaponRebuilds==1,"native visual model rebuild runs once after a visual change");var p=(AvatarPropManager)Get<object>("MzFistProps");
  Check(p!=null&&System.Object.ReferenceEquals(p.Owner,local)&&p.Local&&p.Visible,"independent native glove renderer is local and visible while holding a gun");
  Check(p.Right==900&&p.Left==903&&p.Particle==904&&p.SecondaryParticle==905&&p.Fire==906,"both original glove meshes and their particle/fire resources are used");Check(p.ForeArm&&p.ZInverse,"original forearm attachment and mirroring are retained");
  int creates=AvatarPropManager.Creates,builds=AvatarPropManager.Builds;VisualTick();VisualTick();Check(AvatarPropManager.Builds==builds&&AvatarPropManager.Creates==creates&&local.OutfitAvatar.WeaponRebuilds==1,"steady frames reuse glove props and do not rebuild the gun repeatedly");
  var oldGun=local.Weapon;local.Weapon=new LLKBKJNHFAO{Base=gm.Weapons[1],Owner=local,SkinId=0,Ammo=0};VisualTick();Check(local.Weapon.SkinId==0&&local.Weapon.Visual==null,"switching to fists keeps the actual bare-fist skin identity");Check(System.Object.ReferenceEquals(Get<object>("MzFistProps"),p)&&p.Visible,"bare fists retain separate original glove meshes without rewriting the equipped ID");
  local.Weapon=oldGun;VisualTick();p=(AvatarPropManager)Get<object>("MzFistProps");Check(p!=null&&p.Visible,"switching back to the gun keeps the same persistent gloves");
  Run("MzCosToggle",3);Check(!local.VisualSkins.ContainsKey(1)&&Get<object>("MzFistProps")==null&&!p.Visible,"fists off restores missing mapping and recycles independent props");Check(local.VisualSkins[10]==0&&original.FireEffect==703,"fists off retains gun effects and original mapping");
  oldGun.SkinId=5555;local.VisualSkins[10]=6666;Run("MzCosToggle",2);Check(oldGun.SkinId==5555&&local.VisualSkins[10]==6666,"restore preserves newer game or equipment changes");
  oldGun.SkinId=0;oldGun.Visual=null;local.VisualSkins[10]=0;Run("MzCosChoose",2,0);VisualTick();var paid=new WeaponSkinData{iID=9999,WeaponID=10};oldGun.SkinId=9999;oldGun.Visual=paid;local.VisualSkins[10]=9999;VisualTick();Check(oldGun.SkinId==9999&&System.Object.ReferenceEquals(oldGun.Visual,paid)&&local.VisualSkins[10]==9999,"an equipped nondefault skin is not replaced");
  Run("MzCosToggle",2);Run("MzCosChoose",3,0);COW.GameFacade.Local=null;COW.GameFacade.Match=null;UIMaleAvatar.Local=new UIMaleAvatar{State=new UIAvatarState{AvatarID=777,IsLocalAvatar=true},Hand=0};VisualTick();var lobby=UIMaleAvatar.Local;
  Check(lobby.Hand==3000&&lobby.LastGunAnim&&lobby.HandUpdates==1,"lobby native avatar loads actual fist skin and original animation");Check(Get<object>("MzFistProps")==null,"lobby native fist mode avoids double glove rendering");
  lobby.Hand=1000;VisualTick();p=(AvatarPropManager)Get<object>("MzFistProps");Check(p!=null&&System.Object.ReferenceEquals(p.Owner,lobby)&&lobby.Hand==1000,"lobby gun stays equipped with independent visible gloves");
  lobby.PlayingEmote=true;VisualTick();Check(!p.Visible&&lobby.Hand==1000,"lobby emote animation keeps its own weapon/prop visibility");lobby.PlayingEmote=false;VisualTick();Check(p.Visible,"gloves return after lobby emote ends");
  Run("MzCosToggle",3);Check(lobby.Hand==1000&&!p.Visible,"restore does not replace a subsequently selected lobby gun");
  lobby.Hand=0;Run("MzCosChoose",3,0);VisualTick();Run("MzCosToggle",3);Check(lobby.Hand==0,"lobby bare hands are restored exactly");
  lobby.State.IsLocalAvatar=false;lobby.Hand=1000;Run("MzCosChoose",3,0);VisualTick();Check(Get<object>("MzFistProps")==null&&lobby.Hand==1000,"remote lobby avatars cannot be modified");Run("MzCosToggle",3);
  // Failure and lifecycle coverage: unavailable assets, new avatar, lease expiry.
  lobby.State.IsLocalAvatar=true;AvatarPropManager.AssetsReady=false;Run("MzCosChoose",3,0);VisualTick();p=(AvatarPropManager)Get<object>("MzFistProps");Check(p!=null&&p.Right==0,"missing glove assets leave the held gun intact");AvatarPropManager.AssetsReady=true;VisualTick();VisualTick();Check(p.Right==900&&p.Left==903,"native prop creation retries when assets become ready");
  var newer=new UIMaleAvatar{State=new UIAvatarState{AvatarID=888,IsLocalAvatar=true},Hand=1000};UIMaleAvatar.Local=newer;VisualTick();Check(!p.Visible&&System.Object.ReferenceEquals(((AvatarPropManager)Get<object>("MzFistProps")).Owner,newer),"changing lobby avatar recycles old props and binds the current avatar");Set("MzLeaseDeadline",0f);Run("MzCosTick");Run("MzSkinVisualTick");Check(Get<object>("MzFistProps")==null,"lease expiry recycles all glove props");Set("MzLeaseDeadline",100000f);
  // Real emotes: owned data, native readiness and context are rechecked before sending.
  COW.GameFacade.Local=local;COW.GameFacade.Match=new HGLGCJPLLHH();local.Local=true;local.HP=100;local.Downed=false;Get<uint[]>("MzCosSelected")[0]=909040001;var inv=GCommon.UIModelManager.VisualInventory;Run("MzRealEmoteRequest");Run("MzRealEmoteTick");Check(local.RealEmoteRequests==0&&Get<string>("MzRealEmoteMessage").Contains("chưa sở hữu"),"unowned emotes never send a native action");
  inv.Owned.Add(909040001);Run("MzRealEmoteRequest");Check(Get<bool>("MzRealEmoteQueued")&&local.RealEmoteRequests==0,"real emote is queued outside the pointer callback");Run("MzRealEmoteTick");Check(local.RealEmoteRequests==1&&local.RealEmoteId==909040001,"genuine owned emote ID reaches native network request rather than Hello or LocalOnly");
  Run("MzRealEmoteRequest");Run("MzRealEmoteTick");Check(local.RealEmoteRequests==1,"real emote repeat is rate limited");Time.Now+=2.1f;Run("MzRealEmoteRequest");inv.Owned.Clear();Run("MzRealEmoteTick");Check(local.RealEmoteRequests==1,"ownership is checked again before native dispatch");
  inv.Owned.Add(909040001);Run("MzRealEmoteRequest");COW.GameFacade.Match=new HGLGCJPLLHH();Run("MzRealEmoteTick");Check(local.RealEmoteRequests==1,"match change cancels queued emote");Run("MzRealEmoteRequest");local.EmoteAllowed=false;Run("MzRealEmoteTick");Check(local.RealEmoteRequests==1,"native gameplay state can refuse emote");local.EmoteAllowed=true;local.EmoteAccepted=false;Run("MzRealEmoteRequest");Run("MzRealEmoteTick");Check(Get<string>("MzRealEmoteMessage").Contains("chưa nhận"),"native emote refusal is visible and never claims remote success");
  File.WriteAllText(Path.Combine(Path.GetDirectoryName(args[0]),"native-skin-visual-checks.json"),new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(new{checks=Checks-before,actualVm=true,nativeVisualResources=true,networkIdentitiesUnchanged=true,independentGloves=true,lobbyAndMatch=true,nativeAnimations=true,statsAndAmmoPreserved=true,realEmoteOwnedOnly=true,physicalIphoneVerified=false,remoteVisibilityVerified=false}));Console.WriteLine("PASS: skin visuals and real emotes "+(Checks-before)+" checks.");
 }
}
