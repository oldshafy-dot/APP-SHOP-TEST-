using System;
using System.IO;
using System.Linq;
using UnityEngine;
using COW.GamePlay;
unsafe static partial class MizzeRuntimeTest {
 static void NativeR1456MenuChecks(string[] args) {
  int before=Checks;Player local,target;R11Setup(out local,out target);
  Set("MzOpen",true);Set("MzOpenAnim",1f);Set("MzChooseLanguage",false);Set("MzTab",0);Set("MzPanelX",120f);Set("MzPanelY",16f);
  for(int settle=0;settle<16;settle++)Frame(EventType.Repaint);float x=Get<float>("MzPanelX"),y=Get<float>("MzPanelY");
  Check(GUI.Calls.Any(d=>d.Rect.width==840&&d.Rect.height==440),"horizontal 840x440 menu emitted by compiled production VM");
  Check(!GUI.Calls.Any(d=>d.Text!=null&&(d.Text.Contains("R14.56")||d.Text.Contains("MIZZE CONTROL"))),"header and footer contain no version or instruction clutter");string output=Path.GetDirectoryName(args[0]);NativePng(Path.Combine(output,"menu-r1456-esp.png"));
  int[] tabs={0,1,4,5,6,3,2};
  foreach(int tab in tabs){int n=Array.IndexOf(tabs,tab);Click(x+44,y+89+n*51);Frame(EventType.Repaint);Check(Get<int>("MzTab")==tab,"real pointer selects sidebar tab "+tab);Check(!Get<bool>("MzPointerCaptured")&&Get<int>("MzDragMode")==0,"navigation releases pointer "+tab);}
  Check(GUI.Calls.Any(d=>d.Text=="KEY ĐANG HOẠT ĐỘNG")&&GUI.Calls.Any(d=>d.Text=="SAO CHÉP ID MÁY")&&GUI.Calls.Any(d=>d.Text=="ĐĂNG XUẤT"),"separate key page retains signed lifetime, copy and logout controls");
  NativePng(Path.Combine(output,"menu-r1456-key.png"));
  Click(x+44,y+89);Frame(EventType.Repaint);bool old=Get<bool[]>("MzSwitch")[0];Click(x+400,y+96);Check(Get<bool[]>("MzSwitch")[0]!=old,"feature row works in relocated right pane");Get<bool[]>("MzSwitch")[0]=old;
  bool distance=Get<bool[]>("MzSwitch")[6];Click(x+630,y+100);Check(Get<bool[]>("MzSwitch")[6]!=distance,"second ESP column receives pointer input beyond the former panel width");Get<bool[]>("MzSwitch")[6]=distance;
  int originBefore=Get<int>("MzLineOrigin");Click(x+640,y+365);Check(Get<int>("MzLineOrigin")==((originBefore+1)%3),"second column origin picker changes the real stored setting");
  Set("MzTab",1);Frame(EventType.Repaint);NativePng(Path.Combine(output,"menu-r1456-aim.png"));
  Frame(EventType.MouseDown,x+410,y+300);Frame(EventType.MouseDrag,x+410,y+130);Frame(EventType.MouseUp,x+410,y+130);Frame(EventType.Repaint);Check(Get<float[]>("MzScroll")[1]>100,"AIM still scrolls to retained lower features");
  float scrollBefore=Get<float[]>("MzScroll")[1];Frame(EventType.MouseDown,x+800,y+370);Frame(EventType.MouseDrag,x+800,y+220);Frame(EventType.MouseUp,x+800,y+220);Frame(EventType.Repaint);Check(Get<float[]>("MzScroll")[1]>scrollBefore,"second AIM column can drive the coordinated scroll");
  Click(x+799,y+31);Check(!Get<bool>("MzOpen"),"new close target closes panel");
  Set("MzOpen",true);Set("MzOpenAnim",1f);Frame(EventType.Repaint);x=Get<float>("MzPanelX");y=Get<float>("MzPanelY");
  Frame(EventType.MouseDown,x+270,y+30);Frame(EventType.MouseDrag,x+290,y+40);Frame(EventType.MouseUp,x+290,y+40);Check(Get<float>("MzPanelX")>x&&!Get<bool>("MzPointerCaptured"),"header drag moves new full-width panel and releases capture");
  foreach(int[] size in new[]{new[]{1280,720},new[]{1883,870},new[]{640,360},new[]{320,720}}){Screen.Width=size[0];Screen.Height=size[1];Frame(EventType.Repaint);float scale=Get<float>("MzScale");Check((Get<float>("MzPanelX")+840)*scale<=Screen.width+.1f&&(Get<float>("MzPanelY")+440)*scale<=Screen.height+.1f,"panel fits viewport "+size[0]+"x"+size[1]);}
  Screen.Width=1280;Screen.Height=720;Frame(EventType.Repaint);Set("MzUiPaint",true);GUI.contentColor=new Color(1,1,1,1);GUI.matrix=Matrix4x4.identity;Get<bool[]>("MzSwitch")[10]=true;
  foreach(int origin in new[]{0,1,2}){Set("MzLineOrigin",origin);Run("MzCommitCounts",4,2);GUI.Calls.Clear();Run("MzCountHud");Check(GUI.Calls.Count==1&&GUI.Calls[0].Text=="Người 4   ·   Bot 2","HUD emits only count text with no background or decoration");var d=GUI.Calls[0];Check(d.Color.r==1&&d.Color.g==1&&d.Color.b==1&&d.Color.a==1&&d.FontSize==25,"HUD is larger opaque white text");if(origin==2)Check(d.Rect.y==38,"top counter is lowered from y12 to y38");}
  Run("MzCommitCounts",0,0);GUI.Calls.Clear();Run("MzCountHud");Check(GUI.Calls.Count==1&&GUI.Calls[0].Text=="Clear","empty count remains transparent white");NativePng(Path.Combine(output,"hud-r1456-clear.png"));
  Run("MzCommitCounts",4,2);GUI.Calls.Clear();Run("MzCountHud");NativePng(Path.Combine(output,"hud-r1456-count.png"));
  Get<bool[]>("MzSwitch")[10]=false;GUI.Calls.Clear();Run("MzCountHud");Check(GUI.Calls.Count==0,"disabled count draws nothing");
  Console.WriteLine("PASS: R14.56 menu "+(Checks-before)+" checks; real VM pointer routing, seven sections, viewport fit and background-free HUD. Device unverified.");
 }
}
