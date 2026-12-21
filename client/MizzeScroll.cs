using System;
using UnityEngine;
namespace COW.GamePlay
{
    public partial class SceneEditBoxSelectTool
    {
        public static float[] MzScroll,MzScrollTarget;
        public static float MzScrollDown,MzScrollStart;
        public static float MzHeadChance;
        public static string MzChanceLabel;
        public static int MzChanceValue;
        public static void MzScrollBefore(float x,float y,float height,float content)
        {
            if(MzScroll==null){MzScroll=new float[2];MzScrollTarget=new float[2];}
            int tab=MzTab;float maximum=content-height;if(maximum<0)maximum=0;var e=Event.current;
            if(MzDragMode==8&&(e.type==EventType.MouseDrag||e.type==EventType.MouseUp)){
                float delta=MzPointer.y-MzScrollDown;if(Math.Abs(delta)>6)MzDragged=true;
                if(MzDragged){MzScrollTarget[tab]=Mathf.Clamp(MzScrollStart-delta,0,maximum);MzScroll[tab]=MzScrollTarget[tab];}
                if(e.type==EventType.MouseUp){MzDragMode=0;if(MzDragged||!new Rect(x,y,MzTab==1?724:354,height).Contains(MzPointer))e.Use();}else e.Use();
            }
            MzScrollTarget[tab]=Mathf.Clamp(MzScrollTarget[tab],0,maximum);
            if(MzUiPaint&&MzDragMode!=8)MzScroll[tab]=MzTween(MzScroll[tab],MzScrollTarget[tab],Mathf.Clamp(Time.unscaledDeltaTime*18,0,1));
        }
        public static void MzScrollAfter(float x,float y,float height,float content)
        {
            var e=Event.current;int tab=MzTab;
            if(MzOpen&&MzDragMode==0&&e.type==EventType.MouseDown&&new Rect(x,y,MzTab==1?724:354,height).Contains(MzPointer)){MzDragMode=8;MzScrollDown=MzPointer.y;MzScrollStart=MzScrollTarget[tab];MzDragged=false;e.Use();}
            float maximum=content-height;if(maximum>0){float thumb=height*height/content;MzTint(.58f,.72f,.82f,.10f*MzOpenAnim);MzFill(x+(MzTab==1?728:358),y,3,height,1.5f);MzTint(.73f,.78f,.86f,.80f*MzOpenAnim);MzFill(x+(MzTab==1?728:358),y+(height-thumb)*MzScroll[tab]/maximum,3,thumb,1.5f);}
        }
        public static bool MzRowVisible(float y,float height,float top,float bottom){return y>=top&&y+height<=bottom;}
        public static void MzChanceSlider(float x,float y)
        {
            float value=Mathf.Clamp(MzHeadChance,0,100);var e=Event.current;
            if(MzOpen&&e.type==EventType.MouseDown&&new Rect(x,y+25,354,27).Contains(MzPointer))MzDragMode=9;
            if(MzDragMode==9&&(e.type==EventType.MouseDown||e.type==EventType.MouseDrag||e.type==EventType.MouseUp)){
                MzHeadChance=(int)(Mathf.Clamp((MzPointer.x-x)/354,0,1)*100+.5f);MzChanceFrame=-1;if(e.type==EventType.MouseUp)MzDragMode=0;e.Use();value=MzHeadChance;
            }
            if(MzUiPaint){int rounded=(int)value;if(MzChanceLabel==null||rounded!=MzChanceValue){MzChanceValue=rounded;MzChanceLabel="Silent · Đầu "+rounded.ToString()+"% · Thân "+(100-rounded).ToString()+"%";}MzTint(.91f,.94f,.98f,MzOpenAnim);MzText(x,y,354,MzChanceLabel);}
            float fill=354*value/100;MzTrack(x,y+36,354,fill,.36f,.74f,1);MzKnob(x+fill,y+39,.36f,.74f,1);
        }
        public static void MzEspList(float x,float y) {
            for(int i=0;i<11;i++){int col=i<6?0:1,row=i<6?i:i-6;string title=i==0?"Bật ESP":i==1?"Khung người chơi":i==2?"Khung góc":i==3?"Khung 3D":i==4?"Tên người chơi":i==5?"Máu + HP bên phải":i==6?"Khoảng cách":i==7?"Xương người chơi":i==8?"Đếm địch 180°":i==9?"Đếm địch 360°":"Đường kẻ";MzToggle(i,x+col*370,y+row*44,title);}
            MzSlider(x,y+266,"Tầm ESP",false);MzTint(.09f,.105f,.13f,MzOpenAnim);MzFill(x+370,y+266,354,40,7);MzTint(.82f,.86f,.92f,MzOpenAnim);MzCenter(x+370,y+266,354,40,"Tia nối: "+(MzLineOrigin==0?"Dưới màn hình":"Trên màn hình"));if(MzTap(x+370,y+266,354,40)){MzLineOrigin=MzLineOrigin==0?2:0;MzEspGeometryValid=false;MzNextEsp=0;}
        }
        public static void MzAimList(float x,float y)
        {
            const float height=312,content=584;MzScrollBefore(x,y,height,content);float top=y,bottom=y+height,offset=MzScroll[1];
            float activation=y-offset;if(MzRowVisible(activation,40,top,bottom))MzAimActivationRow(x,activation);
            for(int i=0;i<6;i++){float row=y+(i+1)*44-offset;if(MzRowVisible(row,40,top,bottom))MzAimChoice(i+1,x,row,i==0?"Aim đầu":i==1?"Aim cổ":i==2?"Aim silent":i==3?"Aim Drag · Kéo khi bắn":i==4?"Aim Body":"Aim ngực");}
            for(int i=0;i<2;i++){float row=y+308+i*44-offset;if(MzRowVisible(row,40,top,bottom))MzToggle(13+i,x,row,i==0?"Vòng FOV":"Đường ngắm mục tiêu");}
            float chance=y+400-offset;if(MzRowVisible(chance,52,top,bottom))MzChanceSlider(x,chance);
            float fov=y+460-offset;if(MzRowVisible(fov,56,top,bottom))MzSlider(x,fov,"Kích cỡ FOV",true);
            float range=y+522-offset;if(MzRowVisible(range,56,top,bottom))MzSlider(x,range,"Tầm ngắm",false);
            MzAimBodyDelaySlider(x+370,y);MzObstacleRow(x+370,y+80);MzIgnoreKnockRow(x+370,y+132);MzQuickConfig(x+370,y+184);
            MzScrollAfter(x,y,height,content);
        }
    }
}
