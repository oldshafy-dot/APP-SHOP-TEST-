using System;
using UnityEngine;
namespace COW.GamePlay
{
    public partial class SceneEditBoxSelectTool
    {
        public static int[] MzDragAimIds,MzDragAimSeen;
        public static Vector2[] MzDragAimPositions;
        public static bool[] MzDragAimEligible;
        public static int MzDragAimFrame,MzDragAimWidth,MzDragAimHeight;
        public static bool MzDragAimSampled,MzDragAimMoving;
        public static float MzDragAimClock;
        public static float MzDragAimLift;
        public static float MzDragAimDX,MzDragAimDY,MzDragAimMotion;
        public static Player MzDragAimSoftTarget;
        public static HGLGCJPLLHH MzDragAimContext;
        public static void MzDragAimClear()
        {
            MzDragAimSampled=false;MzDragAimMoving=false;MzDragAimClock=0;MzDragAimContext=null;MzDragAimLift=0;MzDragAimSoftTarget=null;MzDragAimDX=0;MzDragAimDY=0;MzDragAimMotion=0;
            if(MzDragAimIds!=null)for(int i=0;i<4;i++){MzDragAimIds[i]=-1;MzDragAimSeen[i]=-1;MzDragAimEligible[i]=false;}
        }
        public static bool MzDragAimActive()
        {
            // Independent from IMGUI pointer capture: reading input never consumes
            // game touches, and a menu/slider/three-finger gesture cannot aim.
            if(!MzAimDragEnabled||!MzOnMainThread()||!MzAuthorized()||MzOpen||MzChooseLanguage||MzPointerCaptured||MzDragMode!=0){MzDragAimClear();return false;}
            var match=COW.GameFacade.CurrentMatch();if(match==null){MzDragAimClear();return false;}
            if(!System.Object.ReferenceEquals(match,MzDragAimContext))MzDragAimClear();
            int frame=Time.frameCount;if(MzDragAimSampled&&MzDragAimFrame==frame)return MzDragAimMoving;
            float now=Time.realtimeSinceStartup;int width=Screen.width,height=Screen.height;
            if(!MzFinite(now)||now<MzDragAimClock||now-MzDragAimClock>.25f||width!=MzDragAimWidth||height!=MzDragAimHeight)MzDragAimClear();
            MzDragAimContext=match;MzDragAimClock=now;MzDragAimFrame=frame;MzDragAimSampled=true;MzDragAimMoving=false;MzDragAimWidth=width;MzDragAimHeight=height;
            try{
                int count=Input.touchCount;if(count<=0||count>2){MzDragAimClear();return false;}
                if(MzDragAimIds==null){MzDragAimIds=new int[4];MzDragAimSeen=new int[4];MzDragAimPositions=new Vector2[4];MzDragAimEligible=new bool[4];for(int i=0;i<4;i++){MzDragAimIds[i]=-1;MzDragAimSeen[i]=-1;}}
                float scale=Mathf.Clamp(height/720f,.75f,3),minimum=1.5f*scale,maximum=Math.Max(width,height)*.25f;
                MzDragAimDX=0;MzDragAimDY=0;MzDragAimMotion=0;
                for(int i=0;i<count;i++){
                    var touch=Input.GetTouch(i);int id=touch.fingerId;Vector2 point=touch.position;var phase=touch.phase;
                    if(id<0||!MzFinite(point.x)||!MzFinite(point.y)||point.x<0||point.x>width||point.y<0||point.y>height||(int)phase<0||(int)phase>4){MzDragAimClear();return false;}
                    int slot=-1;for(int j=0;j<4;j++)if(MzDragAimIds[j]==id){slot=j;break;}
                    if(slot>=0&&MzDragAimSeen[slot]==frame){MzDragAimClear();return false;}
                    if(phase==TouchPhase.Ended||phase==TouchPhase.Canceled){if(slot>=0){MzDragAimIds[slot]=-1;MzDragAimEligible[slot]=false;}continue;}
                    bool fresh=slot<0||phase==TouchPhase.Began||(slot>=0&&MzDragAimSeen[slot]<frame-1);
                    if(slot<0)for(int j=0;j<4;j++)if(MzDragAimIds[j]<0||MzDragAimSeen[j]<frame-1){slot=j;break;}
                    if(slot<0)continue;
                    if(fresh){
                        // The left joystick is not a camera drag. Eligibility is
                        // fixed at finger-down, so crossing UI cannot enable it.
                        float uiScale=MzScale>0?MzScale:1,uiX=point.x/uiScale,uiY=(height-point.y)/uiScale;
                        bool bubble=!MzUiHidden&&new Rect(MzBubbleX-4,MzBubbleY-4,96,96).Contains(new Vector2(uiX,uiY));
                        MzDragAimEligible[slot]=point.x>=width*.4f&&!bubble;
                    }else if(phase==TouchPhase.Moved&&MzDragAimEligible[slot]){
                        float dx=point.x-MzDragAimPositions[slot].x,dy=point.y-MzDragAimPositions[slot].y,distance=dx*dx+dy*dy;
                        if(MzFinite(distance)&&distance>=minimum*minimum&&distance<=maximum*maximum){MzDragAimMoving=true;MzDragAimDX=dx;MzDragAimDY=dy;MzDragAimMotion=Mathf.Sqrt(distance)/scale;}
                    }
                    MzDragAimIds[slot]=id;MzDragAimSeen[slot]=frame;MzDragAimPositions[slot]=point;
                }
                for(int i=0;i<4;i++)if(MzDragAimSeen[i]!=frame){MzDragAimIds[i]=-1;MzDragAimEligible[i]=false;}
                MzDragAimLift=0;MzDragAimSoftTarget=null;
                return MzDragAimMoving;
            }catch(Exception){MzDragAimClear();return false;}
        }
        public static Vector3 MzDragAimPoint(Player target)
        {
            var head=target.GetHeadTF();return head!=null&&MzPoint(head.position)?head.position:MzAimPoint;
        }
        public static void MzDragAimRotate(Player local,Vector3 direction)
        {
            float dt=Time.unscaledDeltaTime;if(!MzFinite(dt)||dt<=0)return;
            // Correct toward the real head, but do not pull against a deliberate
            // swipe away from it. Every frame starts from the native manual aim.
            float x=MzAimScreen.x-Screen.width*.5f,y=Screen.height*.5f-MzAimScreen.y;
            float distance=x*x+y*y,dot=x*MzDragAimDX+y*MzDragAimDY;
            if(distance>25&&dot<0)return;
            float speed=10+Mathf.Clamp(MzDragAimMotion,0,20)*.25f;
            MzSoftRotation(local,direction,Mathf.Clamp(dt*speed,.035f,.28f));
        }
    }
}
