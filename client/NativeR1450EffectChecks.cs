using System;using System.IO;using COW;using COW.GamePlay;
unsafe static partial class MizzeRuntimeTest {static void NativeR1450EffectChecks(string[] args){
 int before=Checks;Player local,enemy;R11Setup(out local,out enemy);Run("MzCosInit");var c=CollectionDataManager.instance;
 var data=new JLKLCBKGBAO{Id=10,ENDGMIAMJMJ=110,PMPCPJMKEAD=new MzDefaultItemDouble()};OLNGGBOMAAE.instance.Weapons[10]=data;
 var original=new WeaponSkinData{iID=110,WeaponID=10,inGameRes3P=10};var target=new WeaponSkinData{iID=1000,WeaponID=10,SkinLevel=7,inGameRes3P=700,FireEffect=701,IngameHitEffect=702,IngameKillEffect=703,PrimaryFireSound=705,SecondFireSound=704};c.Skins[110]=original;c.Skins[1000]=target;
 var gun=new LLKBKJNHFAO{Owner=local,Base=data,SkinId=0,Ammo=18,NativeDamage=42,PrimaryAudio=12,SecondaryAudio=13};local.Weapon=gun;Run("MzCosRefresh");CosDrain();Run("MzCosChoose",2,0);
 VisualTick();Check(gun.PrimaryAudio==705&&gun.SecondaryAudio==704,"native firing event audio caches use genuine selected primary and secondary sound resources");
 var effects=(WeaponSkinData)Run("AODNHLEDDMK",gun);Check(System.Object.ReferenceEquals(effects,target),"native effect getter resolves selected resources even when the actual equipped skin ID is zero");
 Check(effects.FireEffect==701&&effects.IngameHitEffect==702&&effects.IngameKillEffect==703&&effects.SecondFireSound==704,"native animation/hit/kill/audio consumers receive the selected resource metadata");
 Check(gun.SkinId==0&&gun.Visual==null&&gun.Ammo==18&&gun.NativeDamage==42,"routing never writes held identity, live cache, ammo or damage");
 gun.Owner=enemy;Check(Run("AODNHLEDDMK",gun)==null,"remote players retain native zero-skin behavior");gun.Owner=local;
 gun.SkinId=110;gun.Visual=original;Check(System.Object.ReferenceEquals(Run("AODNHLEDDMK",gun),target),"nonzero plain skin also routes selected effect metadata");
 c.Skins[9000]=new WeaponSkinData{iID=9000,WeaponID=10};gun.SkinId=9000;gun.Visual=c.Skins[9000];Check(System.Object.ReferenceEquals(Run("AODNHLEDDMK",gun),c.Skins[9000]),"a genuine nondefault equipped skin is preserved");
 gun.SkinId=0;gun.Visual=null;Run("MzCosToggle",2);Check(gun.PrimaryAudio==12&&gun.SecondaryAudio==13,"turning mod off restores original firing sounds");Check(Run("AODNHLEDDMK",gun)==null,"mod off restores exact zero-ID native return");
 gun.SkinId=110;Check(System.Object.ReferenceEquals(Run("AODNHLEDDMK",gun),original)&&System.Object.ReferenceEquals(gun.Visual,original),"mod off retains native nonzero-ID cache miss loading");
 gun.SkinId=0;gun.Visual=null;UIModelWeaponSkinUpgrader.SkinFiles[1000]=new System.Collections.Generic.List<DownloadResourceDouble>{new DownloadResourceDouble{Recipe=1000,Part=1}};UIModelAvatar.Ready=false;Run("MzCosChoose",2,0);VisualTick();
 Check(gun.PrimaryAudio==12&&gun.SecondaryAudio==13&&Run("AODNHLEDDMK",gun)==null,"pending selected files preserve original audio and native effect fallback");
 UIModelAvatar.Ready=true;VisualTick();Check(gun.PrimaryAudio==705&&gun.SecondaryAudio==704&&Run("AODNHLEDDMK",gun)==target,"download completion switches native resources and audio together");Run("MzCosToggle",2);
 var fists=new JLKLCBKGBAO{Id=1,PMPCPJMKEAD=new MzDefaultItemDouble()};OLNGGBOMAAE.instance.Weapons[1]=fists;c.Skins[3000]=new WeaponSkinData{iID=3000,WeaponID=1,SkinLevel=5,inGameRes3P=900,FireEffect=901,SecondFireEffect=902,SecondFireSound=903};
 Run("MzCosRefresh");CosDrain();local.Weapon=new LLKBKJNHFAO{Owner=local,Base=fists,SkinId=0};Run("MzCosChoose",3,0);effects=(WeaponSkinData)Run("AODNHLEDDMK",local.Weapon);Check(effects==c.Skins[3000]&&effects.SecondFireEffect==902&&effects.SecondFireSound==903,"fist animation resource consumers receive actual level5 secondary effects and audio");
 Set("MzLeaseDeadline",0f);Check(Run("AODNHLEDDMK",local.Weapon)==null,"authorization expiry returns native behavior without a visual override");
 File.WriteAllText(Path.Combine(Path.GetDirectoryName(args[0]),"native-r1450-effect-checks.json"),new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(new{checks=Checks-before,actualVm=true,nativeGetterHook=true,unchangedWeaponIdentityAndDamage=true,physicalEventAudioPlaybackVerified=false}));Console.WriteLine("PASS: R14.50 "+(Checks-before)+" native effect getter checks.");
}}
