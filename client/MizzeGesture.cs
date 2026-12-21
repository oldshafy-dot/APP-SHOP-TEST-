using System;
using UnityEngine;
namespace COW.GamePlay
{
    public partial class SceneEditBoxSelectTool
    {
        public static bool MzUiHidden,MzGestureInitialized,MzGestureBlock,MzChordReady;
        public static int MzGestureFrame,MzChordCount,MzChordEnded,MzGestureTapCount;
        public static int[] MzChordIds;
        public static Vector2[] MzChordPositions;
        public static float MzChordStarted,MzGestureClock,MzGestureTapDeadline;
        public const int MzGestureFingers=4;
        public static void MzGestureCancel()
        {
            if(MzChordReady||MzChordCount==MzGestureFingers)MzGestureBlock=true;
            MzChordReady=false;MzChordCount=0;MzChordEnded=0;MzGestureTapCount=0;MzGestureTapDeadline=0;
        }
        public static void MzToggleVisibility()
        {
            if(!MzAuthorized()){MzUiHidden=false;return;}MzUiHidden=!MzUiHidden;if(!MzUiHidden){MzOpen=true;MzOpenAnim=1;}MzReleasePointer();MzTouchUiHeld=false;
        }
        public static void MzGestureComplete(float now,float scale)
        {
            // Four fingers must complete two short taps before the UI changes.
            // The first tap is intentionally inert, so ordinary gameplay contacts
            // cannot hide the panel by themselves.
            MzGestureBlock=true;MzChordReady=false;MzChordCount=0;MzChordEnded=0;
            if(MzGestureTapCount==1&&now<=MzGestureTapDeadline){MzGestureTapCount=0;MzGestureTapDeadline=0;MzToggleVisibility();return;}
            MzGestureTapCount=1;MzGestureTapDeadline=now+.45f;
        }
        public static void MzGesturePoll()
        {
            if(!MzAuthorized()){MzUiHidden=false;MzGestureCancel();return;}int frame=Time.frameCount;if(MzGestureInitialized&&MzGestureFrame==frame)return;MzGestureInitialized=true;MzGestureFrame=frame;
            try{
                float now=Time.realtimeSinceStartup;int count=Input.touchCount;
                if(!MzFinite(now)||now<0||now<MzGestureClock){MzGestureCancel();MzGestureClock=now;return;}MzGestureClock=now;
                if(MzGestureTapCount>0&&now>MzGestureTapDeadline){MzGestureTapCount=0;MzGestureTapDeadline=0;}
                if(count==0){
                    if(MzChordReady&&now-MzChordStarted<=.6f)MzGestureComplete(now,Mathf.Clamp(Screen.height/720f,.75f,3));
                    else if(MzChordReady||MzChordCount>0&&!MzGestureBlock)MzGestureCancel();
                    MzGestureBlock=false;MzChordCount=0;MzChordEnded=0;MzChordReady=false;return;
                }
                if(count<0||count>MzGestureFingers){MzGestureCancel();MzGestureBlock=true;return;}
                if(MzGestureBlock){
                    // A rejected chord must not wait for the joystick to lift.
                    bool restart=count<MzGestureFingers;
                    if(count==MzGestureFingers){
                        restart=true;for(int i=0;i<count;i++){var phase=Input.GetTouch(i).phase;if(phase!=TouchPhase.Began&&!(MzChordEnded==15&&(phase==TouchPhase.Moved||phase==TouchPhase.Stationary)))restart=false;}
                    }
                    if(!restart)return;
                    MzGestureBlock=false;MzChordCount=0;MzChordEnded=0;MzChordReady=false;
                }
                // iOS can reuse the four finger IDs and omit every release snapshot.
                // A fresh Began set after a ready chord proves a second contact.
                if(MzChordReady&&count==MzGestureFingers&&now-MzChordStarted>=.06f){
                    bool fresh=true;for(int i=0;i<MzGestureFingers;i++)if(Input.GetTouch(i).phase!=TouchPhase.Began)fresh=false;
                    if(fresh){bool first=MzGestureTapCount==0;MzGestureComplete(now,Mathf.Clamp(Screen.height/720f,.75f,3));if(first)MzGestureComplete(now,Mathf.Clamp(Screen.height/720f,.75f,3));return;}
                }
                if(MzChordIds==null){MzChordIds=new int[MzGestureFingers];MzChordPositions=new Vector2[MzGestureFingers];}
                float scale=Mathf.Clamp(Screen.height/720f,.75f,3),travel=48*scale;int seen=0,active=0;bool firstObserved=MzChordCount==0&&count==MzGestureFingers;
                for(int i=0;i<count;i++){
                    var touch=Input.GetTouch(i);int id=touch.fingerId;var position=touch.position;var phase=touch.phase;
                    if(id<0||!MzFinite(position.x)||!MzFinite(position.y)||phase==TouchPhase.Canceled||(int)phase<0||(int)phase>4){MzGestureCancel();return;}
                    int slot=-1;for(int j=0;j<MzChordCount;j++)if(MzChordIds[j]==id){slot=j;break;}
                    if(slot<0){
                        if((phase!=TouchPhase.Began&&!firstObserved)||phase==TouchPhase.Ended||MzChordCount>=MzGestureFingers||MzChordEnded!=0){MzGestureCancel();return;}
                        if(MzChordCount==0)MzChordStarted=now;
                        else if(now-MzChordStarted>.25f){MzGestureCancel();return;}
                        slot=MzChordCount++;MzChordIds[slot]=id;MzChordPositions[slot]=position;
                    }
                    int bit=1<<slot;if((seen&bit)!=0||((MzChordEnded&bit)!=0&&phase!=TouchPhase.Ended)){MzGestureCancel();return;}seen|=bit;
                    float dx=position.x-MzChordPositions[slot].x,dy=position.y-MzChordPositions[slot].y;
                    if(dx*dx+dy*dy>travel*travel||now-MzChordStarted>.6f){MzGestureCancel();return;}
                    if(phase==TouchPhase.Ended)MzChordEnded|=bit;else active++;
                }
                if(MzChordCount==MzGestureFingers)MzReleasePointer();
                int all=(1<<MzChordCount)-1;
                if((seen|MzChordEnded)!=all){if(MzChordReady)MzChordEnded|=all&~seen;else{MzGestureCancel();return;}}
                if(MzChordCount==MzGestureFingers&&active==MzGestureFingers&&MzChordEnded==0)MzChordReady=true;
                if(MzChordReady&&MzChordEnded==15){MzGestureComplete(now,scale);return;}
                else if(!MzChordReady&&MzChordEnded!=0)MzGestureCancel();
            }catch(Exception){MzGestureCancel();}
        }
    }
}
