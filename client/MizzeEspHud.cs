using System;
using UnityEngine;
namespace COW.GamePlay
{
    public partial class SceneEditBoxSelectTool
    {
        public static float MzEspPointScale(){return Mathf.Clamp(Screen.height/390f,.5f,4);}
        public static float MzSnaplineStartY(){float s=MzEspPointScale();return MzLineOrigin==0?Screen.height-8*s:MzLineOrigin==1?Screen.height*.5f:55*s;}
        public static void MzEspLabel(Rect rect,string text,float pointSize){int i=MzCommandCount;MzCommand(rect,Matrix4x4.identity,false,text,null);if(MzCommandCount>i)MzTextSizes[i]=(int)Math.Max(9,pointSize*MzEspPointScale());}
        public static int MzPeople,MzBots;
        public static string MzPeopleText,MzBotsText;
        public static bool MzCountValid;
        public static string MzCountText;
        public static GUIStyle MzCountStyle;
        public static string MzPeopleNumber,MzBotsNumber;
        public static GUIStyle MzEspStyle;
        public static string[] MzFullNames,MzShortNames;
        public static string MzCachedName(string name,int slot)
        {
            if(name==null)return null;if(MzFullNames==null){MzFullNames=new string[64];MzShortNames=new string[64];}
            if(!String.Equals(MzFullNames[slot],name)){MzFullNames[slot]=name;MzShortNames[slot]=name.Length>20?name.Substring(0,19)+"…":name;}return MzShortNames[slot];
        }
        // Publish only actors whose current projected ESP emitted geometry/text.
        // The renderer already bounds actor work; do not scan the roster again.
        public static void MzCommitCounts(int people,int bots)
        {
            bool changed=MzCountText==null||people!=MzPeople||bots!=MzBots;
            if(MzPeopleText==null||people!=MzPeople){MzPeople=people;MzPeopleText="Người chơi: "+people.ToString();MzPeopleNumber=people.ToString();}
            if(MzBotsText==null||bots!=MzBots){MzBots=bots;MzBotsText="Bot: "+bots.ToString();MzBotsNumber=bots.ToString();}
            if(changed)MzCountText=people==0&&bots==0?"HDOAN":"HDOAN ["+people.ToString()+"] | BOT ["+bots.ToString()+"]";
            MzCountValid=true;
        }
        public static void MzResetCounts()
        {
            MzCountValid=false;MzCountText=null;MzPeopleText=null;MzBotsText=null;MzPeople=0;MzBots=0;
        }
        public static void MzEspStyles()
        {
            if(MzEspStyle!=null)return;var style=new GUIStyle();style.fontSize=12;style.wordWrap=false;style.alignment=TextAnchor.MiddleCenter;style.normal.textColor=new Color(1,1,1,1);MzEspStyle=style;
        }
        public static void MzCountHud()
        {
            if(!MzAuthorized())return;
            if(!MzSwitch[8]&&!MzSwitch[9])return;
            var match=COW.GameFacade.CurrentMatch();var camera=Camera.main;if(match==null||camera==null)return;
            int people=0,bots=0;var list=match.ICECFHAFBJC();if(list==null)return;
            for(int i=0;i<list.Count&&i<128;i++){try{var p=list[i] as Player;if(!MzEnemy(p))continue;var position=p.RootTransform.position;if(Vector3.Distance(position,camera.transform.position)>MzRange)continue;if(!MzSwitch[9]&&camera.WorldToScreenPoint(position).z<=0)continue;if(p.IsClientBot)bots++;else people++;}catch(Exception){}}
            MzCommitCounts(people,bots);
            float scale=MzEspPointScale(),width=Math.Min(Screen.width-16,300*scale),height=30*scale;
            float x=(Screen.width-width)*.5f,y=25*scale;
            if(MzCountStyle==null){var style=new GUIStyle();style.alignment=TextAnchor.MiddleCenter;style.wordWrap=false;style.normal.textColor=new Color(1,1,1,1);MzCountStyle=style;}
            MzCountStyle.fontSize=(int)(16*scale);bool empty=people==0&&bots==0;
            var rect=new Rect(x,y,width,height);MzTint(0,0,0,.85f);GUI.Label(new Rect(x+1,y+1,width,height),MzCountText,MzCountStyle);
            MzTint(empty?.196f:1,empty?1:0,empty?.314f:0,1);GUI.Label(rect,MzCountText,MzCountStyle);GUI.Label(new Rect(x+.5f,y,width,height),MzCountText,MzCountStyle);

        }
    }
}
