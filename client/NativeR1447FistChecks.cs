using System;
using System.IO;
using COW;
using COW.GamePlay;
unsafe static partial class MizzeRuntimeTest {
 static void NativeR1447FistChecks(string[] args){
  int before=Checks;Player local,enemy;R11Setup(out local,out enemy);Run("MzCosInit");
  var c=CollectionDataManager.instance;var gm=OLNGGBOMAAE.instance;
  gm.Weapons[1]=new JLKLCBKGBAO{Id=1,ENDGMIAMJMJ=100,PMPCPJMKEAD=new MzDefaultItemDouble()};
  gm.Weapons[10]=new JLKLCBKGBAO{Id=10,ENDGMIAMJMJ=110,PMPCPJMKEAD=new MzDefaultItemDouble{KPEDHHLFHOA=10,DLMIEFLMLFP=10}};
  c.Skins[100]=new WeaponSkinData{iID=100,WeaponID=1};c.Skins[110]=new WeaponSkinData{iID=110,WeaponID=10,inGameRes3P=10,SecondFireSound=12};
  c.Skins[3000]=new WeaponSkinData{iID=3000,WeaponID=1,SkinLevel=5,inGameRes3P=900,SecondaryMesh=903,FireEffect=906,SecondFireEffect=907};
  c.Skins[1000]=new WeaponSkinData{iID=1000,WeaponID=10,SkinLevel=7,inGameRes3P=700,FireEffect=703,SecondFireSound=709};
  local.OutfitAvatar=new AvatarManager{AvatarId=555};var fists=new LLKBKJNHFAO{Owner=local,Base=gm.Weapons[1],SkinId=100};var gun=new LLKBKJNHFAO{Owner=local,Base=gm.Weapons[10],SkinId=110,Visual=c.Skins[110],Ammo=19,NativeDamage=42};
  local.Weapon=fists;local.RenderInventory=new RenderInventoryDouble{Weapons=new[]{fists,gun}};
  Run("MzCosRefresh");CosDrain();Run("MzCosChoose",3,0);AvatarPropManager.RequirePrimaryForSecondaryVisibility=true;
  try {
   VisualTick();var props=(AvatarPropManager)Get<object>("MzFistProps");
   Check(props!=null&&props.Right==900&&props.Left==903&&props.LeftRendered,"native secondary visibility has its required primary mesh even for a nonzero bare-fist default skin");
   var right=(MzFistVisibilityDouble)typeof(AvatarPropManager).GetField("m_PropWeapon",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).GetValue(props);
   var nativeRight=new UnityEngine.GameObject("native-glove"){activeInHierarchy=false};var nativeRenderer=new UnityEngine.MeshRenderer{gameObject=nativeRight,enabled=true};nativeRight.Components.Add(nativeRenderer);var nativeManager=new MzFistNativeManagerDouble{m_PropWeapon=nativeRight,m_CurrentPropWeapon=900};local.NativeFistProps=nativeManager;VisualTick();Check(right.Active,"an inactive game right glove cannot hide the independent custom right glove");
   nativeRight.activeInHierarchy=true;nativeRenderer.enabled=false;VisualTick();Check(right.Active,"an active native GameObject with a hidden renderer cannot hide the independent right glove");
   nativeRenderer.enabled=true;nativeManager.m_CurrentPropWeapon=10;VisualTick();Check(right.Active,"a stale visible native mesh for a different resource cannot suppress the chosen right glove");
   nativeManager.m_CurrentPropWeapon=900;VisualTick();Check(!right.Active&&props.LeftRendered,"only a matching native resource with an enabled visible mesh renderer suppresses the duplicate custom right glove");
   fists.SkinId=0;gm.Weapons[1].ENDGMIAMJMJ=0;VisualTick();Check(!right.Active&&props.LeftRendered,"a zero default skin ID also uses actual native glove visibility instead of guessing from the ID");
   fists.SkinId=100;gm.Weapons[1].ENDGMIAMJMJ=100;local.NativeFistProps=null;VisualTick();Check(right.Active&&props.LeftRendered,"losing the native right glove shows both independent gloves again");
   int builds=AvatarPropManager.Builds;props.ShowPropWeaponMesh(false);VisualTick();
   Check(props.LeftRendered&&AvatarPropManager.Builds==builds,"bare-fist left renderer becomes visible again without rebuilding either glove");
   props.LoseLeft();VisualTick();Check(props.LeftRendered&&props.Left==903&&AvatarPropManager.Builds==builds+1,"lost secondary glove recovers while retaining the valid primary cache");
   local.Weapon=gun;VisualTick();Check(System.Object.ReferenceEquals(props,Get<object>("MzFistProps"))&&props.RightRendered&&props.LeftRendered,"switching to a gun reuses both glove caches and restores their visibility");
   Check(gun.SkinId==110&&gun.Ammo==19&&gun.NativeDamage==42&&fists.SkinId==100,"two-hand recovery never rewrites held identities, ammunition or damage");Run("MzCosToggle",3);
   Run("MzCosChoose",2,0);VisualTick();VisualTick();int back=local.OutfitAvatar.BackRebuilds,held=local.OutfitAvatar.WeaponRebuilds;
   Check(gun.Base.PMPCPJMKEAD.KPEDHHLFHOA==700,"chosen gun keeps its model resources while equipped");
   local.Weapon=fists;VisualTick();VisualTick();
   Check(local.OutfitAvatar.BackRebuilds==back+1&&local.OutfitAvatar.WeaponRebuilds==held+1,"moving a modded gun to the back refreshes its mount even when the new held fists have no mod");
   Check(gun.Base.PMPCPJMKEAD.KPEDHHLFHOA==700&&gun.Visual.FireEffect==703&&gun.Visual.SecondFireSound==709,"back-mounted gun retains its selected mesh and original cosmetic effect resources");
   back=local.OutfitAvatar.BackRebuilds;for(int i=0;i<20;i++)VisualTick();Check(local.OutfitAvatar.BackRebuilds==back,"an unchanged back-mounted gun is not rebuilt every skin tick");
   local.Weapon=null;VisualTick();VisualTick();Check(local.OutfitAvatar.BackRebuilds==back+1,"a transition to an empty held slot also refreshes a retained back-mounted gun");
   Run("MzCosToggle",2);Check(gun.Base.PMPCPJMKEAD.KPEDHHLFHOA==10&&gun.SkinId==110&&gun.Ammo==19&&gun.NativeDamage==42&&gun.Visual.SecondFireSound==12,"turning mods off restores back-gun resources with gameplay data intact");
  } finally {AvatarPropManager.RequirePrimaryForSecondaryVisibility=false;}
  File.WriteAllText(Path.Combine(Path.GetDirectoryName(args[0]),"native-r1447-fist-checks.json"),new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(new{checks=Checks-before,actualVm=true,nativeSecondaryDependsOnPrimary=true,backRefreshOnUnmoddedHeldSlot=true,unchangedDamageAndIdentity=true,nativePunchEventOrDeviceEffectsVerified=false,physicalDeviceVerified=false}));Console.WriteLine("PASS: R14.47 "+(Checks-before)+" dual-fist and back-gun checks.");
 }
}
