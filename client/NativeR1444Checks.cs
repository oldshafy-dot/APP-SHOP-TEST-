using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using COW;
using COW.GamePlay;
unsafe static partial class MizzeRuntimeTest {
 static void R44Restart(Player local,Player target,float x=1.2f){
  Run("MzMagnetEnable",false);Camera.main.transform.position=new Vector3();Camera.main.transform.rotation=new Quaternion{w=1};Camera.main.FailProjection=false;Camera.main.fieldOfView=60;
  target.Root.position=new Vector3(x,-.5f,10);target.Head.Parent=target.Root;target.Head.localPosition=new Vector3(0,1.7f,0);target.HP=100;target.Team=false;local.Scoped=true;Time.Now+=3;Time.Frame++;Run("MzMagnetEnable",true);Run("MzMagnetTick");
 }
 static void NativeR1444Negative(string[] args){
  Player local,target;R11Setup(out local,out target);R44Restart(local,target);float first=0,last=0;
  for(int i=0;i<120;i++){target.Root.position=new Vector3(1.2f,-.5f,10);R43Render();if(i==0)first=target.Root.position.x;last=target.Root.position.x;}
  Check(first>.8f&&Math.Abs(last-first)<.001f,"R14.43 reproduces the frozen correction step when native updates refresh the root before each render");
  File.WriteAllText(Path.Combine(Path.GetDirectoryName(args[0]),"magnet-negative-control-r1443.json"),new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(new{actualVm=true,frames=120,firstDisplayX=first,lastDisplayX=last,reproduced=true}));Console.WriteLine("PASS: R14.43 native-root refresh negative control reproduced.");
 }
 static void NativeR1444Checks(string[] args){
  int before=Checks;Player local,target;R11Setup(out local,out target);R44Restart(local,target);
  float previous=1.2f,maxStep=0;for(int i=0;i<120;i++){target.Root.position=new Vector3(1.2f,-.5f,10);R43Render();float x=target.Root.position.x;maxStep=Math.Max(maxStep,Math.Abs(x-previous));previous=x;}
  Check(Math.Abs(target.Root.position.x)<.002f&&!Get<bool>("MzMagnetBlocked"),"native refreshes no longer restart the easing step or freeze scoped tracking");
  Check(maxStep<=.129f&&Get<int>("MzMagnetNativeUpdates")>=100,"persistent presentation trajectory obeys its speed cap across 120 native root replacements");
  Check(target.Root.position.y==-.5f&&Math.Abs(target.Root.position.z-10)<.15f,"native height and horizontal camera depth are retained");
  R44Restart(local,target,3.2f);float old=3.2f;for(int i=0;i<120;i++){target.Root.position=new Vector3(3.2f,-.5f,10);R43Render();old=target.Root.position.x;}
  Check(!Get<bool>("MzMagnetBlocked")&&old>=.199f&&old<.21f,"own display offset greater than 1.5m is not mistaken for an external teleport");
  var limit=Get<Vector3>("MzMagnetDisplay");for(int i=0;i<20;i++){target.Root.position=new Vector3(3.2f,-.5f,10);R43Render();}Check(Vector3.Distance(limit,target.Root.position)<.002f,"approaching the 3m travel limit settles without repeatedly jumping against a post-step clamp");
  R44Restart(local,target);float native=1.2f;previous=1.2f;for(int i=0;i<180;i++){native+=.002f;target.Root.position=new Vector3(native,-.5f,10);R43Render();Check(Math.Abs(target.Root.position.x-previous)<.13f,"native walking update has no discontinuity "+i);previous=target.Root.position.x;}
  Check(!Get<bool>("MzMagnetBlocked")&&Math.Abs(previous)<.01f&&Math.Abs(Get<Vector3>("MzMagnetNative").x-native)<.001f,"normal native actor motion refreshes the baseline without accumulating the mod's own offset");
  Camera.main.FailProjection=true;var displayed=target.Root.position;target.Root.position=new Vector3(native,-.5f,10);R43Render();Check(!Get<bool>("MzMagnetBlocked")&&Vector3.Distance(displayed,target.Root.position)<.001f,"one incomplete zoom projection holds the last presentation position without blocking the scope");
  Camera.main.FailProjection=false;target.Root.position=new Vector3(native,-.5f,10);R43Render();Check(Get<bool>("MzMagnetOwned")&&!Get<bool>("MzMagnetBlocked"),"valid camera data resumes the same target after a transient bad frame");
  Camera.main.FailProjection=true;for(int i=0;i<12;i++)R43Render();Check(Get<bool>("MzMagnetBlocked")&&!Get<bool>("MzMagnetOwned"),"a persistently invalid projection releases instead of retaining an unusable target");Camera.main.FailProjection=false;
  R44Restart(local,target);R43Render();target.Root.position=new Vector3(8,-.5f,10);var correction=target.Root.position;R43Render();Check(Get<bool>("MzMagnetBlocked")&&Vector3.Distance(correction,target.Root.position)==0,"a genuine large native teleport still stops the burst without fighting the game");
  R44Restart(local,target);R43Render();local.Scoped=false;var released=target.Root.position;R43Render();Check(Vector3.Distance(released,target.Root.position)==0&&!Get<bool>("MzMagnetOwned"),"scope release never writes a previously recorded native coordinate back");Run("MzMagnetEnable",false);
  // Real menu pointer routing, not just a row-render unit check.
  Set("MzOpen",true);Set("MzOpenAnim",1f);Set("MzTab",1);Set("MzTabAnim",1f);Set("MzChooseLanguage",false);Frame(EventType.Repaint);
  Get<float[]>("MzScroll")[1]=0;Get<float[]>("MzScrollTarget")[1]=0;Frame(EventType.Repaint);float px=Get<float>("MzPanelX"),py=Get<float>("MzPanelY");
  var title=GUI.Calls.FirstOrDefault(d=>d.Text=="Aim Magnet · Kéo địch");var drag=GUI.Calls.FirstOrDefault(d=>d.Text=="Aim Drag · Kéo khi bắn");Check(title!=null&&drag!=null&&Math.Abs(title.Rect.y-drag.Rect.y-44)<.01f,"Aim Magnet sits directly after Aim Drag using the same choice-row spacing");
  Check(GUI.Calls.Count(d=>d.Text=="Aim Magnet · Kéo địch")==1&&Get<float[]>("MzAimChoiceAnim").Length==5,"five aim choices render once without an extra bottom Magnet toggle");
  Click(px+100,py+76+220+18);Check(Get<bool>("MzMagnetEnabled")&&(int)Run("MzAimMode")==0,"the fifth checkbox activates Magnet and keeps camera aim off");Frame(EventType.Repaint);NativePng(Path.Combine(Path.GetDirectoryName(args[0]),"preview-aim-magnet-r1444.png"));
  Click(px+100,py+76+44+18);Check(!Get<bool>("MzMagnetEnabled")&&(int)Run("MzAimMode")==1,"selecting the head row switches Magnet off");Click(px+100,py+76+220+18);Check(Get<bool>("MzMagnetEnabled")&&(int)Run("MzAimMode")==0,"the Magnet row switches camera aim off again");Click(px+100,py+76+220+18);Check(!Get<bool>("MzMagnetEnabled")&&!Get<bool>("MzMagnetRenderBound"),"tapping the selected fifth checkbox disables and detaches Magnet");
  Frame(EventType.Repaint);var rows=new List<float>();foreach(var d in GUI.Calls.Where(d=>d.Text!=null&&new[]{"Aim đầu","Aim cổ","Aim silent","Aim Drag · Kéo khi bắn","Aim Magnet · Kéo địch"}.Contains(d.Text)))rows.Add(d.Rect.y);Check(rows.Count==5&&rows.Distinct().Count()==5,"all five aim row labels have separate positions");
  File.WriteAllText(Path.Combine(Path.GetDirectoryName(args[0]),"native-r1444-checks.json"),new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(new{checks=Checks-before,actualVm=true,rootRefreshReproductionFixed=true,nativeWalkFrames=180,maxStep=maxStep,scopeProjectionGrace=true,aimGroupPointerRouting=true,physicalDeviceVerified=false,serverPositionAndDamageVerified=false}));Console.WriteLine("PASS: R14.44 "+(Checks-before)+" smoothing and Aim-group checks.");
 }
}
