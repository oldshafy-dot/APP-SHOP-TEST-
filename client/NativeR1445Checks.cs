using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using COW;
using COW.GamePlay;
unsafe static partial class MizzeRuntimeTest {
 static void NativeR1445Checks(string[] args){
  int before=Checks;Player local,target;R11Setup(out local,out target);Run("MzCosInit");
  var c=CollectionDataManager.instance;var gm=OLNGGBOMAAE.instance;
  gm.Weapons[10]=new JLKLCBKGBAO{Id=10,ENDGMIAMJMJ=110,PMPCPJMKEAD=new MzDefaultItemDouble{KPEDHHLFHOA=10}};gm.Weapons[1]=new JLKLCBKGBAO{Id=1,PMPCPJMKEAD=new MzDefaultItemDouble()};
  c.Skins[110]=new WeaponSkinData{iID=110,WeaponID=10,inGameRes3P=10};c.Skins[1000]=new WeaponSkinData{iID=1000,WeaponID=10,SkinLevel=7,inGameRes3P=700,previewRes=701};
  c.Skins[3000]=new WeaponSkinData{iID=3000,WeaponID=1,SkinLevel=5,inGameRes3P=900,SecondaryMesh=903,FireEffect=906,SecondFireEffect=907,ForeArm=true};
  foreach(uint id in new uint[]{1101,1102,301,302,303,401,402,501})OutfitFixtureItem(id,id>=1100?(byte)11:(byte)(id/100));
  CSSharedItemDataManager.instance.Items[302]=new CSSharedItemData{Name="Đấu sĩ huyền thoại"};CSSharedItemDataManager.instance.Items[303]=new CSSharedItemData{Name="Áo khoác da Biker"};CSSharedItemDataManager.instance.Items[1102]=new CSSharedItemData{Name="Tóc trắng"};CSSharedItemDataManager.instance.Items[402]=new CSSharedItemData{Name="Quần đen"};
  local.OutfitAvatar=new AvatarManager{AvatarId=12345};local.OutfitAvatar.m_PAvatarData.IKPNCCINCCM=new List<uint>{1101,301,401,501};local.Weapon=new LLKBKJNHFAO{Owner=local,Base=gm.Weapons[10],Visual=c.Skins[110],SkinId=110,Ammo=17,NativeDamage=40};
  Run("MzCosRefresh");CosDrain();Check(Get<string[][]>("MzCosNames")[2][0]=="M1887 Lv7"&&Get<string[][]>("MzCosNames")[3][0]=="Nắm đấm Lv5","catalog labels use only readable weapon/level names without IDs");
  Get<string[]>("MzCosQuery")[2]="1000";Run("MzCosFilter",2);Check(Get<int[]>("MzCosMatchCount")[2]==1,"internal ID lookup remains available without putting IDs in visible labels");Get<string[]>("MzCosQuery")[2]="";
  Set("MzOpen",true);Set("MzOpenAnim",1f);Set("MzChooseLanguage",false);Set("MzTab",6);Set("MzTabAnim",6f);Set("MzSkinCategory",0);Frame(EventType.Repaint);float x=Get<float>("MzPanelX"),y=Get<float>("MzPanelY");
  Check(GUI.Calls.Any(d=>d.Text=="Tìm tên súng")&&GUI.Calls.Any(d=>d.Text=="M1887 Lv7")&&!GUI.Calls.Any(d=>d.Text=="COMBO SKIN"||d.Text=="COMBO ÁO"),"gun tab has short names, clear search and no outfit combo category");
  Check(GUI.Calls.Any(d=>d.Text!=null&&d.Text.StartsWith("Chưa bật")),"inactive skin state is explicit before choosing a row");Click(x+90,y+183);Frame(EventType.Repaint);Check(Get<bool[]>("MzCosApplied")[2]&&GUI.Calls.Any(d=>d.Text=="M1887 Lv7 ✓")&&GUI.Calls.Any(d=>d.Text=="Tắt mod súng"),"one row tap applies the gun skin and exposes its selected mark and off action");NativePng(Path.Combine(Path.GetDirectoryName(args[0]),"preview-mod-guns-r1445.png"));
  Click(x+170,y+76+268+15);Frame(EventType.Repaint);Check(!Get<bool[]>("MzCosApplied")[2]&&GUI.Calls.Any(d=>d.Text=="M1887 Lv7")&&!GUI.Calls.Any(d=>d.Text=="M1887 Lv7 ✓"),"turning off removes the misleading active mark but keeps the saved choice");
  Set("MzTab",5);Set("MzTabAnim",5f);Set("MzOutfitView",0);Frame(EventType.Repaint);Check(GUI.Calls.Any(d=>d.Text=="TỪNG PHẦN")&&GUI.Calls.Any(d=>d.Text=="COMBO ÁO")&&GUI.Calls.Any(d=>d.Text=="Áo"),"outfit tab contains both the original part picker and the new combo subtab");NativePng(Path.Combine(Path.GetDirectoryName(args[0]),"preview-outfit-parts-r1445.png"));
  Click(x+260,y+76+13);Frame(EventType.Repaint);Check(Get<int>("MzOutfitView")==1&&GUI.Calls.Any(d=>d.Text=="Đấu sĩ huyền thoại")&&GUI.Calls.Any(d=>d.Text=="Áo khoác da Biker"),"the outfit combo subtab opens both preset shirts through the real pointer");
  Click(x+100,y+76+32+70+20);OutfitWait();Frame(EventType.Repaint);Check(local.OutfitAvatar.m_PAvatarData.IKPNCCINCCM.Contains(302)&&Get<bool[]>("MzCosApplied")[1],"one combo tap applies the actual outfit without an extra enable switch");NativePng(Path.Combine(Path.GetDirectoryName(args[0]),"preview-combo-outfits-r1445.png"));
  Run("MzCosChoose",3,0);AvatarPropManager.FailRightOnce=true;Run("MzFistClear");VisualTick();var props=(AvatarPropManager)Get<object>("MzFistProps");Check(props!=null&&props.Left==903&&props.LeftRendered,"one hand failing to load does not prevent the other hand from building and rendering");VisualTick();VisualTick();props=(AvatarPropManager)Get<object>("MzFistProps");
  Check(props.Right==900&&props.Left==903&&props.RightRendered&&props.LeftRendered,"retry fills the missing hand with the selected primary and secondary fist meshes");Check(props.RightForearmParent!=null&&props.LeftForearmParent!=null,"forearm fist skins retain independent native forearm parent caches");Check(props.LeftFire==907,"left-hand fist uses its native secondary fire effect when present");
  int builds=AvatarPropManager.Builds;props.ShowPropWeaponMesh(false);VisualTick();Check(props.RightRendered&&props.LeftRendered&&AvatarPropManager.Builds==builds,"hidden renderers are shown again without recreating either mesh");
  props.LoseLeft();VisualTick();Check(props.Left==903&&props.RightRendered&&props.LeftRendered&&AvatarPropManager.Builds==builds+1,"recycled left glove is rebuilt independently while the right glove stays intact");
  Check(local.Weapon.SkinId==110&&local.Weapon.Ammo==17&&local.Weapon.NativeDamage==40,"fist repair preserves native held-weapon identity, ammo and damage");
  GameFacade.Match=null;GameFacade.Local=null;UIMaleAvatar.Local=new UIMaleAvatar{State=new UIAvatarState{AvatarID=444,IsLocalAvatar=true},Hand=1000};VisualTick();props=(AvatarPropManager)Get<object>("MzFistProps");Check(props!=null&&props.RightRendered&&props.LeftRendered,"lobby avatar holding a gun also renders both custom gloves");Run("MzCosToggle",3);Check(Get<object>("MzFistProps")==null&&!props.Visible,"fists off clears the independent renderer for both hands");
  // Bare fists can have a nonzero native default ID. That does not prove that the game built the second glove.
  GameFacade.Match=new HGLGCJPLLHH();GameFacade.Local=local;gm.Weapons[1].ENDGMIAMJMJ=100;c.Skins[100]=new WeaponSkinData{iID=100,WeaponID=1};local.Weapon=new LLKBKJNHFAO{Owner=local,Base=gm.Weapons[1],SkinId=100};Run("MzCosChoose",3,0);VisualTick();props=(AvatarPropManager)Get<object>("MzFistProps");
  Check(props!=null&&props.Left==903&&props.LeftRendered&&props.Right==900,"bare-fist rendering retains the primary model needed by native secondary visibility");
  local.Weapon=new LLKBKJNHFAO{Owner=local,Base=gm.Weapons[10],SkinId=110};VisualTick();Check(System.Object.ReferenceEquals(props,Get<object>("MzFistProps"))&&props.Right==900&&props.RightRendered&&props.LeftRendered,"switching from native bare fists to a gun restores both independent gloves");Run("MzCosToggle",3);
  File.WriteAllText(Path.Combine(Path.GetDirectoryName(args[0]),"native-r1445-checks.json"),new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(new{checks=Checks-before,actualVm=true,compactCatalogLabels=true,outfitComboMoved=true,explicitOnOffState=true,independentHandRecovery=true,forearmParents=true,nativeRendererVisibility=true,physicalDeviceVerified=false}));Console.WriteLine("PASS: R14.45 "+(Checks-before)+" mod UI and dual-fist checks.");
 }
}
