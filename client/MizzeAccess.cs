using System;using UnityEngine;
namespace COW.GamePlay {public partial class SceneEditBoxSelectTool {
 public static string MzDeviceHash,MzCopyMessage;public static float MzCopyUntil;
 public static string MzAccessText(string vi,string en){return MzLanguage==1?en:vi;}
 public static void MzAccessPanel(float x,float y){}
 public static void MzAccountPanel(float x,float y){MzTint(.83f,.90f,1,MzOpenAnim);MzText(x,y,354,MzBrandLabel());MzMessage(x,y+38,354,58,"Menu không key. Xác thực trong IPA trước khi inject.");}
}}
