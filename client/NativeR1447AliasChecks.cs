using System;
using System.IO;
using UnityEngine;
using COW;
using COW.GamePlay;
unsafe static partial class MizzeRuntimeTest {
 static void AliasStep(float seconds=.3f){Time.Now+=seconds;Run("MzAliasTick");}
 static void NativeR1447AliasChecks(string[] args){
  int before=Checks;Player local,target;R11Setup(out local,out target);Run("MzCosInit");Run("MzSkinInit");
  GCommon.UIModelManager.AliasUser=new UIModelUser{AccountID=123,Nickname="Native Name"};
  var self=new UIBaseProfileInfoController{Account=123};self.View.nickname.text="Native Name";self.View.NickNameWithGenderLabel.text="Native Name";
  var other=new UIBaseProfileInfoController{Account=456};other.View.nickname.text="Native Name";
  var profile=new UIProfilePersonProfileInfoController{Account=123,Self=true};profile.View.Personnickname.text="Native Name";
  var result=new UIHudNormalMatchResultItemController{TargetAccountID=123};result.View.Nickname.text="Native Name";result.View.ClanName.text="Clan Native Name";
  UnityEngine.Object.AliasObjects=new UnityEngine.Object[]{self,other,profile,result};UnityEngine.Object.AliasFindCalls=0;
  Run("MzAliasSet","  Tên của tôi  ");AliasStep();
  Check(self.View.nickname.text=="Tên của tôi"&&profile.View.Personnickname.text=="Tên của tôi"&&result.View.Nickname.text=="Tên của tôi","local alias reaches lobby, self profile and match-result labels through private native fields");
  Check(other.View.nickname.text=="Native Name"&&result.View.ClanName.text=="Clan Native Name","account identity protects another player's identical nickname and the clan label");
  Check(GCommon.UIModelManager.AliasUser.Nickname=="Native Name"&&GCommon.UIModelManager.AliasUser.AccountID==123,"alias never modifies login nickname, account or profile source data");
  int scans=UnityEngine.Object.AliasFindCalls;for(int i=0;i<5;i++)AliasStep(.26f);Check(UnityEngine.Object.AliasFindCalls==scans,"cached alias updates do not rescan the scene every frame or tick");
  self.View.nickname.text="Server Refresh";AliasStep();Check(self.View.nickname.text=="Tên của tôi","a native label refresh is reapplied without changing its source model");
  other.Account=123;AliasStep(2.1f);Check(other.View.nickname.text=="Tên của tôi","newly active self contexts are discovered automatically");
  result.TargetAccountID=456;result.View.Nickname.text="Enemy after recycle";AliasStep();Check(result.View.Nickname.text=="Enemy after recycle","recycled result rows are checked again before every alias write");
  Run("MzAliasSet","");Check(self.View.nickname.text=="Server Refresh"&&profile.View.Personnickname.text=="Native Name"&&result.View.Nickname.text=="Enemy after recycle","reset restores current native label values and leaves recycled foreign rows alone");
  Check(PlayerPrefs.GetString("Mizze.LocalAlias.v1","bad")=="","alias reset persists the disabled state");
  Run("MzAliasSet","A[ff0000]\nTên");Check(Get<string>("MzAliasName")=="Aff0000Tên","alias strips control and NGUI markup delimiters");Run("MzAliasSet",new string('x',50));Check(Get<string>("MzAliasName").Length==32,"alias input is bounded");
  Run("MzAliasSet","");
  var gm=OLNGGBOMAAE.instance;gm.Weapons[10]=new JLKLCBKGBAO{Id=10,ENDGMIAMJMJ=110,PMPCPJMKEAD=new MzDefaultItemDouble()};
  CollectionDataManager.instance.Skins[1000]=new WeaponSkinData{iID=1000,WeaponID=10,SkinLevel=7,inGameRes3P=700,previewRes=701};Set("MzCosCollection",CollectionDataManager.instance);Set("MzSkinManager",gm);
  Set("MzSkinChoiceCount",1);Get<uint[]>("MzSkinWeapons")[0]=10;Get<uint[]>("MzSkinChoices")[0]=1000;Get<bool[]>("MzCosEnabled")[2]=true;Get<bool[]>("MzCosApplied")[2]=true;
  var armory=new UIWeaponSkinLobbyMainController();armory.Select(10,110,111);UnityEngine.Object.AliasObjects=new UnityEngine.Object[]{armory};Set("MzAliasDiscoverNext",0f);Set("MzArmoryNext",0f);armory.Animation=true;AliasStep(2.1f);Check(armory.Builds==0,"armory cosmetic preview waits for native animation to finish");
  armory.Animation=false;armory.SwitchType=1;Set("MzAliasDiscoverNext",0f);AliasStep();Check(armory.Builds==0,"armory person preview is retained without replacing it with a gun object");
  armory.SwitchType=0;armory.Ready=false;Set("MzAliasDiscoverNext",0f);AliasStep();Check(armory.Builds==0,"armory cosmetic preview waits for the game's selected item resource readiness");
  armory.Ready=true;Set("MzAliasDiscoverNext",0f);AliasStep();
  Check(armory.Resource==701&&armory.View.DescLevelLabel.text=="Lv7 · Mod"&&armory.View.DescLevelObj.activeSelf,"default armory gun uses the selected level7 preview resource and explicit local-mod level label");
  Check(armory.NativeSkin==110&&armory.EquipRequests==0,"armory preview preserves native selected skin ID and sends no equip request");
  int builds=armory.Builds;for(int i=0;i<10;i++)AliasStep(.3f);Check(armory.Builds==builds,"unchanged armory preview is built once instead of rebuilding on every tick");
  Get<bool[]>("MzCosEnabled")[2]=false;AliasStep();Check(armory.Resource==111&&armory.View.DescLevelLabel.text=="Native"&&!armory.View.DescLevelObj.activeSelf,"disabling skin mod restores the original armory resource and level visibility");
  armory.Select(10,999,998);Get<bool[]>("MzCosEnabled")[2]=true;Set("MzAliasDiscoverNext",0f);AliasStep();Check(armory.Resource==998&&armory.NativeSkin==999,"selecting a genuine nondefault skin in the armory retains its native preview");
  Get<bool[]>("MzCosEnabled")[2]=false;Get<bool[]>("MzCosApplied")[2]=false;UnityEngine.Object.AliasObjects=new UnityEngine.Object[0];
  File.WriteAllText(Path.Combine(Path.GetDirectoryName(args[0]),"native-r1447-alias-checks.json"),new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(new{checks=Checks-before,actualVm=true,localLabelsOnly=true,identityRechecked=true,throttledDiscovery=true,armoryPreviewOnly=true,authoritativeIdsUntouched=true,physicalDeviceVerified=false}));Console.WriteLine("PASS: R14.47 "+(Checks-before)+" local alias and armory preview checks.");
 }
}
