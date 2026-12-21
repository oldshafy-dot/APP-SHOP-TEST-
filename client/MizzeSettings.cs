using System;
using UnityEngine;
namespace COW.GamePlay
{
    public partial class SceneEditBoxSelectTool
    {
        public static bool MzPrefsDirty;
        public static string MzSettingsLast;
        public static float MzSettingsNext;
        public static string MzSettingsKey(){return "HDOAN.Settings.parity.v1";}
        public static string MzSettingsSnapshot()
        {
            int mask=0;for(int i=0;i<15;i++)if(MzSwitch[i])mask|=1<<i;
            return "1|"+mask.ToString()+"|"+MzAimMode().ToString()+"|"+"0"+"|"+((int)Mathf.Clamp(MzHeadChance,0,100)).ToString()+"|"+((int)MzFovValue()).ToString()+"|"+((int)Mathf.Clamp(MzRange,50,500)).ToString()+"|"+MzLineOrigin.ToString()+"|"+((int)MzBubbleX).ToString()+"|"+((int)MzBubbleY).ToString()+"|"+((int)MzPanelX).ToString()+"|"+((int)MzPanelY).ToString()+"|"+"0"+"|"+"20";
        }
        public static void MzSettingsLoad()
        {
            MzAimActivationLoad();MzAimBodySettingsLoad();MzAimThroughWalls=PlayerPrefs.GetString("HDOAN.AimThroughWalls.v1","0")=="1";
            // Preferences never grant authorization: no key, signature, lease,
            // device binding or hidden UI flag is accepted from this record.
            try{
                string text=PlayerPrefs.GetString(MzSettingsKey(),"");if(text.Length==0||text.Length>180)return;var parts=text.Split('|');if((parts.Length!=12&&parts.Length!=14)||parts[0]!="1")return;
                int[] values=new int[11];for(int i=0;i<11;i++)values[i]=Convert.ToInt32(parts[i+1]);
                int mask=values[0],mode=values[1],reload=values[2],chance=values[3],fov=values[4],range=values[5],origin=values[6];
                if(mask<0||mask>32767||mode<0||mode>6||reload<0||reload>1||chance<0||chance>100||fov<5||fov>500||range<50||range>500||origin<0||origin>2)return;
                for(int i=7;i<11;i++)if(values[i]<0||values[i]>16384)return;
                int chute=parts.Length==14?Convert.ToInt32(parts[12]):0,speed=parts.Length==14?Convert.ToInt32(parts[13]):20;if(chute<0||chute>1||speed<10||speed>200)return;
                // Validate everything before committing any part of the record.
                for(int i=0;i<15;i++)MzSwitch[i]=(mask&(1<<i))!=0;MzSwitch[15]=false;
                if(MzSwitch[2]&&MzSwitch[3])MzSwitch[3]=false;
                MzSelectAim(mode);
                MzHeadChance=chance;MzFov=Mathf.Clamp(fov,5,MzFovMaximum());MzRange=range;MzLineOrigin=origin;
                
                MzBubbleX=values[7];MzBubbleY=values[8];MzPanelX=values[9];MzPanelY=values[10];MzNextEsp=0;
                MzSettingsLast=MzSettingsSnapshot();
            }catch(Exception){}
        }
        public static void MzSettingsSave()
        {
            if(!MzInitialized||MzSwitch==null||!MzAuthorized())return;
            try{MzAimBodySettingsSave();string text=MzSettingsSnapshot();if(text!=MzSettingsLast){PlayerPrefs.SetString(MzSettingsKey(),text);MzPrefsDirty=true;}
                if(MzPrefsDirty){PlayerPrefs.Save();MzSettingsLast=text;MzPrefsDirty=false;}MzStateWrite();
            }catch(Exception){}
        }
        public static void MzSettingsTick()
        {
            float now=Time.realtimeSinceStartup;if(!MzFinite(now)||now<MzSettingsNext)return;MzSettingsNext=now+.5f;
            if(!MzPointerCaptured&&MzDragMode==0)MzSettingsSave();
        }
    }
}
