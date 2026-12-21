using System;
using System.Collections.Generic;
namespace COW {
 public class EmoteData {
  public uint iID,sortId,sourceTypeKey;public object Privileges;
  public int animationResIDMale,animationResIDFemale,propID,propIDHead,propIDRight,propIDLeft,AnimationMaleCameraID,AnimationFemaleCameraID,PreviewAnimationMaleCameraID,PreviewAnimationFemaleCameraID,AnimationMaleIdleID,AnimationFemaleIdleID;
  public List<int> VFXMaleIngame,VFXMaleSystem,VFXFemaleIngame,VFXFemaleSystem,SFXResourceID;
 }
 public partial class WeaponSkinData {public uint iID,WeaponID;public byte SkinLevel;}
 public class CollectionDataManager:GCommon.SingletonModule<CollectionDataManager> {
  public Dictionary<uint,WeaponSkinData> Skins=new Dictionary<uint,WeaponSkinData>();public Dictionary<uint,EmoteData> Emotes=new Dictionary<uint,EmoteData>();
  public Dictionary<uint,WeaponSkinData> GetAllWeaponSkinData(){return Skins;}
  public WeaponSkinData FindWeaponSkinDataById(uint id){WeaponSkinData s;return Skins.TryGetValue(id,out s)?s:null;}
  public EmoteData FindEmoteDataById(uint id){EmoteData e;return Emotes.TryGetValue(id,out e)?e:null;}
 }
 public partial class UIModelWeaponSkinUpgrader {public Dictionary<uint,int> EvoLevels=new Dictionary<uint,int>();public int GetEvoGunLevel(uint id){int level;return EvoLevels.TryGetValue(id,out level)?level:0;}public Dictionary<uint,uint> Rewards=new Dictionary<uint,uint>();public uint GetEmoteRewardByWeaponSkinID(uint id){uint e;return Rewards.TryGetValue(id,out e)?e:0;}}
 public class UIModelMatch {public string GetWeaponName(int id){return id==10?"M1887":id==11?"Thompson":id==12?"AN94":id==13?"M4A1":id==14?"G18":"Súng "+id;}}
 public partial class AvatarSuitData {public uint SuitID,HeadSlotItemID,ChestSlotItemID,LegsSlotItemID,FeetSlotItemID,HeadAdditiveItemID,AvatarID,SkillID;public bool IsDefault;public string SuitName;}
 public partial class AvatarWardrobeData {public uint iID,avatarID,setID;public byte wardrobeType;public int recipeHashInLobby,recipeHashInGame,recipeHashInLobby_F,recipeHashInGame_F;public ushort ClothesExt_EffectIndex,ClothesExtIndex;}
 public partial class AvatarProfileDataManager:GCommon.SingletonModule<AvatarProfileDataManager> {
  public Dictionary<uint,AvatarSuitData> Suits=new Dictionary<uint,AvatarSuitData>();public Dictionary<uint,AvatarSuitData> GetSuidDict(){return Suits;}public AvatarSuitData GetSuitData(uint id){AvatarSuitData d;return Suits.TryGetValue(id,out d)?d:null;}
 }
 public partial class AvatarWardrobeDataManager:GCommon.SingletonModule<AvatarWardrobeDataManager> {
  public Dictionary<uint,AvatarWardrobeData> Clothes=new Dictionary<uint,AvatarWardrobeData>();public AvatarWardrobeData FindAvatarWardrobeDataById(uint id){AvatarWardrobeData d;return Clothes.TryGetValue(id,out d)?d:null;}
 }
 public class CSSharedAvatarData {public uint iID;public string name;public int gender;}
 public class CSSharedAvatarDataManager:GCommon.SingletonModule<CSSharedAvatarDataManager> {
  public List<CSSharedAvatarData> Avatars=new List<CSSharedAvatarData>();public List<CSSharedAvatarData> GetALLAvatarInfo(){return Avatars;}public CSSharedAvatarData FindCSSharedAvatarDataById(uint id){return Avatars.Find(a=>a.iID==id);}
 }
}
namespace GCommon {public partial class UIModelManager {
 public static COW.UIModelWeaponSkinUpgrader Upgrader=new COW.UIModelWeaponSkinUpgrader();public static COW.UIModelMatch CosmeticMatch=new COW.UIModelMatch();
 public object GetCosmeticModel(Type t){if(t==typeof(COW.UIModelOptionalDownload))return OptionalDownloads;if(t==typeof(COW.UIModelUser))return AliasUser;if(t==typeof(COW.UIModelWeaponSkinUpgrader))return Upgrader;if(t==typeof(COW.UIModelMatch))return CosmeticMatch;if(t==typeof(COW.UIModelInventory))return VisualInventory;return null;}
}}
