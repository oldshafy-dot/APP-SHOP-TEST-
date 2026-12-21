using System;
using UnityEngine;
namespace COW.GamePlay
{
    public partial class SceneEditBoxSelectTool
    {
        public static bool MzAimNeck,MzAimDragEnabled;
        public static float[] MzAimChoiceAnim;
        public static int MzAimMode(){return MzSwitch==null?0:MzAimBodyEnabled?5:MzAimChest?6:MzAimDragEnabled?4:MzSwitch[12]?3:MzSwitch[11]?(MzAimNeck?2:1):0;}
        public static void MzSelectAim(int mode)
        {
            if(MzSwitch==null||mode<0||mode>6)return;
            MzResetAim();MzDragAimClear();MzAimBodyReset();MzAimBodyEnabled=mode==5;MzAimChest=mode==6;MzAimDragEnabled=mode==4;MzAimNeck=mode==2;MzSwitch[11]=mode==1||mode==2||mode==5||mode==6;MzSwitch[12]=mode==3;if(mode==1||mode==2||mode==5||mode==6){MzQuickRegularBone=mode==1?0:mode==2?1:mode==6?2:3;PlayerPrefs.SetString("HDOAN.QuickBone.v1",MzQuickRegularBone.ToString());MzPrefsDirty=true;}
        }
        public static void MzAimChoice(int mode,float x,float y,string title)
        {
            if(MzAimChoiceAnim==null||MzAimChoiceAnim.Length<6)MzAimChoiceAnim=new float[6];
            bool selected=MzAimMode()==mode;int index=mode-1;
            if(MzUiPaint)MzAimChoiceAnim[index]=MzTween(MzAimChoiceAnim[index],selected?1:0,Mathf.Clamp(Time.unscaledDeltaTime*16,0,1));
            float a=MzAimChoiceAnim[index],o=MzOpenAnim;
            MzTint(.10f+.03f*a,.13f+.08f*a,.17f+.05f*a,(.30f+.20f*a)*o);MzFill(x,y,354,40,12);
            MzTint(.30f,.95f,.76f,a*o);MzFill(x+5,y+11,3,18,1.5f);
            MzTint(.91f,.94f,.98f,o);MzText(x+16,y+6,276,title);
            MzTint(.48f+.08f*a,.55f+.40f*a,.62f+.14f*a,.65f*o);MzFill(x+314,y+10,20,20,5);
            MzTint(.09f,.115f,.15f,o);MzFill(x+315,y+11,18,18,4);
            if(a>.01f){MzTint(.30f,.95f,.76f,a*o);MzFill(x+316,y+12,16,16,3);MzTint(.09f,.115f,.15f,a*o);for(int i=0;i<3;i++)MzFill(x+318+i,y+18+i,2,2,0);for(int i=0;i<7;i++)MzFill(x+321+i,y+21-i,2,2,0);}
            if(MzTap(x,y,354,40)){MzSelectAim(selected?0:mode);}
        }
    }
}
