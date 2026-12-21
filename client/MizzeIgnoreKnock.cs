using System;using UnityEngine;
namespace COW.GamePlay {public partial class SceneEditBoxSelectTool {
 public static bool MzIgnoreKnock=true;
 public static bool MzKnocked(Player p){return p!=null&&(p.IsDieing||p.IsKnockedDownBleed);}
 public static bool MzAimTargetAllowed(Player p){return p!=null&&(!MzIgnoreKnock||!MzKnocked(p));}
 public static void MzIgnoreKnockRow(float x,float y){
  MzRowVisual(x,y,MzIgnoreKnock?1:0,MzAccessText("Ignore Knock · Bỏ qua gục","Ignore Knock"),0);
  if(MzTap(x,y,354,40)){MzIgnoreKnock=!MzIgnoreKnock;MzResetAim();PlayerPrefs.SetString("HDOAN.IgnoreKnock.v1",MzIgnoreKnock?"1":"0");MzPrefsDirty=true;}
 }
}}
