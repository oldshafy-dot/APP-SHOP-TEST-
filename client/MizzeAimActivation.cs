using System;
using UnityEngine;
namespace COW.GamePlay {public partial class SceneEditBoxSelectTool {
    // 0 migrates the older firing preference; both choices require a clear head/neck ray.
    public static int MzAimActivation=2;
    public static void MzAimActivationSet(int value) {
        if(value<0||value>2)return;MzAimActivation=value==0?2:value;MzResetAim();
        PlayerPrefs.SetString("Mizze.AimActivation.v1",MzAimActivation.ToString());MzPrefsDirty=true;
    }
    public static void MzAimActivationLoad() {
        try{int value=Convert.ToInt32(PlayerPrefs.GetString("Mizze.AimActivation.v1","0"));if(value>=0&&value<=2)MzAimActivation=value==0?2:value;}catch(Exception){}
    }
    public static bool MzAimActivationAllows(Player local) {
        if(!MzSwitch[11]||MzAimDragEnabled||MzSwitch[12])return local.IsFiring();
        if(MzAimActivation!=1&&!(MzAimBodyEnabled?MzAimBodySignal(local):local.IsFiring()))return false;
        return MzAimThroughWalls||(MzAimVisible(local,MzAimTarget,MzAimOrigin,MzAimPoint)&&MzAutoCoverState==3);
    }
    public static void MzAimActivationRow(float x,float y) {
        string title=MzAimActivation==1?"Đầu / cổ / Body: Luôn luôn":"Đầu / cổ / Body: Khi bắn";
        title=MzAccessText(title,MzAimActivation==1?"Head / neck / Body: Always":"Head / neck / Body: Firing");
        MzMenuButton(x,y,354,40,title,true);
        if(MzTap(x,y,354,40))MzAimActivationSet(MzAimActivation==1?2:1);
    }
}}
