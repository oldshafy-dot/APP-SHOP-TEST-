using System;using System.IO;using System.Linq;using System.Collections;using UnityEngine;using COW.GamePlay;
namespace COW.GamePlay {public class LevelIceWall:UnityEngine.Component {}}
unsafe static partial class MizzeRuntimeTest {
 static void R54Aim(){Time.Frame++;Time.Now+=.02f;Run("MzRunAim");}
 static void NativeR1454Checks(string[] args) {
  int before=Checks;Player local,target;R11Setup(out local,out target);local.Firing=true;Run("MzSelectAim",1);Run("MzAimActivationSet",2);
  var wall=new Collider{gameObject=new GameObject("r54-wall"),enabled=true};Physics.TestHits=new[]{new RaycastHit{collider=wall,distance=1}};int turns=local.AimCalls;R54Aim();
  Check(local.AimCalls==turns&&Get<Player>("MzAimTarget")==null,"firing mode rejects a solid wall while selecting the target");
  Run("MzAimActivationSet",1);local.Firing=false;R54Aim();Check(local.AimCalls==turns,"always mode also rejects an occluded target");
  Physics.TestHits=null;R54Aim();Check(local.AimCalls==turns+1,"always mode pins a visible target without firing");turns=local.AimCalls;
  Run("MzAimActivationSet",2);R54Aim();Check(local.AimCalls==turns,"firing mode does not rotate while idle even when visible");
  local.Firing=true;R54Aim();Check(local.AimCalls==turns+1,"firing mode rotates only while firing at a visible target");turns=local.AimCalls;
  var iceRoot=new GameObject("r54-gloo-root");iceRoot.Components.Add(new LevelIceWall{gameObject=iceRoot});var iceChild=new GameObject("r54-gloo-trigger");iceChild.transform.Parent=iceRoot.transform;iceRoot.transform.Children.Add(iceChild.transform);iceChild.layer=2;
  var ice=new Collider{gameObject=iceChild,isTrigger=true,enabled=true};Physics.TestHits=new[]{new RaycastHit{collider=ice,distance=1}};R54Aim();
  Check(Physics.LastMask==-1&&Physics.LastTriggers==QueryTriggerInteraction.Collide,"head/neck trace includes ignore-raycast layers and native triggers instead of the old mask/Ignore mode");
  Check(local.AimCalls==turns&&Get<Player>("MzAimTarget")==null,"the LevelIceWall parent classifies the native gloo trigger as cover");
  iceRoot.Components.Clear();var helper=new HitDetectColliderHelper{gameObject=iceChild,IceWall=true};iceChild.Components.Add(helper);R54Aim();Check(local.AimCalls==turns,"native IsIceWall collider helper also classifies a gloo trigger as cover");
  helper.IceWall=false;R54Aim();Check(local.AimCalls==turns+1,"ordinary non-cover triggers do not falsely block a visible target");turns=local.AimCalls;
  helper.IceWall=true;Run("MzSelectAim",2);R54Aim();Check(local.AimCalls==turns,"gloo cover also blocks the selectable neck target");
  Physics.TestHits=null;R54Aim();Check(local.AimCalls==turns+1&&Vector3.Distance(Get<Vector3>("MzAimPoint"),target.NeckBone.position)<.001f,"clear neck targeting still uses the actual neck bone");turns=local.AimCalls;
  Physics.Query=delegate{throw new Exception("trace failed");};R54Aim();Check(local.AimCalls==turns&&Get<Player>("MzAimTarget")==null,"trace errors never turn into permission to aim through cover");Physics.Query=null;
  Physics.TestHits=Enumerable.Range(0,16).Select(i=>new RaycastHit{collider=wall,distance=.5f+i*.01f}).ToArray();R54Aim();Check(local.AimCalls==turns,"a full hit buffer fails closed rather than dropping an unreported blocker");
  var visible=Enemy(.8f);COW.GameFacade.Match.Players.Add(visible);Physics.TestHits=null;Physics.Query=delegate{
   var ray=Physics.LastDirection;Physics.TestHits=ray.x<.05f?new[]{new RaycastHit{collider=wall,distance=1}}:null;
  };R54Aim();Check(Get<Player>("MzAimTarget")==visible&&local.AimCalls==turns+1,"a blocked nearer actor does not prevent choosing the visible in-FOV actor");Physics.Query=null;Physics.TestHits=null;COW.GameFacade.Match.Players.Remove(visible);
  Run("MzAimActivationSet",1);turns=local.AimCalls;int query=0;Physics.Query=delegate{if(++query>=2)Physics.TestHits=new[]{new RaycastHit{collider=wall,distance=1}};};R54Aim();Check(local.AimCalls==turns,"cover appearing between selection and rotation cancels the rotation");Physics.Query=null;Physics.TestHits=null;
  PlayerPrefs.SetString("Mizze.AimActivation.v1","0");Run("MzAimActivationLoad");Check(Get<int>("MzAimActivation")==2,"older firing preferences migrate to visible-only firing");
  Set("MzChooseLanguage",false);Set("MzOpen",true);Set("MzOpenAnim",1f);Set("MzTab",1);Set("MzTabAnim",1f);Frame(EventType.Repaint);Get<float[]>("MzScroll")[1]=0;Get<float[]>("MzScrollTarget")[1]=0;Frame(EventType.Repaint);
  var selector=GUI.Calls.First(draw=>draw.Text=="Đầu / cổ: Khi bắn · không xuyên tường");var head=GUI.Calls.First(draw=>draw.Text=="Aim đầu");Check(selector.Rect.y<head.Rect.y,"activation selector appears before head/neck choices at the top of AIM");
  float x=Get<float>("MzPanelX")+14,y=Get<float>("MzPanelY")+76;Click(x+177,y+20);Check(Get<int>("MzAimActivation")==1,"the first visible control switches to always-visible mode");Click(x+177,y+20);Check(Get<int>("MzAimActivation")==2,"the same top control switches back to firing-visible mode");
  Click(x+177,y+44+20);Check((int)Run("MzAimMode")==1,"head row remains selectable below the condition control");Click(x+177,y+88+20);Check((int)Run("MzAimMode")==2,"neck row remains selectable below the condition control");
  Frame(EventType.Repaint);NativePng(Path.Combine(Path.GetDirectoryName(args[0]),"preview-aim-cover-top-r1454.png"));Run("MzSelectAim",0);Physics.TestHits=null;
  File.WriteAllText(Path.Combine(Path.GetDirectoryName(args[0]),"native-r1454-checks.json"),new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(new{checks=Checks-before,actualVm=true,visibleOnlyHeadNeck=true,nativeGlooTriggerCovered=true,allLayers=true,coverRecheckBeforeRotation=true,topActivationSelector=true,physicalDeviceVerified=false}));Console.WriteLine("PASS: R14.54 "+(Checks-before)+" visible target, gloo, wall, race and top AIM checks.");
 }
}
