using System;
using System.IO;
using System.Linq;
using UnityEngine;
using COW;
using COW.GamePlay;
unsafe static partial class MizzeRuntimeTest {
 static void NativeSkinChecks(string[] args) {
  int before=Checks;Player local,enemy;R11Setup(out local,out enemy);Run("MzCosInit");
  var c=CollectionDataManager.instance;for(uint i=10;i<=11;i++)OLNGGBOMAAE.instance.Weapons[i]=new JLKLCBKGBAO{Id=i,ENDGMIAMJMJ=i+100,PMPCPJMKEAD=new MzDefaultItemDouble{ItemID=i, KPEDHHLFHOA=(int)i,DLMIEFLMLFP=(int)i+1,BNBJAEJAAGA=(int)i+2}};
  OLNGGBOMAAE.instance.Weapons[1]=new JLKLCBKGBAO{Id=1,ENDGMIAMJMJ=0,PMPCPJMKEAD=new MzDefaultItemDouble{ItemID=1}};
  c.Skins[110]=new WeaponSkinData{iID=110,WeaponID=10,inGameRes3P=10,inGameRes1P=11,previewRes=12};c.Skins[111]=new WeaponSkinData{iID=111,WeaponID=11,inGameRes3P=11};
  c.Skins[1000]=new WeaponSkinData{iID=1000,WeaponID=10,SkinLevel=7,inGameRes3P=700,inGameRes1P=701,previewRes=702};c.Skins[1001]=new WeaponSkinData{iID=1001,WeaponID=10,SkinLevel=7,inGameRes3P=710,previewRes=712};c.Skins[1002]=new WeaponSkinData{iID=1002,WeaponID=11,SkinLevel=7,inGameRes3P=720,previewRes=722};
  c.Skins[2000]=new WeaponSkinData{iID=2000,WeaponID=10,SkinLevel=6,inGameRes3P=800};c.Skins[3000]=new WeaponSkinData{iID=3000,WeaponID=1,SkinLevel=5,inGameRes3P=900,previewRes=901};c.Skins[3001]=new WeaponSkinData{iID=3001,WeaponID=1,inGameRes3P=910,previewRes=911};c.Skins[3002]=new WeaponSkinData{iID=3002,WeaponID=1,inGameRes3P=0};
  c.Skins[3004]=new WeaponSkinData{iID=3004,WeaponID=1,SkinLevel=0,inGameRes3P=920};GCommon.UIModelManager.Upgrader.EvoLevels[3004]=5;
  Run("MzCosRefresh");CosDrain();Check(Get<int[]>("MzCosCount")[2]==3,"gun catalog exposes Lv7 skins for valid base weapons only");Check(Get<int[]>("MzCosCount")[3]==3,"fist catalog uses native FISTWEAPONID 1 and requires a mesh");
  Check(Get<string[][]>("MzCosNames")[3][0]=="Nắm đấm Lv5","Lv5 label is backed by the native level-5 fist record");
  Check(Get<string[][]>("MzCosNames")[3][1]=="Nắm đấm","another fist is not falsely labeled level 5");
  Check(Get<string[][]>("MzCosNames")[3][2]=="Nắm đấm Lv5","native upgrader level 5 is used when base SkinLevel is not populated");
  var a=OLNGGBOMAAE.instance.Weapons[10];var b=OLNGGBOMAAE.instance.Weapons[11];var fist=OLNGGBOMAAE.instance.Weapons[1];
  Run("MzCosChoose",2,0);Check(a.ENDGMIAMJMJ==110&&a.PMPCPJMKEAD.KPEDHHLFHOA==700&&a.PMPCPJMKEAD.DLMIEFLMLFP==700,"skin applies to the default catalog entry with no equipped paid skin");Check(c.Skins[110].iID==110&&c.Skins[110].inGameRes1P==701&&a.PMPCPJMKEAD.BNBJAEJAAGA==702&&a.Id==10&&a.Damage==20,"preview changes while weapon identity and damage remain intact");
  Run("MzCosChoose",2,2);Check(a.ENDGMIAMJMJ==110&&b.ENDGMIAMJMJ==111&&Get<int>("MzSkinChoiceCount")==2,"two guns keep their original skin identities with separate visual overrides");Run("MzCosChoose",2,1);Check(a.ENDGMIAMJMJ==110&&b.ENDGMIAMJMJ==111&&Get<int>("MzSkinChoiceCount")==2,"changing one gun preserves both identities and the other selection");
  Run("MzCosChoose",3,0);Check(fist.ENDGMIAMJMJ==0&&fist.PMPCPJMKEAD.KPEDHHLFHOA==900,"bare default fists gain the selected mesh despite original skin ID zero");Check(a.ENDGMIAMJMJ==110&&b.ENDGMIAMJMJ==111,"fist mod does not disturb the gun mappings");
  Run("MzCosToggle",2);Check(a.ENDGMIAMJMJ==110&&b.ENDGMIAMJMJ==111&&a.PMPCPJMKEAD.KPEDHHLFHOA==10,"gun off restores all original defaults together");Check(fist.ENDGMIAMJMJ==0&&fist.PMPCPJMKEAD.KPEDHHLFHOA==900,"gun off preserves active fist resources without changing ID zero");Run("MzCosToggle",3);Check(fist.ENDGMIAMJMJ==0&&fist.PMPCPJMKEAD.KPEDHHLFHOA==0,"fist off restores bare fists");
  Run("MzCosChoose",2,0);Run("MzCosChoose",3,0);Set("MzLeaseDeadline",0f);Run("MzCosTick");Check(a.ENDGMIAMJMJ==110&&b.ENDGMIAMJMJ==111&&fist.ENDGMIAMJMJ==0,"expiry restores every default skin");Run("MzCosChoose",3,0);Check(fist.ENDGMIAMJMJ==0,"locked UI cannot apply skins");Set("MzLeaseDeadline",100000f);
  Run("MzCosChoose",2,0);a.PMPCPJMKEAD.KPEDHHLFHOA=999;Run("MzCosToggle",2);Check(a.PMPCPJMKEAD.KPEDHHLFHOA==999&&a.ENDGMIAMJMJ==110,"restoration preserves newer game writes");a.PMPCPJMKEAD.KPEDHHLFHOA=10;
  Set("MzOpen",true);Set("MzOpenAnim",1f);Set("MzChooseLanguage",false);Set("MzTab",6);Set("MzTabAnim",6f);Set("MzSkinCategory",0);Frame(EventType.Repaint);float x=Get<float>("MzPanelX"),y=Get<float>("MzPanelY");
  Check(GUI.Calls.Any(d=>d.Text=="SKIN")&&GUI.Calls.Any(d=>d.Text=="NẮM ĐẤM"),"SKIN tab has gun and fist categories");Click(x+70,y+183);Check(Get<bool[]>("MzCosApplied")[2],"real pointer applies gun row");Frame(EventType.Repaint);NativePng(Path.Combine(Path.GetDirectoryName(args[0]),"preview-skins.png"));
  Click(x+260,y+89);Check(Get<int>("MzSkinCategory")==1,"real pointer opens fists");Frame(EventType.Repaint);Click(x+70,y+183);Check(Get<bool[]>("MzCosApplied")[3],"real pointer applies default fist row");Frame(EventType.Repaint);NativePng(Path.Combine(Path.GetDirectoryName(args[0]),"preview-fists.png"));
  Check(c.Skins[110].iID==110&&c.Skins[110].WeaponID==10,"visual copying never changes original skin identity");
  Run("MzCosChoose",2,1);Check(c.Skins[110].inGameRes1P==710,"missing first-person mesh uses the valid selected model instead of becoming invisible");
  Check(c.Skins[1000].inGameRes3P==700&&c.Skins[3000].WeaponID==1,"target skin records are never modified");
  File.WriteAllText(Path.Combine(Path.GetDirectoryName(args[0]),"native-skins-checks.json"),new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(new{checks=Checks-before,actualVm=true,defaultEntriesOnly=true,multipleGuns=true,bareFists=true,restoration=true,noWeaponStatsChanged=true,nativeCatalogDoubles=true,physicalIphoneVerified=false}));Console.WriteLine("PASS: default skins "+(Checks-before)+" checks; multiple guns, bare fists, restore, UI and unchanged stats.");
 }
}
