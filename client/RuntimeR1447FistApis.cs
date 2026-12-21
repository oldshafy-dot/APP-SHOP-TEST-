namespace COW.GamePlay {
 public partial class Player {
  protected object LBNGKDFKONH;
  public object NativeFistProps {get{return LBNGKDFKONH;}set{LBNGKDFKONH=value;}}
 }
 public class MzFistNativeManagerDouble {public object m_PropSecondaryWeapon;public object m_PropWeapon;public int m_CurrentPropWeapon;}
 public class MzFistVisibilityDouble {
  public bool Active=true;
  private UnityEngine.GameObject Visual=new UnityEngine.GameObject("fist-render-fixture");
  private UnityEngine.MeshRenderer Renderer=new UnityEngine.MeshRenderer();
  public bool RenderEnabled {get{return Renderer.enabled;}set{Renderer.enabled=value;}}
  public UnityEngine.Component[] GetComponentsInChildren(System.Type type,bool inactive){Renderer.gameObject=Visual;return type.IsInstanceOfType(Renderer)?new UnityEngine.Component[]{Renderer}:new UnityEngine.Component[0];}

  public void SetActive(bool flag){Active=flag;}
  public bool get_activeInHierarchy(){return Active;}
 }
}
