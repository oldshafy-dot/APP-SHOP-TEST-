// Test doubles only. Production calls the game's existing avatar rendering APIs.
using System;
using System.Collections.Generic;
namespace COW {
 public partial class AvatarWardrobeData {
  public uint OnlyAvatar;
  public int GetLobbyRecipeForAvatar(uint avatar,bool female){if(OnlyAvatar!=0&&OnlyAvatar!=avatar)return 0;return female?recipeHashInLobby_F:recipeHashInLobby;}
  public int GetGameRecipeForAvatar(uint avatar,bool female){if(OnlyAvatar!=0&&OnlyAvatar!=avatar)return 0;return female?recipeHashInGame_F:recipeHashInGame;}
 }
 public partial class AvatarWardrobeDataManager {public int CatalogReads;public IEnumerable<AvatarWardrobeData> FindAllAvatarWardrobeData(){CatalogReads++;return Clothes.Values;}}
 public partial class AvatarProfileDataManager {public AvatarSuitData GetDefaultAvatarSuitDataByAvatarID(uint id){foreach(var d in Suits.Values)if(d.AvatarID==id&&d.IsDefault)return d;return null;}}
 public partial class AvatarSuitData {public uint[] GetClothesIDs(){return new[]{HeadSlotItemID,ChestSlotItemID,LegsSlotItemID,FeetSlotItemID};}}
 public partial class UIModelAvatar {public static bool Ready=true;public static int ReadyChecks,LoadChecks;public static bool IsRecipeAbReady(int recipe,bool checkLoad,bool forAsync,object context){ReadyChecks++;if(checkLoad)LoadChecks++;return Ready&&recipe!=0;}}
 public class UIAvatarState {public uint AvatarID;public bool IsLocalAvatar=true;public List<uint> Clothes=new List<uint>();public int SkinColor=17;public void CloneTo(UIAvatarState other){other.AvatarID=AvatarID;other.IsLocalAvatar=IsLocalAvatar;other.Clothes=new List<uint>(Clothes);other.SkinColor=SkinColor;}public void SetClothes(IEnumerable<uint> clothes,ulong sharer,bool clone){Clothes=new List<uint>(clothes);}}
 public partial class UIMaleAvatar {public static UIMaleAvatar Local;public bool Female,Ready=true;public UIAvatarState State;public int Builds;public static UIMaleAvatar GetLocalAvatar(){return Local;}public bool get_IsAvatarReady(){return Ready;}public bool IsCurrentModelFemale(){return Female;}public UIAvatarState GetCurrentState(){return State;}public void ForceUpdateState(UIAvatarState state){State=state;Builds++;}}
}
namespace COW.GamePlay {
 public class UmaReadyDouble {public bool Ready=true;public bool UMAReady(){return Ready;}}
 public class UmaClothesDouble {public bool Loading;public UmaReadyDouble Data=new UmaReadyDouble();public List<uint> Ids;public bool IsAsyncLoading(){return Loading;}public UmaReadyDouble get_UmaData(){return Data;}public List<uint> GetIds(){return Ids;}}
 public class OutfitNativeData {public List<uint> IKPNCCINCCM=new List<uint>();}
 public partial class AvatarManager {
  public bool RealRenderSemantics,IsRecycled;private List<uint> CDNOGPJDLDD;public UmaClothesDouble HCKAJAKHCNJ;public List<uint> Rendered {get{return CDNOGPJDLDD;}}
  public uint AvatarId;public bool Female,Ready=true,FailOnce;public int Builds;public bool LastFlag;public OutfitNativeData m_PAvatarData=new OutfitNativeData();
  public bool get_DynamicAvatarReady(){return Ready;}public uint get_AvatarID(){return AvatarId;}public bool IsFemale(){return Female;}
  public void ChangeAvatarCloth(List<uint> clothes,bool flag){Builds++;LastFlag=flag;if(FailOnce){FailOnce=false;throw new Exception("native failure");}if(RealRenderSemantics){CDNOGPJDLDD=new List<uint>(clothes);if(HCKAJAKHCNJ!=null)HCKAJAKHCNJ.Ids=new List<uint>(clothes);}else m_PAvatarData.IKPNCCINCCM=new List<uint>(clothes);}
 }
 public partial class Player {public AvatarManager OutfitAvatar;public AvatarManager GetAvatarManager(){return OutfitAvatar;}}
}
