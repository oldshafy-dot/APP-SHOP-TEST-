using UnityEngine;
namespace COW.GamePlay { public partial class SceneEditBoxSelectTool {
 public static bool MzAimThroughWalls;
 public static void MzObstacleRow(float x,float y){MzMenuButton(x,y,354,40,MzAccessText("Vật cản: ","Obstacles: ")+(MzAimThroughWalls?MzAccessText("Xuyên","Ignore"):MzAccessText("Không xuyên","Check")),true);if(MzTap(x,y,354,40)){MzAimThroughWalls=!MzAimThroughWalls;PlayerPrefs.SetString("HDOAN.AimThroughWalls.v1",MzAimThroughWalls?"1":"0");MzPrefsDirty=true;MzResetAim();}}
 public static void MzParitySettings(float x,float y){
  MzMenuButton(x,y,354,40,MzLanguage==1?"English / Tiếng Việt":"Tiếng Việt / English",true);
  if(MzTap(x,y,354,40))MzSetLanguage(1-MzLanguage);
  MzMessage(x,y+55,354,90,MzAccessText("Ẩn/hiện: chạm 4 ngón hai lần","Hide/show: four-finger double tap"));
 }
}}
