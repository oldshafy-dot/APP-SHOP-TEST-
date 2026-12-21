// Offline fixtures. Keep native private fields private: public-only reflection
// used by earlier cosmetic helpers must not accidentally make these tests pass.
using System;
using System.Linq;
using GCommon;
namespace UnityEngine {public partial class Object {
 public static Object[] AliasObjects=new Object[0];public static int AliasFindCalls;
 public static Object[] FindObjectsOfType(Type type){AliasFindCalls++;return AliasObjects.Where(o=>o!=null&&!o.Destroyed&&type.IsInstanceOfType(o)).ToArray();}
}}
public class UILabel {public string text {get;set;}}
namespace COW {

 public class UIModelUser {public ulong AccountID {get;set;}public string Nickname {get;set;}}
 public class UIBaseProfileInfoView {public UILabel nickname=new UILabel(),NickNameWithGenderLabel=new UILabel();}
 public class UIBaseProfileInfoController:UIBaseController {
  private ulong m_AccountID;private UIBaseProfileInfoView m_View=new UIBaseProfileInfoView();
  public ulong Account {get{return m_AccountID;}set{m_AccountID=value;}}public UIBaseProfileInfoView View {get{return m_View;}}
 }
 public class UIProfilePersonProfileInfoView {public UILabel Personnickname=new UILabel();}
 public class UIProfilePersonProfileInfoController:UIBaseController {
  private ulong m_AccountId;private bool m_IsUserSelf;private UIProfilePersonProfileInfoView m_View=new UIProfilePersonProfileInfoView();
  public ulong Account {get{return m_AccountId;}set{m_AccountId=value;}}public bool Self {get{return m_IsUserSelf;}set{m_IsUserSelf=value;}}public UIProfilePersonProfileInfoView View {get{return m_View;}}
 }
 public class UIHudMatchResultItemBaseController:UIBaseController {public ulong TargetAccountID {get;set;}}
 public class UIHudNormalMatchResultItemView {public UILabel Nickname=new UILabel(),ClanName=new UILabel();}
 public class UIHudNormalMatchResultItemController:UIHudMatchResultItemBaseController {private UIHudNormalMatchResultItemView m_View=new UIHudNormalMatchResultItemView();public UIHudNormalMatchResultItemView View {get{return m_View;}}}
 public class UIWeaponSkinLobbyMainView {
  public UILabel DescLevelLabel=new UILabel();public AliasLevelObject DescLevelObj=new AliasLevelObject();
 }
 public class AliasLevelObject {public bool activeSelf {get;private set;}public void SetActive(bool value){activeSelf=value;}}
 public class UIWeaponSkinLobbyMainController:UIBaseController {
  private uint m_WeaponIdInternal,m_WeaponSkinIdInternal;private int m_CurrentWeaponResourceId;private UIWeaponSkinLobbyMainView m_View=new UIWeaponSkinLobbyMainView();private bool m_IsWeaponAnimShowing,m_IsItemABReady=true;private int m_Swithtype;
  public bool Animation {get{return m_IsWeaponAnimShowing;}set{m_IsWeaponAnimShowing=value;}}public bool Ready {get{return m_IsItemABReady;}set{m_IsItemABReady=value;}}public int SwitchType {get{return m_Swithtype;}set{m_Swithtype=value;}}
  public int Builds,EquipRequests;public uint Weapon {get{return m_WeaponIdInternal;}}public uint NativeSkin {get{return m_WeaponSkinIdInternal;}}public int Resource {get{return m_CurrentWeaponResourceId;}}public UIWeaponSkinLobbyMainView View {get{return m_View;}}
  public void Select(uint weapon,uint skin,int resource){m_WeaponIdInternal=weapon;m_WeaponSkinIdInternal=skin;m_CurrentWeaponResourceId=resource;m_View.DescLevelLabel.text="Native";m_View.DescLevelObj.SetActive(false);}
  private void Refresh3dWeapon(int resource,bool custom,bool animation){Builds++;m_CurrentWeaponResourceId=resource;}
 }
}
namespace GCommon {public partial class UIModelManager {public static COW.UIModelUser AliasUser=new COW.UIModelUser();}}

namespace GCommon {public class UIBaseController:UnityEngine.MonoBehaviour {public bool IsOpened {get;set;}public UIBaseController(){IsOpened=true;}}}
