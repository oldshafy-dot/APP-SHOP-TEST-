// Offline doubles for exact native render entry points, excluded from the shipped patch.
using System;
using System.Collections.Generic;
namespace COW {
 public partial class WeaponSkinData {
  public int PrimaryFireSound;public int get_FireSound(){return PrimaryFireSound;}
  public int ParticleRes,FireEffect,SecondFireEffect,SecondFireSound,IngameHitEffect,HUDHitEffect,IngameKillEffect,PrivilegeChangeWeaponMale,PrivilegeReloadWeaponFemale;
  public int SecondaryMesh,SecondaryParticle,MeleeEffect;public bool ForeArm,ZInverse;
  public int get_inGameRes3PSecond(){return SecondaryMesh;}public int get_ParticleResSecond(){return SecondaryParticle;}
  public int get_PreviewMeleeRunEffect(){return MeleeEffect;}public bool get_FistUseForeArm(){return ForeArm;}public bool get_FistRightZScaleInverse(){return ZInverse;}
 }
 public class UIModelInventory {public HashSet<uint> Owned=new HashSet<uint>();public bool CheckIsOwned(uint id){return Owned.Contains(id);}}
 public class AvatarPropManager {
  public static int Creates,Clears,Builds;public static bool RequirePrimaryForSecondaryVisibility;public static bool AssetsReady=true;public static List<AvatarPropManager> All=new List<AvatarPropManager>();
  private object m_PropWeapon,m_PropSecondaryWeapon,m_ParentRight,m_ParentLeft,m_ParentRightForeArm,m_ParentLeftForeArm,m_PropFireEffect,m_PropSecondaryFireEffect,m_PropMeleeRunEffect,m_PropSecondaryMeleeRunEffect;
  private int m_CurrentPropWeapon,m_CurrentSecondaryPropWeapon;
  public object Owner;public bool Local,Visible;
  public bool RightRendered {get{var m=m_PropWeapon as COW.GamePlay.MzFistVisibilityDouble;return m!=null&&m.Active&&m.RenderEnabled;}set{var m=m_PropWeapon as COW.GamePlay.MzFistVisibilityDouble;if(m!=null)m.RenderEnabled=value;}}
  public bool LeftRendered {get{var m=m_PropSecondaryWeapon as COW.GamePlay.MzFistVisibilityDouble;return m!=null&&m.Active&&m.RenderEnabled;}set{var m=m_PropSecondaryWeapon as COW.GamePlay.MzFistVisibilityDouble;if(m!=null)m.RenderEnabled=value;}}
public static bool FailRightOnce,FailLeftOnce;public object RightForearmParent {get{return m_ParentRightForeArm;}}public object LeftForearmParent {get{return m_ParentLeftForeArm;}}public int LeftFire {get{return Convert.ToInt32(m_PropSecondaryFireEffect);}}public int Right,Left,Particle,SecondaryParticle,Fire,Melee;public bool ForeArm,ZInverse;
  public AvatarPropManager(object owner,bool local){Owner=owner;Local=local;Creates++;All.Add(this);}
  private void UpdateWeaponItem(int resource,int particle,int fire,int original,int melee,ref object mesh,ref int current,ref object parent,ref object effect,ref object run,bool secondary,bool left,bool forearm,bool inverse,bool skip){
   Builds++;if(left&&FailLeftOnce){FailLeftOnce=false;throw new Exception("left asset failed");}if(!left&&FailRightOnce){FailRightOnce=false;throw new Exception("right asset failed");}if(!AssetsReady)return;if(mesh==null)mesh=new COW.GamePlay.MzFistVisibilityDouble();current=resource;if(parent==null)parent=new object();effect=fire;run=melee;
   if(left){Left=resource;SecondaryParticle=particle;}else{Right=resource;Particle=particle;}Fire=fire;Melee=melee;ForeArm=forearm;ZInverse=inverse;
  }
  public void ShowPropWeaponState(bool flag){}public void ShowPropWeaponMesh(bool flag){RightRendered=flag&&m_PropWeapon!=null;if(flag&&m_PropSecondaryWeapon!=null&&m_PropWeapon==null&&RequirePrimaryForSecondaryVisibility)throw new NullReferenceException("native secondary visibility reads primary");/* Native secondary path mistakenly enumerates the primary GO again. */ RightRendered=flag&&m_PropWeapon!=null;}public void LoseLeft(){m_PropSecondaryWeapon=null;Left=0;LeftRendered=false;}public void ShowPropWeapon(bool flag){Visible=flag;var right=m_PropWeapon as COW.GamePlay.MzFistVisibilityDouble;var left=m_PropSecondaryWeapon as COW.GamePlay.MzFistVisibilityDouble;if(right!=null)right.SetActive(flag);if(left!=null)left.SetActive(flag);}public void Clear(){Clears++;Visible=false;m_PropWeapon=null;m_PropSecondaryWeapon=null;}
 }
 public partial class UIMaleAvatar {public bool PlayingEmote,UsingAvatarProp,UsingClothProp,Transformed;public bool GetIsPlayEmotion(){return PlayingEmote;}public bool get_UsingAvatarProp(){return UsingAvatarProp;}public bool get_UsingClothProp(){return UsingClothProp;}public bool get_IsTransformed(){return Transformed;}public uint Hand;public int HandUpdates;public bool LastGunAnim;public uint get_WeaponSkinOnHand(){return Hand;}public void UpdateWeaponOnHand(uint skin,bool animation){Hand=skin;HandUpdates++;LastGunAnim=animation;}}
}
namespace COW.GamePlay {
 public partial class LLKBKJNHFAO {protected int DMGPAJEPMKI,PEPJPPBECGJ;public int PrimaryAudio {get{return DMGPAJEPMKI;}set{DMGPAJEPMKI=value;}}public int SecondaryAudio {get{return PEPJPPBECGJ;}set{PEPJPPBECGJ=value;}}protected COW.WeaponSkinData AODNHLEDDMK(){return HKCJIMFJLNE==0?null:EIPDIMOKHPB;}protected JLKLCBKGBAO IFHGCNGMEHK;protected uint HKCJIMFJLNE;protected COW.WeaponSkinData EIPDIMOKHPB;public uint SkinId {get{return HKCJIMFJLNE;}set{HKCJIMFJLNE=value;}}public COW.WeaponSkinData Visual {get{return EIPDIMOKHPB;}set{EIPDIMOKHPB=value;}}public JLKLCBKGBAO Base {get{return IFHGCNGMEHK;}set{IFHGCNGMEHK=value;}}}
 public partial class Player {
  public SortedList<uint,uint> VisualSkins=new SortedList<uint,uint>();public SortedList<uint,uint> PropertySkins=new SortedList<uint,uint>();public int SkinPending;
  public bool EmoteAllowed=true,EmoteAccepted=true;public uint RealEmoteId;public int RealEmoteRequests;
  public SortedList<uint,uint> GetPlayerWeaponSkinMap(){return VisualSkins;}public void MarkWeaponSkinPending(){SkinPending++;}
  public bool CheckCanPlayEmotion(uint id){return EmoteAllowed;}
  public virtual bool RequestPlayEmotionAnimation(uint id,float duration,Action<bool> callback,bool invite,bool check,bool force){RealEmoteRequests++;RealEmoteId=id;return EmoteAccepted;}
 }
 public partial class AvatarManager {public int WeaponRebuilds;public void RefreshWeaponModel(){WeaponRebuilds++;}}
}
namespace GCommon {public partial class UIModelManager {public static COW.UIModelInventory VisualInventory=new COW.UIModelInventory();}}
