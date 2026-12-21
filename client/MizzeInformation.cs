using UnityEngine;
namespace COW.GamePlay {public partial class SceneEditBoxSelectTool {
 public static void MzInformationPanel(float x,float y){
  MzTint(.95f,.96f,.99f,MzOpenAnim);MzTitle(x,y,710,"Thông tin");
  MzTint(.68f,.74f,.82f,MzOpenAnim);MzText(x,y+50,710,"Liên hệ Telegram");
  MzTint(.35f,.90f,.75f,MzOpenAnim);MzText(x,y+82,710,"https://t.me/HdoanDev");
  MzTint(.68f,.74f,.82f,MzOpenAnim);MzText(x,y+140,710,"Zalo");
  MzTint(.95f,.96f,.99f,MzOpenAnim);MzText(x,y+172,710,"0334425341");
 }
}}
