using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using COW;
using COW.GamePlay;
unsafe static partial class MizzeRuntimeTest {
 static void PersistFrames(int n){for(int i=0;i<n;i++){Time.Now+=.6f;Time.Frame++;Run("MzCosTick");Run("MzSkinVisualTick");}}
 static void NativePersistenceChecks(string[] args){
  int before=Checks;Player local,enemy;R11Setup(out local,out enemy);Run("MzCosInit");var clothes=new List<uint>{1101,301,401,501};
  foreach(uint id in new uint[]{1101,1102,301,302,303,401,402,501}){byte slot=id>=1100?(byte)11:(byte)(id/100);OutfitFixtureItem(id,slot);}
  var names=CSSharedItemDataManager.instance.Items;names[302]=new CSSharedItemData{Name="Đấu sĩ huyền thoại"};names[303]=new CSSharedItemData{Name="Áo khoác da Biker"};names[1102]=new CSSharedItemData{Name="Tóc trắng"};names[402]=new CSSharedItemData{Name="Quần đen"};
  var c=CollectionDataManager.instance;c.Skins[110]=new WeaponSkinData{iID=110,WeaponID=10,inGameRes3P=10};c.Skins[1000]=new WeaponSkinData{iID=1000,WeaponID=10,SkinLevel=7,inGameRes3P=700,inGameRes1P=701,previewRes=702,FireEffect=703,IngameHitEffect=704};OLNGGBOMAAE.instance.Weapons[10]=new JLKLCBKGBAO{Id=10,ENDGMIAMJMJ=110,PMPCPJMKEAD=new MzDefaultItemDouble{ItemID=10,KPEDHHLFHOA=10}};
  Run("MzCosRefresh");CosDrain();Check(Get<uint>("MzComboWhiteTop")==302&&Get<uint>("MzComboBlueTop")==303,"combo shirts are resolved from actual localized native item names");
  GameFacade.Match=null;GameFacade.Local=null;UIMaleAvatar.Local=new UIMaleAvatar{State=new UIAvatarState{AvatarID=12345,Clothes=new List<uint>(clothes)}};
  Run("MzComboChoose",false);PersistFrames(4);Check(UIMaleAvatar.Local.State.Clothes.Contains(302)&&UIMaleAvatar.Local.State.Clothes.Contains(1102)&&UIMaleAvatar.Local.State.Clothes.Contains(402),"white-shirt combo applies the matching native style records");
  Check(PlayerPrefs.Saved.ContainsKey("Mizze.Cosmetics.v2"),"chosen combo is persisted separately from authorization");
  Run("MzComboSaveBase");Run("MzComboChoose",true);PersistFrames(4);Check(UIMaleAvatar.Local.State.Clothes.Contains(303)&&UIMaleAvatar.Local.State.Clothes.Contains(1102)&&UIMaleAvatar.Local.State.Clothes.Contains(402),"blue biker combo preserves explicitly saved hair and trousers");
  var match=new HGLGCJPLLHH();GameFacade.Match=match;GameFacade.Local=local;local.OutfitAvatar=new AvatarManager{AvatarId=45678};local.OutfitAvatar.m_PAvatarData.IKPNCCINCCM=new List<uint>(clothes);PersistFrames(5);
  Check(local.OutfitAvatar.m_PAvatarData.IKPNCCINCCM.Contains(303)&&local.OutfitAvatar.m_PAvatarData.IKPNCCINCCM.Contains(402),"lobby-to-match transition rebinds and renders the saved outfit on the new character");
  int builds=local.OutfitAvatar.Builds;PersistFrames(10);Check(local.OutfitAvatar.Builds==builds,"stable match never periodically rebuilds the selected outfit");
  var same=local.OutfitAvatar;for(int i=0;i<10;i++){same.m_PAvatarData.IKPNCCINCCM=new List<uint>(clothes);PersistFrames(2);}Check(same.Builds-builds<=3,"repeated game wardrobe resets have a bounded reapply budget");
  GameFacade.Match=null;GameFacade.Local=null;UIMaleAvatar.Local=new UIMaleAvatar{Female=true,State=new UIAvatarState{AvatarID=77777,Clothes=new List<uint>(clothes)}};PersistFrames(5);Check(UIMaleAvatar.Local.State.Clothes.Contains(303),"match-to-lobby transition retains and reapplies the same choice for a different avatar");
  Run("MzCosChoose",2,0);string saved=PlayerPrefs.Saved["Mizze.Cosmetics.v2"];Run("MzCosRestore",2);Run("MzOutfitClearState");Get<bool[]>("MzCosEnabled")[2]=false;Set("MzSkinChoiceCount",0);Set("MzCosPrefsLoaded",false);Set("MzCosPrefsLive",false);UIMaleAvatar.Local=new UIMaleAvatar{State=new UIAvatarState{AvatarID=99999,Clothes=new List<uint>(clothes)}};PersistFrames(5);
  Check(Get<int>("MzSkinChoiceCount")==1&&Get<bool[]>("MzCosApplied")[2]&&UIMaleAvatar.Local.State.Clothes.Contains(303),"cold preference restore retains guns and outfit after a simulated full restart");
  PlayerPrefs.Saved["Mizze.Cosmetics.v2"]="2|15|x|0|broken|0";uint hair=Get<uint[]>("MzOutfitSelected")[11];Run("MzCosPrefsLoad");Check(Get<uint[]>("MzOutfitSelected")[11]==hair,"malformed stored profile is rejected atomically");PlayerPrefs.Saved["Mizze.Cosmetics.v2"]=saved;
  // Match-native data can differ from the global/lobby catalog; patch resources once per live binding.
  GameFacade.Match=new HGLGCJPLLHH();GameFacade.Local=local;local.OutfitAvatar=new AvatarManager{AvatarId=33333};local.OutfitAvatar.m_PAvatarData.IKPNCCINCCM=new List<uint>(clothes);
  var liveBase=new JLKLCBKGBAO{Id=10,ENDGMIAMJMJ=110,PMPCPJMKEAD=new MzDefaultItemDouble{ItemID=10,KPEDHHLFHOA=10,DLMIEFLMLFP=10}};var cache=new WeaponSkinData{iID=110,WeaponID=10,inGameRes3P=10};local.Weapon=new LLKBKJNHFAO{Owner=local,Base=liveBase,SkinId=0,Visual=cache,Ammo=17,NativeDamage=41};PersistFrames(5);
  Check(liveBase.PMPCPJMKEAD.KPEDHHLFHOA==700&&cache.FireEffect==703&&cache.IngameHitEffect==704,"live match item and cached native visual resources receive the selected model and effects");Check(local.Weapon.SkinId==0&&cache.iID==110&&local.Weapon.Ammo==17&&local.Weapon.NativeDamage==41,"live scene fix preserves skin identity, ammunition and damage");
  int nativeBuilds=local.OutfitAvatar.WeaponRebuilds,writes=Get<int[]>("MzCosWrites")[2];for(int i=0;i<30;i++){local.Weapon.Visual=new WeaponSkinData{iID=110,WeaponID=10,inGameRes3P=10};PersistFrames(1);}Check(local.OutfitAvatar.WeaponRebuilds==nativeBuilds,"cache replacement alone does not repeatedly rebuild the mesh");Check(Get<int[]>("MzCosWrites")[2]<=writes+2,"old live cache references are released instead of growing the undo journal forever");
  Set("MzOpen",true);Set("MzOpenAnim",1f);Set("MzChooseLanguage",false);Set("MzTab",5);Set("MzTabAnim",5f);Set("MzOutfitView",1);Frame(EventType.Repaint);Check(GUI.Calls.Any(d=>d.Text=="COMBO ÁO")&&GUI.Calls.Any(d=>d.Text=="Đấu sĩ huyền thoại"),"outfit tab exposes the actual combo category and both preset buttons");NativePng(Path.Combine(Path.GetDirectoryName(args[0]),"preview-combo-skin.png"));
  Run("MzHitFlyEnable",false);Set("MzHitFlyFloatVisible",true);Set("MzOpen",false);Frame(EventType.Repaint);Check(GUI.Calls.Any(d=>d.Text=="HitFly")&&!GUI.Calls.Any(d=>d.Text!=null&&d.Text.Contains("nhấn để bật")),"floating control has only HitFly text and a switch below");NativePng(Path.Combine(Path.GetDirectoryName(args[0]),"preview-hitfly-floating.png"));
  File.WriteAllText(Path.Combine(Path.GetDirectoryName(args[0]),"native-persistence-checks.json"),new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(new{checks=Checks-before,actualVm=true,lobbyMatchRebind=true,coldRestore=true,localizedComboNames=true,exactVideoUnlabeledItemsVerified=false,liveResourceRepair=true,networkIdentityWrites=false,physicalDamageAndEffectsVerified=false}));Console.WriteLine("PASS: scene persistence and combo "+(Checks-before)+" checks.");
 }
}
