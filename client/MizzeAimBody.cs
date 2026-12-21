using System;
using System.Globalization;
using UnityEngine;
namespace COW.GamePlay { public partial class SceneEditBoxSelectTool {
 public static bool MzAimBodyEnabled,MzAimBodyHead;
 public static float MzAimBodyDelayMs=185;
 public static object MzAimBodyMatch,MzAimBodyLocal;
 public static double MzAimBodyStart=-1,MzAimBodyLastSignal=-1,MzAimBodyLastNow=-1,MzAimBodyWindowDelay=.185;
 public static float MzAimBodyPreviousBullet=-1;
 public static float MzAimBodyNormalize(float value){if(float.IsNaN(value)||float.IsInfinity(value))return 185;return (float)(Math.Round(Math.Max(150,Math.Min(250,value))/5.0,MidpointRounding.AwayFromZero)*5);}
 public static void MzAimBodyReset(){MzAimBodyMatch=null;MzAimBodyLocal=null;MzAimBodyStart=-1;MzAimBodyLastSignal=-1;MzAimBodyLastNow=-1;MzAimBodyWindowDelay=.185;MzAimBodyPreviousBullet=-1;MzAimBodyHead=false;}
 public static bool MzAimBodyStep(object match,object local,bool firing,float bulletTime,double now,float delay){
  if(match==null||local==null||double.IsNaN(now)||double.IsInfinity(now)){MzAimBodyReset();return false;}
  if(!System.Object.ReferenceEquals(match,MzAimBodyMatch)||!System.Object.ReferenceEquals(local,MzAimBodyLocal)||(MzAimBodyLastNow>=0&&now<MzAimBodyLastNow)){MzAimBodyReset();MzAimBodyMatch=match;MzAimBodyLocal=local;}
  MzAimBodyLastNow=now;bool shot=false;
  if(!float.IsNaN(bulletTime)&&!float.IsInfinity(bulletTime)&&bulletTime>=0){shot=MzAimBodyPreviousBullet>=0&&bulletTime>MzAimBodyPreviousBullet;MzAimBodyPreviousBullet=bulletTime;}
  if(MzAimBodyStart>=0&&now-MzAimBodyLastSignal>=.350){MzAimBodyStart=-1;MzAimBodyLastSignal=-1;MzAimBodyWindowDelay=.185;}
  if(firing&&MzAimBodyStart<0){MzAimBodyStart=now;MzAimBodyWindowDelay=MzAimBodyNormalize(delay)/1000.0;}
  if(MzAimBodyStart<0){MzAimBodyHead=false;return false;}
  if(firing||shot)MzAimBodyLastSignal=now;
  MzAimBodyHead=now>=MzAimBodyStart+MzAimBodyWindowDelay;return MzAimBodyHead;
 }
 public static bool MzAimBodySignal(Player local){return local!=null&&(local.IsFiring()||local.get_IsPrepareAttack());}
 public static void MzAimBodySample(Player local,HGLGCJPLLHH match){
  if(!MzAuthorized()||!MzAimBodyEnabled||MzSwitch==null||!MzSwitch[11]||MzSwitch[12]||local==null||match==null){MzAimBodyReset();return;}
  MzAimBodyStep(match,local,MzAimBodySignal(local),local.LastPlayBulletTrackEffectTime,Time.realtimeSinceStartup,MzAimBodyDelayMs);
 }
 public static Vector3 MzNormalAimPoint(Player target){
  if(MzAimBodyEnabled||MzAimChest){
   var head=target.GetHeadTF().position;var hipTF=target.GetHipTF();
   if(hipTF==null){if(MzAimBodyEnabled&&MzAimBodyHead)return head;head.y-=.45f;return head;}
   var hip=hipTF.position;var delta=hip-head;
   if(!MzPoint(head)||!MzPoint(hip)||delta.x*delta.x+delta.y*delta.y+delta.z*delta.z>=36||head.y<hip.y-.6f)return new Vector3(float.NaN,0,0);
   return MzAimBodyEnabled&&MzAimBodyHead?head:head+delta*.40f;
  }
  if(MzAimNeck){var neck=target.NeckBone;return neck==null?target.GetHeadTF().position:neck.position;}
  return target.GetHeadTF().position;
 }
 public static JNHPMNJDKEN MzBodyInfoA,MzBodyInfoB;
 public static Player MzBodyShotOwner;
 public static Vector3 MzBodyOldA,MzBodyOldB,MzBodyWrittenA,MzBodyWrittenB;
 public static void MzBodyRestoreShot(){
  try{var local=MzBodyShotOwner;
   if(local!=null){if(MzBodyInfoA!=null&&System.Object.ReferenceEquals(local.AHIECPJOJOL,MzBodyInfoA)&&MzSame(MzBodyInfoA.DMHAABEHJFF,MzBodyWrittenA))MzBodyInfoA.DMHAABEHJFF=MzBodyOldA;
    if(MzBodyInfoB!=null&&System.Object.ReferenceEquals(local.BDIDJEBPDHD,MzBodyInfoB)&&MzSame(MzBodyInfoB.DMHAABEHJFF,MzBodyWrittenB))MzBodyInfoB.DMHAABEHJFF=MzBodyOldB;}
  }catch(Exception){}finally{MzBodyShotOwner=null;MzBodyInfoA=null;MzBodyInfoB=null;}
 }
 public static int MzBodyRotationFrame=-1;
 public static bool MzBodyRotationHead;
 public static Player MzBodyRotationLocal;
 public static void MzBodyRotate(Player local,Vector3 point){
  int frame=Time.frameCount;
  if(MzBodyRotationFrame==frame&&System.Object.ReferenceEquals(local,MzBodyRotationLocal)&&MzBodyRotationHead==MzAimBodyHead)return;
  Vector3 direction=point-MzAimOrigin;float length=direction.x*direction.x+direction.y*direction.y+direction.z*direction.z;
  if(!MzPoint(MzAimOrigin)||!MzPoint(direction)||!MzFinite(length)||length<.0001f)return;
  // One command per frame/phase. The Body->Head deadline may promote once
  // inside that frame; repeated weapon reads cannot steer again from another origin.
  MzBodyRotationFrame=frame;MzBodyRotationLocal=local;MzBodyRotationHead=MzAimBodyHead;
  local.SetAimRotation(Quaternion.LookRotation(direction),true);
 }
 public static void MzBodySyncShot(Player local){
  if(!MzOnMainThread()||!MzAuthorized()||(!MzAimBodyEnabled&&!MzAimChest)||!MzSwitch[11]||MzSwitch[12]||local==null||!local.IsLocalPlayer()||MzKnocked(local)||!MzAimBodySignal(local))return;
  // The weapon getter can precede OnGUI. Refresh the same captured burst
  // deadline here instead of consuming the previous repaint's Body/Head flag.
  // Do this even when the target snapshot has expired; never acquire a target here.
  MzAimBodySample(local,COW.GameFacade.CurrentMatch());
  var target=MzAimTarget;float age=Time.realtimeSinceStartup-MzAimStamp;
  if(target==null||age<0||age>.1f||!MzAimTargetAllowed(target)||target.CurHP<=0||!System.Object.ReferenceEquals(COW.GameFacade.CurrentMatch(),MzAimMatch))return;
  Vector3 point=MzNormalAimPoint(target);if(!MzPoint(point))return;
  // Both repaint and weapon callbacks use the same camera-origin snapshot.
  // AimStartPostion is a muzzle/weapon origin and must not steer the camera.
  if(MzAimBodyEnabled)MzBodyRotate(local,point);
  MzBodyRestoreShot();MzBodyShotOwner=local;
  for(int slot=0;slot<2;slot++){
   var info=slot==0?local.AHIECPJOJOL:local.BDIDJEBPDHD;if(info==null||(slot==1&&System.Object.ReferenceEquals(info,local.AHIECPJOJOL)))continue;
   for(int repeat=0;repeat<2;repeat++){
    Vector3 origin=info.DBLKHBPJNBJ,delta=point-origin;float length=delta.x*delta.x+delta.y*delta.y+delta.z*delta.z;
    if(!MzPoint(origin)||(origin.x==0&&origin.y==0&&origin.z==0)||!MzFinite(length)||length<.0001f||!System.Object.ReferenceEquals(info,slot==0?local.AHIECPJOJOL:local.BDIDJEBPDHD))break;
    Vector3 direction=Vector3.Normalize(delta);if(!MzPoint(direction))break;
    if(repeat==0){if(slot==0){MzBodyInfoA=info;MzBodyOldA=info.DMHAABEHJFF;}else{MzBodyInfoB=info;MzBodyOldB=info.DMHAABEHJFF;}}
    if(slot==0)MzBodyWrittenA=direction;else MzBodyWrittenB=direction;info.DMHAABEHJFF=direction;
   }
  }
 }
 public static void MzAimBodyDelaySlider(float x,float y){
  var e=Event.current;
  if(MzOpen&&MzDragMode==0&&e.type==EventType.MouseDown&&new Rect(x,y+25,354,30).Contains(MzPointer))MzDragMode=61;
  if(MzOpen&&MzDragMode==61&&(e.type==EventType.MouseDown||e.type==EventType.MouseDrag||e.type==EventType.MouseUp)){MzAimBodyDelayMs=MzAimBodyNormalize(150+Mathf.Clamp((MzPointer.x-x)/354,0,1)*100);if(e.type==EventType.MouseUp)MzDragMode=0;e.Use();}
  float delay=MzAimBodyNormalize(MzAimBodyDelayMs);MzTint(.94f,.96f,.98f,MzOpenAnim);MzText(x,y,354,"Aim Body · Delay: "+((int)delay).ToString()+" ms");float fill=354*(delay-150)/100;MzTrack(x,y+36,354,fill,.35f,.90f,.75f);MzKnob(x+fill,y+39,.35f,.90f,.75f);
 }
 public static void MzAimBodySettingsSave(){MzPrefsDirty=true;PlayerPrefs.SetString("HDOAN.AimBody.v1",(MzAimBodyEnabled?"1":"0")+"|"+MzAimBodyNormalize(MzAimBodyDelayMs).ToString(CultureInfo.InvariantCulture));}
 public static void MzAimBodySettingsLoad(){
  try{string value=PlayerPrefs.GetString("HDOAN.AimBody.v1","");if(String.IsNullOrEmpty(value))return;var parts=value.Split('|');float delay;if(parts.Length!=2||(parts[0]!="0"&&parts[0]!="1")||!float.TryParse(parts[1],NumberStyles.Float,CultureInfo.InvariantCulture,out delay))return;MzAimBodyDelayMs=MzAimBodyNormalize(delay);if(parts[0]=="1")MzSelectAim(5);else MzAimBodyEnabled=false;}catch(Exception){}
 }
}}
