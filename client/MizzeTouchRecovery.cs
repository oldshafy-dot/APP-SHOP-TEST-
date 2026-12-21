using System;
using UnityEngine;
namespace COW.GamePlay
{
    public partial class SceneEditBoxSelectTool
    {
        public static bool MzInputContextReady,MzTouchUiHeld,MzTouchUiSampled;
        public static bool MzGuiInputActive,MzGuiInputSeen;
        public static int MzGuiInputFrame;
        public static bool MzGuiFingerTracked;
        public static int MzGuiFingerId;
        public static int MzTouchUiId,MzTouchUiFrame,MzInputWidth,MzInputHeight;
        public static float MzInputClock,MzPointerLastAt;
        public static HGLGCJPLLHH MzInputMatch;
        public static Player MzInputLocal;
        public static void MzUiInputReset()
        {
            MzReleasePointer();MzTouchUiHeld=false;MzTouchUiSampled=false;MzGuiInputSeen=false;MzGestureCancel();MzGestureBlock=false;MzGestureInitialized=false;MzDragAimClear();
        }
        public static void MzInputLifecycle()
        {
            try{
                // The locked/lobby UI must not depend on gameplay singletons
                // being ready. R14.23 did not query them before drawing its badge.
                float now=Time.realtimeSinceStartup;bool known=false;HGLGCJPLLHH match=null;Player local=null;
                try{match=MzAuthorized()?COW.GameFacade.CurrentMatch():null;local=match!=null?COW.GameFacade.GetLocalPlayerOrObServer():null;known=true;}catch(Exception){}
                if(MzInputContextReady&&((known&&(!System.Object.ReferenceEquals(match,MzInputMatch)||local!=MzInputLocal))||!MzFinite(now)||now<MzInputClock||now-MzInputClock>1f||Screen.width!=MzInputWidth||Screen.height!=MzInputHeight))MzUiInputReset();
                if(known){MzInputContextReady=true;MzInputMatch=match;MzInputLocal=local;}MzInputClock=now;MzInputWidth=Screen.width;MzInputHeight=Screen.height;
                if(MzPointerCaptured&&!MzPointerUsesTouch&&now-MzPointerLastAt>1.5f)MzReleasePointer();
            }catch(Exception){MzUiInputReset();}
        }
        public static bool MzTouchUiInside(Vector2 p){if(!MzAuthorized())return false;bool live=true;return MzQuickHit(0,p)||MzQuickHit(1,p)||(live&&new Rect(MzBubbleX-4,MzBubbleY-4,96,96).Contains(p))||(MzOpen&&new Rect(MzPanelX,MzPanelY,live?840:382,live?440:300).Contains(p));}
        public static void MzGuiTrackFinger()
        {
            MzGuiFingerTracked=false;MzGuiFingerId=-1;
            try{
                int count=Input.touchCount;if(count<1||count>10)return;float nearest=32*32;
                for(int i=0;i<count;i++){
                    var touch=Input.GetTouch(i);var raw=touch.position;if(touch.fingerId<0||touch.phase==TouchPhase.Ended||touch.phase==TouchPhase.Canceled||!MzFinite(raw.x)||!MzFinite(raw.y))continue;
                    float dx=raw.x/MzScaleX-MzPointer.x,dy=(Screen.height-raw.y)/MzScaleY-MzPointer.y,distance=dx*dx+dy*dy;
                    if(distance<=nearest){nearest=distance;MzGuiFingerTracked=true;MzGuiFingerId=touch.fingerId;}
                }
            }catch(Exception){}
        }
        public static bool MzDispatchUiTouch(Vector2 pointer,EventType type,bool realGesture)
        {
            var e=Event.current;if(e==null)return false;var oldType=e.type;var oldPointer=MzPointer;bool oldPaint=MzUiPaint,dispatched=false;MzNativeTouchDispatch=!realGesture;MzUiPaint=false;MzPointer=pointer;
            try{
                e.type=type;if(MzBeginPointer(type)){dispatched=true;if(realGesture){MzGuiInputSeen=true;MzGuiInputFrame=Time.frameCount;}MzQuickDrag();MzDrag();if(MzOpen&&!MzUiHidden)MzPanel();}
                return dispatched;
            }finally{
                if(type==EventType.MouseUp&&dispatched){MzTouchUiHeld=false;MzReleasePointer();MzSettingsSave();}
                MzNativeTouchDispatch=false;MzUiPaint=oldPaint;MzPointer=oldPointer;e.type=oldType;
            }
        }
        public static void MzTouchUiPoll()
        {
            int frame=Time.frameCount;if(MzTouchUiSampled&&MzTouchUiFrame==frame)return;MzTouchUiSampled=true;MzTouchUiFrame=frame;
            if(MzUiHidden||MzChordReady){if(MzTouchUiHeld){MzTouchUiHeld=false;MzReleasePointer();}return;}
            try{
                int count=Input.touchCount;
                // A real Down does not guarantee Unity will deliver its Up.
                // Follow the same physical finger without issuing another Down.
                if(MzGuiInputActive&&MzPointerCaptured&&MzGuiFingerTracked){
                    bool alive=false;
                    if(count>=0&&count<=10)for(int i=0;i<count;i++){
                        var held=Input.GetTouch(i);if(held.fingerId!=MzGuiFingerId)continue;var raw=held.position;
                        if(held.phase==TouchPhase.Canceled||!MzFinite(raw.x)||!MzFinite(raw.y))break;
                        alive=true;MzPointerLastAt=Time.realtimeSinceStartup;
                        if(held.phase==TouchPhase.Ended||(held.phase==TouchPhase.Moved&&(!MzGuiInputSeen||MzGuiInputFrame!=frame))){
                            var p=new Vector2(raw.x/MzScaleX,(Screen.height-raw.y)/MzScaleY);
                            try{MzDispatchUiTouch(p,held.phase==TouchPhase.Ended?EventType.MouseUp:EventType.MouseDrag,true);}catch(Exception){}
                        }
                        break;
                    }
                    if(alive)return;
                    MzReleasePointer();MzGuiInputSeen=false;
                }
                if(MzGuiInputSeen&&MzGuiInputFrame==frame)return;
                // Failed chord recognition must never reserve ordinary game fingers.
                if(count<=0||count>10){if(MzTouchUiHeld){MzTouchUiHeld=false;MzReleasePointer();}return;}
                bool found=false;var touch=new Touch();Vector2 pointer=new Vector2();
                for(int i=0;i<count;i++){
                    var candidate=Input.GetTouch(i);Vector2 raw=candidate.position;
                    if(!MzFinite(raw.x)||!MzFinite(raw.y)||candidate.fingerId<0)continue;
                    Vector2 p=new Vector2(raw.x/MzScaleX,(Screen.height-raw.y)/MzScaleY);
                    if(MzTouchUiHeld?candidate.fingerId==MzTouchUiId:candidate.phase==TouchPhase.Began&&MzTouchUiInside(p)){
                        touch=candidate;pointer=p;found=true;break;
                    }
                }
                if(!found&&MzTouchUiHeld){
                    MzTouchUiHeld=false;MzReleasePointer();
                    // A lost Ended and a fresh tap can share the next frame.
                    // Accept the new Began rather than discarding its first tap.
                    for(int i=0;i<count;i++){
                        var candidate=Input.GetTouch(i);var raw=candidate.position;
                        if(candidate.phase!=TouchPhase.Began||candidate.fingerId<0||!MzFinite(raw.x)||!MzFinite(raw.y))continue;
                        var p=new Vector2(raw.x/MzScaleX,(Screen.height-raw.y)/MzScaleY);if(!MzTouchUiInside(p))continue;
                        touch=candidate;pointer=p;found=true;break;
                    }
                }
                if(!found)return;
                if(touch.phase==TouchPhase.Canceled){MzTouchUiHeld=false;MzReleasePointer();return;}
                if(!MzTouchUiHeld){MzTouchUiId=touch.fingerId;MzTouchUiHeld=true;}
                if(touch.phase==TouchPhase.Stationary)return;
                var type=touch.phase==TouchPhase.Began?EventType.MouseDown:touch.phase==TouchPhase.Ended?EventType.MouseUp:EventType.MouseDrag;
                MzDispatchUiTouch(pointer,type,false);
            }catch(Exception){MzNativeTouchDispatch=false;if(!MzGuiInputActive){MzTouchUiHeld=false;MzReleasePointer();}}
        }
    }
}
