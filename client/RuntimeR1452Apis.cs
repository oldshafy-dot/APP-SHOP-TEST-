using UnityEngine;
namespace COW.GamePlay {
 public partial class Player {
  public Transform DualRightBone,DualLeftBone,DualLeftFallback;
  public int DualDummyReads;public bool Reloading;
  public Transform get_WeaponMountTF(){return DualRightBone;}
  public Transform get_WeaponSecondaryMountTF(){return DualLeftBone;}
  public Transform get_LeftWeaponTF(){return DualLeftFallback;}
  public Transform get_LeftDummyWeaponMountTF(){DualDummyReads++;return new Transform();}
  public bool IsReloading(){return Reloading;}
 }
}
namespace COW {public partial class WeaponSkinData {public int BackRes;}}
