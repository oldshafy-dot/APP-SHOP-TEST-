using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using COW;
using COW.GamePlay;
unsafe static partial class MizzeRuntimeTest {
 static uint OutfitFixtureItem(uint id,byte slot){AvatarWardrobeDataManager.instance.Clothes[id]=new AvatarWardrobeData{iID=id,wardrobeType=slot,recipeHashInLobby=(int)id+100,recipeHashInGame=(int)id+200,recipeHashInLobby_F=(int)id+300,recipeHashInGame_F=(int)id+400};return id;}
 static void OutfitRender(){Time.Now+=.3f;Time.Frame++;Run("MzCosTick");}
 static void OutfitWait(){for(int i=0;i<100&&Get<bool>("MzOutfitPending");i++)OutfitRender();}
 static void NativeOutfitChecks(string[] args) {
  int before=Checks;Player local,target;R11Setup(out local,out target);CollectionDataManager.instance.Skins[1]=new WeaponSkinData{iID=1,WeaponID=10,SkinLevel=0};
  var original=new List<uint>();int[] slots={11,1,7,8,3,4,5,12,2,6,13,14};for(int i=0;i<slots.Length;i++)for(uint j=1;j<=4;j++)OutfitFixtureItem((uint)(slots[i]*100)+j,(byte)slots[i]);
  original.AddRange(new uint[]{1101,101,701,801,301,401,501,201});
  var manager=new AvatarManager{AvatarId=12345};manager.m_PAvatarData.IKPNCCINCCM=new List<uint>(original);local.OutfitAvatar=manager;Set("MzOutfitRandom",new Random(414));Run("MzCosRefresh");CosDrain();
  Check(Get<bool>("MzCatalogClothesDone"),"wardrobe indexing finishes in the VM");Check(!Get<bool[]>("MzCosEnabled")[1],"clothing mod starts off");
  int calls=manager.Builds;UIModelAvatar.Ready=false;Run("MzOutfitPick",3);Check(Get<bool>("MzOutfitPending"),"shirt tap queues an actual native clothes request");OutfitRender();
  Check(manager.Builds==calls&&manager.m_PAvatarData.IKPNCCINCCM.SequenceEqual(original),"unready assets never clear or rebuild the current model");Check(UIModelAvatar.LoadChecks>0,"native recipe check requests loading with checkLoad true");
  UIModelAvatar.Ready=true;OutfitWait();uint shirt=Get<uint[]>("MzOutfitSelected")[3];Check(shirt!=0&&shirt!=301&&manager.m_PAvatarData.IKPNCCINCCM.Contains(shirt),"shirt changes in the native in-game renderer");
  Check(manager.m_PAvatarData.IKPNCCINCCM.Contains(401)&&manager.m_PAvatarData.IKPNCCINCCM.Contains(501)&&manager.m_PAvatarData.IKPNCCINCCM.Contains(1101),"shirt change preserves trousers, shoes and hair");Check(!manager.LastFlag,"native rendering uses the normal false mode");
  Run("MzOutfitPick",4);OutfitWait();uint legs=Get<uint[]>("MzOutfitSelected")[4];Check(manager.m_PAvatarData.IKPNCCINCCM.Contains(shirt)&&manager.m_PAvatarData.IKPNCCINCCM.Contains(legs),"mixing the next body part retains the prior shirt");
  Run("MzOutfitPick",3);OutfitWait();Check(Get<uint[]>("MzOutfitSelected")[3]!=shirt,"repeated tap picks a different shirt");
  for(int cat=0;cat<8;cat++){Run("MzOutfitPick",cat);OutfitWait();Check(Get<uint[]>("MzOutfitButtons")[cat]!=0,"category calls the renderer for "+cat);}
  uint set=Get<uint[]>("MzOutfitSelected")[12];Check(set!=0&&!manager.m_PAvatarData.IKPNCCINCCM.Any(id=>{uint s=AvatarWardrobeDataManager.instance.Clothes[id].wardrobeType;return s==3||s==4||s==5;}),"full-body set replaces shirt, trousers and shoes together");
  Run("MzOutfitPick",3);OutfitWait();Check(Get<uint[]>("MzOutfitSelected")[12]==0&&!manager.m_PAvatarData.IKPNCCINCCM.Contains(set),"a separate shirt leaves full-body mode");
  Run("MzOutfitRestore");Check(manager.m_PAvatarData.IKPNCCINCCM.SequenceEqual(original)&&!Get<bool[]>("MzCosApplied")[1],"restore returns the exact original wardrobe list");
  int builds=manager.Builds;Run("MzOutfitPick",3);UIModelAvatar.Ready=false;OutfitRender();Time.Now+=16;OutfitRender();Check(!Get<bool>("MzOutfitPending")&&manager.Builds==builds,"asset timeout keeps original geometry intact");UIModelAvatar.Ready=true;
  Run("MzOutfitPick",3);manager.AvatarId=98765;OutfitRender();Check(!Get<bool>("MzOutfitPending"),"character change cancels the old pending request");
  manager.Female=true;Run("MzOutfitPick",3);OutfitWait();Check(Get<uint>("MzOutfitAvatar")==98765&&Get<bool>("MzOutfitFemale")&&manager.Builds>builds,"female non-Alok character uses her own native recipe path");
  Run("MzOutfitRestore");manager.Female=false;manager.AvatarId=55555;Run("MzOutfitPick",5);OutfitWait();Check(Get<uint>("MzOutfitAvatar")==55555&&manager.m_PAvatarData.IKPNCCINCCM.Any(id=>id>=502&&id<=504),"another arbitrary character can change shoes");
  Set("MzLeaseDeadline",0f);Run("MzCosTick");Check(manager.m_PAvatarData.IKPNCCINCCM.SequenceEqual(original),"expired session restores local outfit");Run("MzOutfitPick",3);Check(!Get<bool>("MzOutfitPending"),"locked UI never queues clothes");Set("MzLeaseDeadline",100000f);
  var match=GameFacade.Match;GameFacade.Match=null;var lobby=new UIMaleAvatar{Female=true,State=new UIAvatarState{AvatarID=76543,IsLocalAvatar=true,Clothes=new List<uint>(original),SkinColor=42}};UIMaleAvatar.Local=lobby;
  Run("MzOutfitPick",3);OutfitWait();Check(lobby.Builds==1&&lobby.State.Clothes.Any(id=>id>=302&&id<=304),"lobby uses ForceUpdateState on a clone");Check(lobby.State.AvatarID==76543&&lobby.State.SkinColor==42,"lobby clone preserves character and skin color");Run("MzOutfitRestore");Check(lobby.State.Clothes.SequenceEqual(original),"lobby restore uses original clothes");GameFacade.Match=match;
  Run("MzOutfitPick",3);manager.FailOnce=true;OutfitWait();Check(manager.m_PAvatarData.IKPNCCINCCM.SequenceEqual(original),"native failure restores the prior complete wardrobe");
  Set("MzOpen",true);Set("MzOpenAnim",1f);Set("MzTab",5);Set("MzTabAnim",5f);Set("MzChooseLanguage",false);Frame(EventType.Repaint);float x=Get<float>("MzPanelX"),y=Get<float>("MzPanelY");
  foreach(string label in new[]{"Tóc","Mũ / Đầu","Mặt nạ / Kính","Áo","Quần","Giày","Bộ liền thân","Phụ kiện khác"})Check(GUI.Calls.Any(d=>d.Text==label),"real panel exposes random-part button "+label);
  Click(x+200,y+76+64+43+18);OutfitWait();Check(Get<uint[]>("MzOutfitSelected")[3]!=0,"real pointer on Áo reaches the native renderer");Frame(EventType.Repaint);NativePng(Path.Combine(Path.GetDirectoryName(args[0]),"preview-outfit-parts.png"));Run("MzOutfitRestore");
  // A large catalog must not be traversed in a single OnGUI input or repaint.
  var skins=CollectionDataManager.instance.Skins;skins.Clear();for(uint i=1;i<=25000;i++)skins[i]=new WeaponSkinData{iID=i,WeaponID=10,SkinLevel=0};
  for(uint i=20000;i<30000;i++)OutfitFixtureItem(i,3);Run("MzCosRefresh");int scans=Get<int>("MzCatalogScans");
  Set("MzTab",4);Frame(EventType.MouseDown,x+44,y+415);Frame(EventType.MouseUp,x+44,y+415);Check(Get<int>("MzCatalogScans")==scans,"tab input events do not scan native catalogs");
  Time.Now+=.016f;Time.Frame++;Run("MzCosTick");Check(Get<int>("MzCatalogSkinRows")<=48&&Get<int>("MzCatalogClothRows")<=48,"first background slice processes at most 48 rows of each catalog");
  int rows=Get<int>("MzCatalogSkinRows");Run("MzCosTick");Check(Get<int>("MzCatalogSkinRows")==rows,"multiple OnGUI passes in one frame do not repeat the slice");CosDrain();Check(Get<int>("MzCatalogMaxSteps")<=96,"all background slices have a fixed row ceiling");
  scans=Get<int>("MzCatalogScans");int fields=Get<int>("MzMetaFieldMisses"),methods=Get<int>("MzMetaMethodMisses");
  for(int i=0;i<120;i++){Set("MzTab",i%3+4);Set("MzCosNext",0f);Time.Now+=.016f;Time.Frame++;Run("MzCosTick");}
  Check(Get<int>("MzCatalogScans")==scans,"switching the new tabs repeatedly reuses the catalog cache");Check(Get<int>("MzMetaFieldMisses")==fields&&Get<int>("MzMetaMethodMisses")==methods,"warm tab switching reuses native reflection metadata");
  File.WriteAllText(Path.Combine(Path.GetDirectoryName(args[0]),"native-outfits-checks.json"),new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(new{checks=Checks-before,actualVm=true,nativeRendererCalled=true,eightRandomParts=true,allAvatarIds=true,maleAndFemale=true,lobbyAndMatch=true,waitForAssets=true,exactRestore=true,backgroundSkinRows=25000,backgroundClothRows=10048,maxRowsPerFrame=Get<int>("MzCatalogMaxSteps"),noTabInputScan=true,metadataCache=true,physicalIphoneVerified=false}));
  Console.WriteLine("PASS: outfits/performance "+(Checks-before)+" checks; native renderer, all characters, random parts, asset gating and bounded catalogs.");
 }
}
