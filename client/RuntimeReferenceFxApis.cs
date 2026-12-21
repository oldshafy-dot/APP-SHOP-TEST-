using System;
using System.Collections.Generic;
using UnityEngine;
namespace GCommon {
 public class ResourceManager:SingletonModule<ResourceManager> {
  public static int Creates,FailResource;public static bool Missing,IncludeEffectSocket;public static System.Collections.Generic.List<int> Loaded=new System.Collections.Generic.List<int>();
  public bool NeedDownloadOptionalBundle(int resource){return Missing;}
  public static GameObject InstantByResId(int resource,Transform parent,bool flag,Vector3 position,Quaternion rotation,COW.GamePlay.BEPINDCEFLH kind){Creates++;Loaded.Add(resource);if(resource==FailResource)return null;var go=new GameObject("FX-"+resource);go.Components.Add(new MeshRenderer{gameObject=go,enabled=true});if(IncludeEffectSocket){var socket=new GameObject("Effect");socket.transform.gameObject=socket;socket.transform.Parent=go.transform;go.transform.Children.Add(socket.transform);}go.transform.gameObject=go;go.transform.Parent=parent;parent.Children.Add(go.transform);return go;}
 }
 public static class Entity {
  public static Transform FindTransformByName(GameObject model,string name,bool includeInactive){foreach(var child in model.transform.Children)if(child.gameObject!=null&&child.gameObject.name==name)return child;return null;}
 }
}
namespace COW {
 public partial class UIMaleAvatar {protected object m_AvatarPropManager;public object NativeProps {get{return m_AvatarPropManager;}set{m_AvatarPropManager=value;}}}
 public partial class WeaponSkinData {public byte Announcement;public int AnnouncementType;}
 public class PendingNotification {public uint SkinItemId,WeaponID;public int InfoType;public GamePlay.HMGPJFPFGNN KillerId;}
 public class UIHudKillNotificationController {
  private bool m_OnlyShowSelfWeaponSkill;
  private Queue<PendingNotification> m_PendingNotificationRegular=new Queue<PendingNotification>(),m_PendingNotificationWeaponWithSkin=new Queue<PendingNotification>();
  public bool OnlySelf {get{return m_OnlyShowSelfWeaponSkill;}set{m_OnlyShowSelfWeaponSkill=value;}}
  public int Regular {get{return m_PendingNotificationRegular.Count;}}public int Skinned {get{return m_PendingNotificationWeaponWithSkin.Count;}}
  private void AddPendingNotificationToQueue(PendingNotification note){if(note==null)return;if(note.SkinItemId==0||m_OnlyShowSelfWeaponSkill&&!note.KillerId.Equals(GameFacade.CurrentLocalPlayerID()))m_PendingNotificationRegular.Enqueue(note);else m_PendingNotificationWeaponWithSkin.Enqueue(note);}
 }
 public static partial class GameFacade {public static bool IsIndiaNoblood(){return false;}public static GamePlay.HMGPJFPFGNN CurrentLocalPlayerID(){return Local==null?new GamePlay.HMGPJFPFGNN():Local.PlayerID;}}
}
namespace COW.GamePlay {
 public enum BEPINDCEFLH {Effect=5}
 public class HitFxPipelineDouble {private int IDGHHHKHAAJ;public int HitEffect {get{return IDGHHHKHAAJ;}set{IDGHHHKHAAJ=value;}}}
 public partial class LLKBKJNHFAO {
  private object NBHFAMACNLG;public object HitPipeline {get{return NBHFAMACNLG;}set{NBHFAMACNLG=value;}}
  public uint ODFDGMOCJLL;public GameObject HeldModel,SecondaryModel;
  public GameObject EPDPJBFACCH(){return HeldModel;}public GameObject LEKLBHEDFEO(){return SecondaryModel;}
 }
 public partial class AvatarManager {public Dictionary<uint,GameObject> BackModels=new Dictionary<uint,GameObject>();public GameObject GetBackWeaponGameObject(uint uid){GameObject go;return BackModels.TryGetValue(uid,out go)?go:null;}}
}
