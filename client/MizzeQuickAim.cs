using System;using System.Globalization;using UnityEngine;
namespace COW.GamePlay {public partial class SceneEditBoxSelectTool {
 public static int MzAimRangeMode,MzQuickRegularBone,MzSilentBone;
 public static bool MzAimChest,MzAimTargetInFront,MzQuickBoneVisible=true,MzQuickRangeVisible=true;
 public static float MzQuickBoneNX=.92f,MzQuickBoneNY=.20f,MzQuickRangeNX=.18f,MzQuickRangeNY=.45f;
 public static float MzQuickBoneX,MzQuickBoneY,MzQuickRangeX,MzQuickRangeY;
 public static GUIStyle MzQuickStyle;
 public static float MzQuickRead(string key,float fallback){float v;return float.TryParse(PlayerPrefs.GetString(key,""),NumberStyles.Float,CultureInfo.InvariantCulture,out v)&&MzFinite(v)&&v>=0&&v<=1?v:fallback;}
 public static void MzQuickInit(){
  try{int n=Convert.ToInt32(PlayerPrefs.GetString("HDOAN.AimRange.v1","0"));MzAimRangeMode=n>=0&&n<=2?n:0;}catch(Exception){MzAimRangeMode=0;}
  try{int n=Convert.ToInt32(PlayerPrefs.GetString("HDOAN.QuickBone.v1","0"));MzQuickRegularBone=n>=0&&n<=3?n:0;int b=Convert.ToInt32(PlayerPrefs.GetString("HDOAN.SilentBone.v1","0"));MzSilentBone=b>=0&&b<=2?b:0;}catch(Exception){}
  MzQuickBoneVisible=PlayerPrefs.GetString("HDOAN.QuickBone.Visible","1")!="0";MzQuickRangeVisible=PlayerPrefs.GetString("HDOAN.QuickRange.Visible","1")!="0";
  MzQuickBoneNX=MzQuickRead("HDOAN.QuickBone.X",.92f);MzQuickBoneNY=MzQuickRead("HDOAN.QuickBone.Y",.20f);MzQuickRangeNX=MzQuickRead("HDOAN.QuickRange.X",.18f);MzQuickRangeNY=MzQuickRead("HDOAN.QuickRange.Y",.45f);
 }
 public static bool MzQuickShown(){return MzAuthorized()&&!MzUiHidden&&!MzOpen&&MzOpenAnim<=.02f;}
 public static void MzQuickLayout(){float w=Math.Max(0,Screen.width/MzScale-92),h=Math.Max(0,Screen.height/MzScale-92);MzQuickBoneX=4+w*MzQuickBoneNX;MzQuickBoneY=4+h*MzQuickBoneNY;MzQuickRangeX=4+w*MzQuickRangeNX;MzQuickRangeY=4+h*MzQuickRangeNY;}
 public static bool MzQuickHit(int i,Vector2 p){if(!MzQuickShown()||(i==0?!MzQuickBoneVisible:!MzQuickRangeVisible))return false;return new Rect(i==0?MzQuickBoneX:MzQuickRangeX,i==0?MzQuickBoneY:MzQuickRangeY,88,88).Contains(p);}
 public static string MzRangeCaption(){return MzAimRangeMode==1?"180°":MzAimRangeMode==2?"360°":"FOV";}
 public static int MzQuickCurrentBone(){int mode=MzAimMode();return mode==3?MzSilentBone:mode==1?0:mode==6?2:mode==2?1:mode==5?3:MzQuickRegularBone;}
 public static string MzBoneCaption(){int b=MzQuickCurrentBone();return b==0?MzAccessText("Đầu","Head"):b==2?MzAccessText("Ngực","Chest"):b==1?MzAccessText("Cổ","Neck"):"Body";}
 public static void MzQuickCycleBone(){
  if(!MzAuthorized())return;bool silent=MzAimMode()==3;int b=MzQuickCurrentBone();int next=b==0?2:b==2?1:b==1&&!silent?3:0;
  MzResetAim();if(silent){MzSilentBone=next;PlayerPrefs.SetString("HDOAN.SilentBone.v1",next.ToString());}
  else{MzQuickRegularBone=next;PlayerPrefs.SetString("HDOAN.QuickBone.v1",next.ToString());if(MzSwitch[11]&&!MzAimDragEnabled)MzSelectAim(next==0?1:next==2?6:next==1?2:5);}
  MzPrefsDirty=true;
 }
 public static void MzAimRangeSet(int value){if(!MzAuthorized()||value<0||value>2)return;MzAimRangeMode=value;MzResetAim();MzAimBodyReset();PlayerPrefs.SetString("HDOAN.AimRange.v1",value.ToString());MzPrefsDirty=true;}
 public static void MzQuickDrag(){
  if(!MzQuickShown())return;var e=Event.current;var p=MzPointer;
  if(e.type==EventType.MouseDown&&MzDragMode==0){int i=MzQuickHit(0,p)?0:MzQuickHit(1,p)?1:-1;if(i>=0){MzDragMode=70+i;MzDragDX=p.x-(i==0?MzQuickBoneX:MzQuickRangeX);MzDragDY=p.y-(i==0?MzQuickBoneY:MzQuickRangeY);MzDownX=p.x;MzDownY=p.y;MzDragged=false;e.Use();}}
  if((MzDragMode==70||MzDragMode==71)&&(e.type==EventType.MouseDrag||e.type==EventType.MouseUp)){
   int i=MzDragMode-70;float dx=p.x-MzDownX,dy=p.y-MzDownY;if(dx*dx+dy*dy>36)MzDragged=true;
   if(MzDragged){float w=Math.Max(1,Screen.width/MzScale-92),h=Math.Max(1,Screen.height/MzScale-92),x=Mathf.Clamp(p.x-MzDragDX-4,0,w)/w,y=Mathf.Clamp(p.y-MzDragDY-4,0,h)/h;if(i==0){MzQuickBoneNX=x;MzQuickBoneNY=y;}else{MzQuickRangeNX=x;MzQuickRangeNY=y;}MzQuickLayout();}
   if(e.type==EventType.MouseUp){if(!MzDragged){if(i==0)MzQuickCycleBone();else MzAimRangeSet((MzAimRangeMode+1)%3);}else{string key=i==0?"HDOAN.QuickBone.":"HDOAN.QuickRange.";PlayerPrefs.SetString(key+"X",(i==0?MzQuickBoneNX:MzQuickRangeNX).ToString(CultureInfo.InvariantCulture));PlayerPrefs.SetString(key+"Y",(i==0?MzQuickBoneNY:MzQuickRangeNY).ToString(CultureInfo.InvariantCulture));MzPrefsDirty=true;}MzDragMode=0;}e.Use();
  }
 }
 public static void MzQuickDraw(){
  if(!MzUiPaint||!MzQuickShown())return;if(MzQuickStyle==null){MzQuickStyle=new GUIStyle();MzQuickStyle.alignment=TextAnchor.MiddleCenter;MzQuickStyle.wordWrap=false;MzQuickStyle.normal.textColor=new Color(1,1,1,1);MzQuickStyle.fontSize=18;}
  for(int i=0;i<2;i++){if(i==0?!MzQuickBoneVisible:!MzQuickRangeVisible)continue;float x=i==0?MzQuickBoneX:MzQuickRangeX,y=i==0?MzQuickBoneY:MzQuickRangeY;MzTint(.2f,.8f,.8f,.9f);MzFill(x,y,88,88,44);MzTint(.02f,.025f,.03f,.96f);MzFill(x+2,y+2,84,84,42);MzTint(1,1,1,1);MzSmall(x+14,y+7,60,i==0?"AIM":"RANGE");GUI.Label(new Rect(x,y+27,88,42),i==0?MzBoneCaption():MzRangeCaption(),MzQuickStyle);}
 }
 public static void MzQuickConfig(float x,float y){
  MzMenuButton(x,y,354,40,"Phạm vi aim: "+MzRangeCaption(),true);if(MzTap(x,y,354,40))MzAimRangeSet((MzAimRangeMode+1)%3);
  MzRowVisual(x,y+46,MzQuickBoneVisible?1:0,"Nút rời: Điểm aim",0);if(MzTap(x,y+46,354,40)){MzQuickBoneVisible=!MzQuickBoneVisible;PlayerPrefs.SetString("HDOAN.QuickBone.Visible",MzQuickBoneVisible?"1":"0");MzPrefsDirty=true;}
  MzRowVisual(x,y+92,MzQuickRangeVisible?1:0,"Nút rời: Phạm vi aim",0);if(MzTap(x,y+92,354,40)){MzQuickRangeVisible=!MzQuickRangeVisible;PlayerPrefs.SetString("HDOAN.QuickRange.Visible",MzQuickRangeVisible?"1":"0");MzPrefsDirty=true;}
 }
 public static Vector3 MzChestPoint(Player target){var head=target.GetHeadTF().position;var hip=target.GetHipTF();if(hip==null){head.y-=.45f;return head;}var delta=hip.position-head;if(!MzPoint(delta)||delta.x*delta.x+delta.y*delta.y+delta.z*delta.z>=36)return new Vector3(float.NaN,0,0);return head+delta*.4f;}
 public static float MzAimScopeScore(float x,float y,float depth,float meters){
  if(!MzFinite(depth)||!MzFinite(meters)||meters<=0||meters>MzRange)return Single.MaxValue;
  bool front=depth>.001f;if(!front&&MzAimRangeMode!=2)return Single.MaxValue;float alignment=1;
  if(front){if(!MzFinite(x)||!MzFinite(y))return Single.MaxValue;float dx=x-Screen.width*.5f,dy=y-Screen.height*.5f,squared=dx*dx+dy*dy;if(!MzFinite(squared))return Single.MaxValue;
   float radius=MzEffectiveFov();if(MzAimRangeMode==0&&(x<0||y<0||x>Screen.width||y>Screen.height||squared>radius*radius))return Single.MaxValue;
   float pixels=Mathf.Sqrt(squared),center=Math.Max(1,Math.Min(Screen.width,Screen.height)*.25f);alignment=pixels/(pixels+center);
  }return .5f*alignment+.5f*meters/(meters+10);
 }
}}
