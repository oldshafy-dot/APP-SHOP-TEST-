using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using COW;
using COW.GamePlay;
unsafe static partial class MizzeRuntimeTest {
 static void CosTick(){Time.Now+=3.1f;Time.Frame++;Run("MzCosTick");}
 static void CosDrain(){for(int i=0;i<2000;i++){Time.Now+=.016f;Time.Frame++;Run("MzCosTick");if(Get<bool>("MzCatalogSkinsDone")&&Get<bool>("MzCatalogClothesDone"))return;}throw new Exception("catalog did not finish");}
 static void CosSuit(uint id,uint avatar,bool def) {
  var suit=new AvatarSuitData{SuitID=id,AvatarID=avatar,SkillID=avatar==1?(uint)2206:0,IsDefault=def,SuitName=id==1?"Alok":id==2?"Bộ chiến binh":id==3?"Bộ nữ":"Bộ "+id};
  uint[] parts=new uint[4];for(int j=0;j<4;j++){uint p=id*100+(uint)j+1;parts[j]=p;AvatarWardrobeDataManager.instance.Clothes[p]=new AvatarWardrobeData{iID=p,avatarID=avatar,setID=id,wardrobeType=(byte)j,recipeHashInLobby=(int)p*10,recipeHashInGame=(int)p*10+1,recipeHashInLobby_F=111,recipeHashInGame_F=222,ClothesExtIndex=(ushort)id,ClothesExt_EffectIndex=(ushort)(id+10)};}
  suit.HeadSlotItemID=parts[0];suit.ChestSlotItemID=parts[1];suit.LegsSlotItemID=parts[2];suit.FeetSlotItemID=parts[3];AvatarProfileDataManager.instance.Suits[id]=suit;
 }
 static void NativeCosmeticsChecks(string[] args) {
  int before=Checks;Player local,enemy;R11Setup(out local,out enemy);Set("MzOpen",true);Set("MzOpenAnim",1f);Set("MzChooseLanguage",false);Set("MzTab",4);
  var collection=CollectionDataManager.instance;collection.Emotes[909000001]=new EmoteData{iID=909000001,sortId=9,sourceTypeKey=10,Privileges=new object(),animationResIDMale=10,animationResIDFemale=11};var hello=collection.Emotes[909000001];object priv=hello.Privileges;
  for(uint i=0;i<12;i++){uint skin=1000+i,emote=909000100+i;collection.Skins[skin]=new WeaponSkinData{iID=skin,WeaponID=10+i,SkinLevel=7};GCommon.UIModelManager.Upgrader.Rewards[skin]=emote;collection.Emotes[emote]=new EmoteData{iID=emote,animationResIDMale=100+(int)i,animationResIDFemale=200+(int)i,propID=500+(int)i,VFXMaleIngame=new List<int>{(int)i}};}
  collection.Skins[2000]=new WeaponSkinData{iID=2000,WeaponID=10,SkinLevel=6};GCommon.UIModelManager.Upgrader.Rewards[2000]=909000500;collection.Emotes[909000500]=new EmoteData{animationResIDMale=123};
  CSSharedAvatarDataManager.instance.Avatars.Add(new CSSharedAvatarData{iID=1,name="Alok",gender=0});CSSharedAvatarDataManager.instance.Avatars.Add(new CSSharedAvatarData{iID=2,name="Other",gender=0});CSSharedAvatarDataManager.instance.Avatars.Add(new CSSharedAvatarData{iID=3,name="Female",gender=1});
  CosSuit(1,1,true);CosSuit(2,2,false);CosSuit(3,3,false);CosSuit(4,2,false);CosSuit(5,2,false);CosSuit(6,2,false);CosSuit(7,2,false);CosSuit(8,2,false);CosSuit(9,2,false);
  AvatarWardrobeDataManager.instance.Clothes.Remove(901);Run("MzCosRefresh");CosDrain();
  Check(Get<int[]>("MzCosCount")[0]==12,"Lv7 list uses weapon reward mappings and excludes Lv6");Check(Get<string[][]>("MzCosNames")[0][0].Contains("M1887"),"native weapon names are included");

  Check(!Get<bool[]>("MzCosEnabled")[0]&&!Get<bool[]>("MzCosEnabled")[1],"both cosmetic overrides default off");
  Run("MzCosChoose",0,0);Check(Get<bool[]>("MzCosApplied")[0]&&hello.animationResIDMale==100&&hello.animationResIDFemale==200&&hello.propID==500,"Hello receives selected native visual resources for both genders");
  Check(hello.iID==909000001&&hello.sortId==9&&hello.sourceTypeKey==10&&ReferenceEquals(priv,hello.Privileges),"Hello identity and ownership fields preserved");Check(collection.Emotes[909000100].animationResIDMale==100,"selected emote record remains unchanged");
  Run("MzCosChoose",0,1);Check(hello.animationResIDMale==101,"changing selection replaces previous visuals");Run("MzCosToggle",0);Check(hello.animationResIDMale==10&&hello.animationResIDFemale==11&&hello.propID==0,"off restores all original visuals");
  Run("MzCosChoose",0,0);hello.propID=999;Run("MzCosToggle",0);Check(hello.propID==999&&hello.animationResIDMale==10,"restore preserves newer external writes");hello.propID=0;
  var target=collection.Emotes[909000100];target.animationResIDMale=0;target.animationResIDFemale=0;Run("MzCosChoose",0,0);Check(!Get<bool[]>("MzCosApplied")[0]&&hello.animationResIDMale==10,"missing animation fails without writes");target.animationResIDMale=100;target.animationResIDFemale=200;
  Run("MzCosChoose",0,0);Set("MzOpen",false);Set("MzUiHidden",true);CosTick();Check(hello.animationResIDMale==100,"Hello override remains active with menu hidden");
  var oldHello=hello;hello=new EmoteData{iID=909000001,animationResIDMale=20,animationResIDFemale=21};collection.Emotes[909000001]=hello;CosTick();Check(oldHello.animationResIDMale==10&&hello.animationResIDMale==100,"emote reload restores old record and applies replacement");
  Set("MzLeaseDeadline",0f);Run("MzCosTick");Check(hello.animationResIDMale==20,"expiry restores Hello");Set("MzLeaseDeadline",100000f);Set("MzUiHidden",false);Set("MzOpen",true);
  Set("MzTab",4);Frame(EventType.Repaint);float x=Get<float>("MzPanelX"),y=Get<float>("MzPanelY");
  Check(GUI.Calls.Any(d=>d.Text=="EMOTE")&&GUI.Calls.Any(d=>d.Text=="ĐỒ"),"bottom navigation exposes both new panels");
  Click(x+70,y+76+87);Check(Get<bool[]>("MzCosApplied")[0],"real pointer selects an emote row");
  Click(x+330,y+76+273);Check(Get<int[]>("MzCosPage")[0]==1,"real pointer advances pagination");Click(x+40,y+76+273);Check(Get<int[]>("MzCosPage")[0]==0,"previous returns to first page");
  Click(x+90,y+76+48);var keyboard=Get<TouchScreenKeyboard>("MzCosKeyboard");Check(keyboard!=null,"search opens native keyboard");keyboard.text="M1887";keyboard.status=TouchScreenKeyboard.Status.Done;Run("MzCosTick");Check(Get<string[]>("MzCosQuery")[0]=="M1887","search accepts keyboard result");
  Frame(EventType.Repaint);Check(GUI.Calls.Count(d=>d.Text!=null&&d.Text.Contains("Lv7"))==1,"search filters rendered catalog by native weapon name");Click(x+330,y+76+48);Check(Get<string[]>("MzCosQuery")[0]=="","all clears search");
  Set("MzTabAnim",4f);Frame(EventType.Repaint);NativePng(Path.Combine(Path.GetDirectoryName(args[0]),"preview-emote.png"));
  Click(x+15+5*50+24,y+415);Check(Get<int>("MzTab")==5,"real bottom navigation opens outfit tab");Set("MzTabAnim",5f);Frame(EventType.Repaint);NativePng(Path.Combine(Path.GetDirectoryName(args[0]),"preview-outfits.png"));
  Check(GUI.Calls.All(d=>d.Text==null||!d.Text.ToLowerInvariant().Contains("ihax")),"visible UI has no IHax branding");
  File.WriteAllText(Path.Combine(Path.GetDirectoryName(args[0]),"native-cosmetics-checks.json"),new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(new{checks=Checks-before,actualVm=true,nativeCatalogDoubles=true,emoteRewardMapping=true,restoreOnExpiry=true,realPointerAndKeyboard=true,physicalIphoneVerified=false,realAssetsLoaded=false}));
  Console.WriteLine("PASS: cosmetics "+(Checks-before)+" checks; catalog, Hello/partial catalogs, restoration, context and real UI input.");
 }
}
