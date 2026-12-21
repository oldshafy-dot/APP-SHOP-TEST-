using System;
using UnityEngine;
namespace COW.GamePlay
{
    public partial class SceneEditBoxSelectTool:Component
    {
        // VM-owned state; player movement and the game's shared GUI skin stay separate.
        public static bool MzInitialized,MzOpen,MzDragged,MzDrawingEsp;
        public static GameObject MzDriver;
        public static int MzDrawBudget;
        public static bool MzUiPaint;
        public static Texture2D MzUiWhite;
        public static Matrix4x4 MzUiMatrix;
        public static float MzUiMatrixScale;
        public static string[] MzSliderTitles,MzSliderText;
        public static int[] MzSliderValues;
        public static float MzTabAnim,MzScaleX,MzScaleY;
        public static float MzBubbleX,MzBubbleY,MzPanelX,MzPanelY,MzOpenAnim,MzDragDX,MzDragDY,MzDownX,MzDownY,MzFov,MzRange,MzScale;
        public static int MzDragMode,MzTab,MzLineOrigin;
        public static Vector2 MzPointer;
        public static GUIStyle MzLabelStyle,MzCenterStyle,MzWrapStyle,MzNavStyle;
        public static bool[] MzSwitch;
        public static float[] MzSwitchAnim;
        // ESP, box, corners, 3D, name, health, distance, skeleton, head, XYZ, line,
        // aim head on fire, silent on fire, FOV circle, aim target line.
        public static void MzEnsure()
        {
            try {
                if(!MzInitialized){MzUiPaint=true;MzSliderTitles=new string[2];MzSliderText=new string[2];MzSliderValues=new int[2];MzSwitch=new bool[16];MzSwitchAnim=new float[16];MzSwitch[0]=true;MzSwitch[1]=true;MzSwitch[2]=false;MzSwitch[4]=true;MzSwitch[5]=true;MzSwitch[6]=true;MzSwitch[13]=true;MzFov=150;MzRange=150;MzHeadChance=100;MzBubbleX=24;MzBubbleY=96;MzPanelX=120;MzPanelY=16;MzInitialized=true;MzAppearanceInit();MzSettingsLoad();MzQuickInit();if(PlayerPrefs.GetString("HDOAN.Menu.Compact.v1","")!="1"){MzPanelX=120;MzPanelY=16;PlayerPrefs.SetString("HDOAN.Menu.Compact.v1","1");MzPrefsDirty=true;}if(PlayerPrefs.GetString("HDOAN.ESP.Reference.v2","")!="1"){MzLineOrigin=2;PlayerPrefs.SetString("HDOAN.ESP.Reference.v2","1");MzPrefsDirty=true;}MzIgnoreKnock=PlayerPrefs.GetString("HDOAN.IgnoreKnock.v1","1")!="0";try{MzLicenseInit();}catch(Exception){MzLicenseMessage="Lỗi khởi tạo khóa. Thử nhập lại";}}
                if(MzDriver!=null)return;var g=GameObject.Find("__mizze_driver");if(g==null)g=new GameObject("__mizze_driver");if(g.GetComponent(typeof(SceneEditBoxSelectTool))==null)g.AddComponent(typeof(SceneEditBoxSelectTool));UnityEngine.Object.DontDestroyOnLoad(g);MzDriver=g;MzMainThread=System.Threading.Thread.CurrentThread.ManagedThreadId;MzAimFrame=-1;MzSilentFrame=-1;
            }catch(Exception){}
        }
        // IEEE comparisons reject NaN and both infinities without reflected
        // Single.IsNaN/IsInfinity calls for every coordinate and line segment.
        public static bool MzFinite(float f){return f>=Single.MinValue&&f<=Single.MaxValue;}
        public static bool MzPoint(Vector3 p){return MzFinite(p.x)&&MzFinite(p.y)&&MzFinite(p.z);}
        public static void MzTint(float r,float g,float b,float a){if(MzBuilding)MzBatchColor=new Color(r,g,b,a);else if(MzUiPaint)GUI.color=new Color(r,g,b,a);}
        public static float MzTween(float value,float target,float t){float difference=value-target;return difference>-.001f&&difference<.001f?target:Mathf.Lerp(value,target,t); }
        public static void MzFill(float x,float y,float w,float h,float radius)
        {
            if(!MzFinite(x)||!MzFinite(y)||!MzFinite(w)||!MzFinite(h)||w<=0||h<=0)return;
            if(MzBuilding){if(MzBatchReady){MzQuadXY(x,y,x+w,y,x+w,y+h,x,y+h);return;}MzCommand(new Rect(x,y,w,h),Matrix4x4.identity,false,null,MzWhite);return;}
            if(!MzUiPaint)return;
            if(MzUiWhite==null)MzUiWhite=Texture2D.whiteTexture;
            // Rounded DrawTexture uses its explicit color.
            var tint=GUI.color;try{GUI.color=new Color(1,1,1,1);GUI.DrawTexture(new Rect(x,y,w,h),MzUiWhite,ScaleMode.StretchToFill,true,0,tint,0,radius);}finally{GUI.color=tint;}
        }
        public static void MzStyles()
        {
            if(MzLabelStyle!=null)return;
            var label=new GUIStyle();label.fontSize=16;label.wordWrap=false;label.alignment=TextAnchor.MiddleLeft;label.normal.textColor=new Color(1,1,1,1);
            var center=new GUIStyle();center.fontSize=14;center.wordWrap=false;center.alignment=TextAnchor.MiddleCenter;center.normal.textColor=new Color(1,1,1,1);
            var wrap=new GUIStyle();wrap.fontSize=14;wrap.wordWrap=true;wrap.alignment=TextAnchor.UpperLeft;wrap.normal.textColor=new Color(1,1,1,1);
            MzCenterStyle=center;MzWrapStyle=wrap;MzLabelStyle=label;
        }
        public static void MzText(float x,float y,float w,string s){if(MzBuilding){MzCommand(new Rect(x,y,w,28),Matrix4x4.identity,false,s,null);return;}if(!MzUiPaint)return;MzStyles();GUI.Label(new Rect(x,y,w,28),MzUiText(s),MzLabelStyle);}
        public static void MzCenter(float x,float y,float w,float h,string s){if(!MzUiPaint)return;MzStyles();GUI.Label(new Rect(x,y,w,h),MzUiText(s),MzCenterStyle);}
        public static void MzNavText(float x,float y,float w,float h,string text) {
            if(!MzUiPaint)return;if(MzNavStyle==null){MzNavStyle=new GUIStyle();MzNavStyle.fontSize=11;MzNavStyle.alignment=TextAnchor.MiddleCenter;MzNavStyle.wordWrap=false;MzNavStyle.normal.textColor=new Color(1,1,1,1);}GUI.Label(new Rect(x,y,w,h),MzUiText(text),MzNavStyle);
        }
        public static void MzMessage(float x,float y,float w,float h,string s){if(!MzUiPaint)return;MzStyles();GUI.Label(new Rect(x,y,w,h),MzUiText(s),MzWrapStyle);}
        public static void MzLine(float ax,float ay,float bx,float by,float width)
        {
            if(!MzFinite(ax)||!MzFinite(ay)||!MzFinite(bx)||!MzFinite(by)||!MzFinite(width)||width<=0)return;
            if(MzBuilding)width*=Mathf.Clamp(Screen.height/390f,1,4);
            int screenWidth=MzBuilding?MzEspWidth:Screen.width,screenHeight=MzBuilding?MzEspHeight:Screen.height;if((ax<0&&bx<0)||(ax>screenWidth&&bx>screenWidth)||(ay<0&&by<0)||(ay>screenHeight&&by>screenHeight))return;
            float dx=bx-ax,dy=by-ay,length=dy==0?(dx<0?-dx:dx):dx==0?(dy<0?-dy:dy):Mathf.Sqrt(dx*dx+dy*dy);if(!MzFinite(length)||length<.5f||length>screenWidth*3)return;
            if(MzBuilding&&MzBatchReady){
                if(dy==0||dx==0){float x=dy==0?(ax<bx?ax:bx)-width*.5f:ax-width*.5f,y=dy==0?ay-width*.5f:(ay<by?ay:by)-width*.5f,w=dy==0?length+width:width,h=dy==0?width:length+width;MzQuadXY(x,y,x+w,y,x+w,y+h,x,y+h);return;}
                float ux=dx/length,uy=dy/length,half=width*.5f,sx=ax-ux*half,sy=ay-uy*half,ex=bx+ux*half,ey=by+uy*half,nx=-uy*half,ny=ux*half;MzQuadXY(sx-nx,sy-ny,ex-nx,ey-ny,ex+nx,ey+ny,sx+nx,sy+ny);
                MzLineFringe(sx-nx,sy-ny,ex-nx,ey-ny,ex-nx+uy*.75f,ey-ny-ux*.75f,sx-nx+uy*.75f,sy-ny-ux*.75f);
                MzLineFringe(sx+nx,sy+ny,ex+nx,ey+ny,ex+nx-uy*.75f,ey+ny+ux*.75f,sx+nx-uy*.75f,sy+ny+ux*.75f);return;}
            Rect rect;Matrix4x4 lineMatrix=Matrix4x4.identity;bool rotated=false;
            // Axis-aligned edges need no matrix calls. Extend both ends by half the
            // stroke so every shared endpoint overlaps instead of leaving a seam.
            if(dy==0)rect=new Rect((ax<bx?ax:bx)-width*.5f,ay-width*.5f,length+width,width);
            else if(dx==0)rect=new Rect(ax-width*.5f,(ay<by?ay:by)-width*.5f,width,length+width);
            else {rotated=true;lineMatrix=Matrix4x4.TRS(new Vector3(ax,ay,0),Quaternion.Euler(0,0,Mathf.Atan2(dy,dx)*57.29578f),new Vector3(1,1,1));rect=new Rect(-width*.5f,-width*.5f,length+width,width);}
            if(MzBuilding){MzCommand(rect,lineMatrix,rotated,null,MzWhite);return;}
            var old=GUI.matrix;try{if(rotated)GUI.matrix=lineMatrix;GUI.DrawTexture(rect,Texture2D.whiteTexture);}finally{if(rotated)GUI.matrix=old;}
        }
        public static void MzCircle(float cx,float cy,float radius,float width)
        {
            if(!MzFinite(cx)||!MzFinite(cy)||!MzFinite(radius)||radius<=0||radius>16384)return;
            if(MzRing==null||MzHeadRing==null)MzRendererInit();var texture=radius<=12?MzHeadRing:MzRing;float correction=radius<=12?16f/14f:128f/126f;float extent=radius*correction;var rect=new Rect(cx-extent,cy-extent,extent*2,extent*2);
            if(MzBuilding){MzCommand(rect,Matrix4x4.identity,false,null,texture);return;}GUI.DrawTexture(rect,texture);
        }
        public static void MzLayout()
        {
            MzScale=Mathf.Clamp(Screen.height/720f*1.05f,.75f,3);float fitH=Screen.height/456f,fitW=Screen.width/856f;if(MzScale>fitH)MzScale=fitH;if(MzScale>fitW)MzScale=fitW;MzScaleX=MzScaleY=MzScale;
            // Capture raw input before the draw matrix; convert exactly once.
            var p=Event.current.mousePosition;MzPointer=new Vector2(p.x/MzScaleX,p.y/MzScaleY);
            float width=Screen.width/MzScaleX,height=Screen.height/MzScaleY;MzPanelX=Mathf.Clamp(MzPanelX,4,width-844);MzPanelY=Mathf.Clamp(MzPanelY,4,height-444);MzQuickLayout();MzBubbleX=Mathf.Clamp(MzBubbleX,4,width-92);MzBubbleY=Mathf.Clamp(MzBubbleY,4,height-92);
        }
        public static bool MzTap(float x,float y,float w,float h){var e=Event.current;if(!MzOpen||!MzPressValid||MzDragged||e==null||e.type!=EventType.MouseUp||MzDragMode!=0)return false;if(!new Rect(x,y,w,h).Contains(new Vector2(MzPressX,MzPressY)))return false;if(!new Rect(x,y,w,h).Contains(MzPointer))return false;e.Use();return true;}
        public static void MzToggle(int id,float x,float y,string title)
        {
            float a=MzSwitchAnim[id];MzRowVisual(x,y,a,title,Mathf.Sin(a*3.14159265f)*1.5f);
            if(MzTap(x,y,354,40)){MzSwitch[id]=!MzSwitch[id];MzNextEsp=0;MzEspGeometryValid=false;
                if(id==1){if(MzSwitch[1]&&!MzSwitch[3])MzSwitch[2]=true;else if(!MzSwitch[1]){MzSwitch[2]=false;MzSwitch[3]=false;}}
                if((id==2||id==3)&&MzSwitch[id])MzSwitch[1]=true;if(id==11&&MzSwitch[id])MzSwitch[12]=false;if(id==12&&MzSwitch[id])MzSwitch[11]=false;if(id==2&&MzSwitch[id])MzSwitch[3]=false;if(id==3&&MzSwitch[id])MzSwitch[2]=false;if(id==11||id==12)MzResetAim();}
        }
        // Shared row/switch/slider visuals. Geometry and tap rectangles stay unchanged.
        public static void MzRowVisual(float x,float y,float a,string title,float bounce) {
            float o=MzOpenAnim;MzTint(.075f,.083f,.10f,.72f*o);MzFill(x,y,354,40,7);MzTint(.14f,.16f,.19f,.55f*o);MzFill(x+12,y+39,330,1,0);
            MzTint(.89f,.91f,.95f,o);MzText(x+14,y+6,272,title);
            MzTint(.23f+.61f*a,.25f+.61f*a,.29f+.60f*a,o);MzFill(x+302,y+11,36,18,9);
            MzTint(.98f-.89f*a,.99f-.89f*a,1-.88f*a,o);MzFill(x+305+18*a,y+14,12,12,6);
        }
        public static void MzKnob(float cx,float cy,float r,float g,float b) {
            MzTint(.86f,.89f,.94f,.18f*MzOpenAnim);MzFill(cx-12,cy-12,24,24,12);MzTint(1,1,1,MzOpenAnim);MzFill(cx-7,cy-7,14,14,7);
        }

        public static void MzTrack(float x,float y,float w,float fill,float r,float g,float b) {
            MzTint(.18f,.21f,.27f,MzOpenAnim);MzFill(x,y+1,w,4,2);if(fill>0){MzTint(.86f,.89f,.94f,MzOpenAnim);MzFill(x,y+1,fill,4,2);}
        }

        public static void MzSlider(float x,float y,string title,bool fov)
        {
            float min=fov?5:50,max=fov?MzFovMaximum():500,value=fov?MzFovValue():MzRange;MzTint(.91f,.94f,.98f,MzOpenAnim);if(MzUiPaint){int slot=fov?0:1,rounded=(int)(fov?MzEffectiveFov():value);if(MzSliderText[slot]==null||MzSliderTitles[slot]!=title||MzSliderValues[slot]!=rounded){MzSliderTitles[slot]=title;MzSliderValues[slot]=rounded;MzSliderText[slot]=title+"  "+rounded.ToString()+(fov?" px":" m");}MzText(x,y,354,MzSliderText[slot]);}
            var e=Event.current;if(MzOpen&&e.type==EventType.MouseDown&&new Rect(x,y+26,354,32).Contains(MzPointer))MzDragMode=fov?3:4;
            if(MzDragMode==(fov?3:4)&&(e.type==EventType.MouseDown||e.type==EventType.MouseDrag||e.type==EventType.MouseUp)){value=min+Mathf.Clamp((MzPointer.x-x)/354,0,1)*(max-min);if(fov)MzFov=value;else {MzRange=value;MzNextEsp=0;}if(e.type==EventType.MouseUp)MzDragMode=0;e.Use();}
            float fill=354*(value-min)/(max-min);MzTrack(x,y+37,354,fill,.30f,.95f,.76f);MzKnob(x+fill,y+40,.30f,.95f,.76f);
        }
        public static void MzDrag()
        {
            if(!MzAuthorized()){MzDragMode=0;return;}
            var e=Event.current;Vector2 p=MzPointer;
            if(e.type==EventType.MouseDown&&MzDragMode==0){bool panel=MzOpen&&new Rect(MzPanelX,MzPanelY,840,440).Contains(p);if(MzAuthorized()&&!panel&&new Rect(MzBubbleX-4,MzBubbleY-4,96,96).Contains(p)){MzDragMode=1;MzDragDX=p.x-MzBubbleX;MzDragDY=p.y-MzBubbleY;}else if(MzAuthorized()&&MzOpen&&new Rect(MzPanelX+88,MzPanelY,586,58).Contains(p)){MzDragMode=2;MzDragDX=p.x-MzPanelX;MzDragDY=p.y-MzPanelY;}if(MzDragMode>0){MzDownX=p.x;MzDownY=p.y;MzDragged=false;e.Use();}}
            if((MzDragMode==1||MzDragMode==2)&&(e.type==EventType.MouseDrag||e.type==EventType.MouseUp)){float dx=p.x-MzDownX,dy=p.y-MzDownY;if(dx*dx+dy*dy>36)MzDragged=true;if(MzDragged){if(MzDragMode==1){MzBubbleX=Mathf.Clamp(p.x-MzDragDX,4,Screen.width/MzScaleX-92);MzBubbleY=Mathf.Clamp(p.y-MzDragDY,4,Screen.height/MzScale-92);}else{MzPanelX=Mathf.Clamp(p.x-MzDragDX,4,Screen.width/MzScale-844);MzPanelY=Mathf.Clamp(p.y-MzDragDY,4,Screen.height/MzScale-444);}}if(e.type==EventType.MouseUp){if(MzDragMode==1&&!MzDragged){MzOpen=!MzOpen;if(!MzAuthorized())MzTab=2;}MzDragMode=0;}e.Use();}
        }
        public static string MzMenuName(int tab) {
            return tab==0?"ESP":tab==1?"AIM":tab==2?MzAccessText("Quản lý key","Key management"):tab==3?MzAccessText("Màu sắc","Colors"):tab==4?MzAccessText("Cài đặt","Settings"):MzAccessText("Thông tin","Information");
        }
        public static void MzNavIcon(int tab,float x,float y) {
            if(tab==0){MzFill(x,y+2,22,16,4);MzTint(.08f,.09f,.105f,MzOpenAnim);MzFill(x+2,y+4,18,12,2);MzTint(.83f,.86f,.91f,MzOpenAnim);MzFill(x+10,y+6,2,8,1);}
            else if(tab==1){MzFill(x+2,y+1,18,18,9);MzTint(.08f,.09f,.105f,MzOpenAnim);MzFill(x+4,y+3,14,14,7);MzTint(.83f,.86f,.91f,MzOpenAnim);MzFill(x+10,y-2,2,8,1);MzFill(x+10,y+14,2,8,1);MzFill(x-1,y+9,8,2,1);MzFill(x+15,y+9,8,2,1);}
            else if(tab==2){MzFill(x+2,y+4,12,12,6);MzTint(.08f,.09f,.105f,MzOpenAnim);MzFill(x+5,y+7,6,6,3);MzTint(.83f,.86f,.91f,MzOpenAnim);MzFill(x+13,y+9,11,4,1);MzFill(x+20,y+12,3,5,1);}
            else if(tab==3){MzFill(x+1,y+1,20,20,10);MzTint(.08f,.09f,.105f,MzOpenAnim);MzFill(x+5,y+5,12,12,6);MzTint(.83f,.86f,.91f,MzOpenAnim);MzFill(x+15,y+1,7,7,3);}
            else if(tab==4){MzFill(x+1,y+1,20,20,10);MzTint(.08f,.09f,.105f,MzOpenAnim);MzFill(x+5,y+5,12,12,6);MzTint(.83f,.86f,.91f,MzOpenAnim);MzFill(x+6,y+7,3,3,1);MzFill(x+14,y+7,3,3,1);MzFill(x+8,y+14,7,2,1);}
            else if(tab==5){MzFill(x+1,y+1,20,20,10);MzTint(.08f,.09f,.105f,MzOpenAnim);MzFill(x+3,y+3,16,16,8);MzTint(.83f,.86f,.91f,MzOpenAnim);MzFill(x+10,y+5,2,2,1);MzFill(x+10,y+10,2,7,1);}
            else if(tab==6){MzFill(x+5,y+1,12,20,3);MzFill(x,y+3,22,7,2);MzTint(.08f,.09f,.105f,MzOpenAnim);MzFill(x+9,y,4,5,2);}
            else {MzFill(x+1,y+4,20,15,4);MzTint(.08f,.09f,.105f,MzOpenAnim);MzFill(x+3,y+6,16,11,2);MzTint(.83f,.86f,.91f,MzOpenAnim);MzFill(x+8,y,6,5,2);}
        }
        public static void MzDetail(float x,float y) {
            MzTint(.075f,.083f,.10f,.72f*MzOpenAnim);MzFill(x,y,354,312,12);
            MzTint(.91f,.93f,.97f,MzOpenAnim);MzTitle(x+22,y+16,310,MzTab==2?MzAccessText("Thiết bị & phiên","Device & session"):MzTab==3?MzAccessText("Bảng màu hiện tại","Current palette"):MzAccessText("Lựa chọn của bạn","Your selection"));
            MzTint(.17f,.19f,.23f,MzOpenAnim);MzFill(x+22,y+60,310,1,0);
            MzTint(.66f,.70f,.77f,MzOpenAnim);
            if(MzTab==2){MzSmall(x+22,y+80,310,"DEVICE ID");MzText(x+22,y+106,310,MzDeviceHash!=null&&MzDeviceHash.Length>16?MzDeviceHash.Substring(0,16)+"…":"—");MzMessage(x+22,y+164,310,92,Time.realtimeSinceStartup<MzCopyUntil?MzCopyMessage:MzLicenseMessage);}
            else if(MzTab==3){for(int i=0;i<3;i++){Color c=i==0?MzEspColor:i==1?MzFovColor:MzHealthColor;MzTint(c.r,c.g,c.b,MzOpenAnim);MzFill(x+22,y+82+i*62,36,36,8);MzTint(.88f,.91f,.96f,MzOpenAnim);MzText(x+74,y+77+i*62,250,i==0?"ESP":i==1?"FOV":MzAccessText("Máu","Health"));MzTint(.55f,.60f,.69f,MzOpenAnim);MzSmall(x+74,y+104+i*62,250,"#"+MzColorHex(c));}}
            else {MzMessage(x+22,y+82,310,150,MzAccessText("Cài đặt menu HDOAN","HDOAN menu settings"));}
        }
        public static void MzPanel()
        {
            float x=MzPanelX,y=MzPanelY,o=MzOpenAnim;if(!MzAuthorized())return;
            MzTint(0,0,0,.20f*o);MzFill(x+4,y+7,840,440,18);
            MzTint(.045f,.050f,.062f,.99f*o);MzFill(x,y,840,440,16);
            MzMenuBackdrop(x,y,o);
            MzTint(.065f,.073f,.088f,o);MzFill(x+6,y+6,76,428,12);
            MzTint(.94f,.95f,.98f,o);MzBadgeImageInit();if(MzBadgeTexture!=null)GUI.DrawTexture(new Rect(x+24,y+10,44,44),MzBadgeTexture);else MzCenter(x+14,y+13,60,34,"MZ");
            MzTint(.18f,.20f,.24f,o);MzFill(x+22,y+56,44,1,0);
            for(int n=0;n<6;n++){
                int tab=n;float ny=y+66+n*60;bool active=MzTab==tab;
                if(active){MzTint(.17f,.185f,.21f,o);MzFill(x+14,ny,60,46,9);MzTint(.95f,.96f,1,o);MzFill(x+6,ny+12,2,22,1);}
                MzTint(active?.96f:.48f,active?.97f:.52f,active?1:.59f,o);MzNavIcon(tab,x+33,ny+6);
                MzTint(active?.96f:.48f,active?.97f:.52f,active?1:.59f,o);MzNavText(x+14,ny+27,60,17,tab==0?"ESP":tab==1?"AIM":tab==2?"KEY":tab==3?"MÀU":tab==4?"SET":"Thông tin");
                if(MzTap(x+14,ny,60,46)){MzTab=tab;}
            }
            MzTint(.95f,.96f,.99f,o);MzTitle(x+104,y+8,470,MzBrandLabel());MzSmall(x+104,y+40,470,MzMenuName(MzTab));
            MzTint(.12f,.135f,.16f,o);MzFill(x+682,y+15,38,32,8);MzFill(x+728,y+15,44,32,8);MzFill(x+780,y+15,38,32,8);
            MzTint(.78f,.82f,.89f,o);MzCenter(x+682,y+15,38,32,MzLanguage==1?"EN":"VI");MzCenter(x+728,y+15,44,32,MzAccessText("Ẩn","Hide"));MzCenter(x+780,y+15,38,32,"×");
            if(MzTap(x+682,y+15,38,32))MzChooseLanguage=true;if(MzTap(x+728,y+15,44,32))MzToggleVisibility();if(MzTap(x+780,y+15,38,32)){MzOpen=false;MzDragMode=0;}
            MzTint(.13f,.15f,.18f,o);MzFill(x+104,y+66,710,1,0);
            if(MzChooseLanguage){MzLanguagePanel(x+104,y+80);return;}
            float rowY=y+80;
            if(MzTab==0)MzEspList(x+104,rowY);else if(MzTab==1)MzAimList(x+104,rowY);
            else if(MzTab==5)MzInformationPanel(x+104,rowY);
            else {if(MzTab==2)MzAccountPanel(x+104,rowY);else if(MzTab==3)MzColorPanel(x+104,rowY);else MzParitySettings(x+104,rowY);MzDetail(x+474,rowY);}
        }
        public void OnGUI()
        {
            if(MzGuiRunning)return;
            if(this==null||Event.current==null||gameObject==null||gameObject.name!="__mizze_driver")return;MzControlId=GUIUtility.GetControlID(0x4D5A36,FocusType.Passive);var type=Event.current.type;MzInputLifecycle();MzGesturePoll();
            if(type==EventType.Ignore||type==EventType.MouseLeaveWindow){MzReleasePointer();MzTouchUiHeld=false;return;}
            if(type==EventType.TouchDown)type=EventType.MouseDown;else if(type==EventType.TouchUp)type=EventType.MouseUp;else if(type==EventType.TouchMove)type=EventType.MouseDrag;
            if(type!=EventType.Repaint&&type!=EventType.MouseDown&&type!=EventType.MouseDrag&&type!=EventType.MouseUp)return;bool release=type==EventType.MouseUp,pointer=type!=EventType.Repaint;
            bool acceptedPointer=false;
            MzMainThread=System.Threading.Thread.CurrentThread.ManagedThreadId;bool previousPaint=MzUiPaint;MzUiPaint=type==EventType.Repaint;var color=GUI.color;var contentColor=GUI.contentColor;var matrix=GUI.matrix;Font oldFont=null;bool fontChanged=false;MzGuiRunning=true;
            try {
                if(MzUiPaint){MzLicensePoll();}GUI.matrix=Matrix4x4.identity;MzLayout();if(!MzAuthorized()){MzOpen=false;MzOpenAnim=0;MzUiHidden=true;MzChooseLanguage=false;MzDragMode=0;MzResetAim();MzReleasePointer();MzAccessPanel(0,0);return;}MzLayout();if(MzUiPaint)MzTouchUiPoll();if(pointer&&(MzUiHidden||MzChordReady))return;if(pointer&&type==EventType.MouseDown&&!MzTouchUiInside(MzPointer))return;if(!MzBeginPointer(type))return;if(pointer){acceptedPointer=true;MzTouchUiHeld=false;MzGuiInputSeen=true;MzGuiInputFrame=Time.frameCount;MzGuiInputActive=!release;if(type==EventType.MouseDown)MzGuiTrackFinger();}if(Event.current.type!=type)Event.current.type=type;MzQuickDrag();MzDrag();
                if(MzUiPaint){GUI.contentColor=new Color(1,1,1,1);MzFontInit();if(MzFont!=null){oldFont=GUI.skin.font;GUIStyle.SetDefaultFont(MzFont);fontChanged=true;}}
                if(Event.current.type==EventType.Repaint){try{MzAimBodySample(COW.GameFacade.GetLocalPlayerOrObServer(),COW.GameFacade.CurrentMatch());MzSettingsTick();MzMemoryTick();}catch(Exception){}MzMotion=(Mathf.Sin(Time.realtimeSinceStartup*2.4f)+1)*.5f;float t=Mathf.Clamp(Time.unscaledDeltaTime*14,0,1);MzOpenAnim=MzTween(MzOpenAnim,MzOpen?1:0,t);if(MzOpen||MzOpenAnim>.02f){MzTabAnim=MzTween(MzTabAnim,MzTab,t);for(int i=0;i<MzSwitch.Length;i++)MzSwitchAnim[i]=MzTween(MzSwitchAnim[i],MzSwitch[i]?1:0,t);}if(MzAuthorized()){MzRender();MzRunAim();}else MzResetAim();}
                if(MzUiPaint){if(MzUiMatrixScale!=MzScale){MzUiMatrix=Matrix4x4.TRS(new Vector3(),Quaternion.Euler(0,0,0),new Vector3(MzScaleX,MzScaleY,1));MzUiMatrixScale=MzScale;}GUI.matrix=MzUiMatrix;}
                if(!MzUiHidden){if(MzAuthorized()){MzBadge();MzQuickDraw();}if(MzOpen||MzOpenAnim>.02f)MzPanel();}if(MzUiPaint){MzCodepatchReplaceTick(MzOpen||MzOpenAnim>.02f);MzFileinfoReplaceTick(MzOpen||MzOpenAnim>.02f);MzMenuReady=true;MzRemoveLocalConfig();}
            }catch(Exception){}finally{MzGuiRunning=false;MzUiPaint=previousPaint;MzFinishPointer(release&&acceptedPointer,pointer&&acceptedPointer);if(release&&acceptedPointer)MzSettingsSave();if(fontChanged)GUIStyle.SetDefaultFont(oldFont);GUI.color=color;GUI.contentColor=contentColor;GUI.matrix=matrix;}
        }
    }
}

