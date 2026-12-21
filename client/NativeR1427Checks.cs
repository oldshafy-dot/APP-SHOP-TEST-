using System;
using System.IO;
using System.Linq;
using UnityEngine;
using COW.GamePlay;
unsafe static partial class MizzeRuntimeTest
{
    static void NativeR1427Checks(string[] args)
    {
        int before=Checks;Player local,target;R11Setup(out local,out target);Set("MzChooseLanguage",false);Set("MzUiHidden",false);Set("MzOpen",true);Frame(EventType.Repaint);
        float px=Get<float>("MzPanelX"),py=Get<float>("MzPanelY"),bx=Get<float>("MzBubbleX")+35,by=Get<float>("MzBubbleY")+35;
        // Three fingers time out, but the joystick finger never leaves screen.
        UiTouchFrame(new[]{Finger(11,30,40,TouchPhase.Began),Finger(12,700,500,TouchPhase.Began),Finger(13,900,500,TouchPhase.Began)});
        UiTouchFrame(new[]{Finger(11,30,40,TouchPhase.Stationary),Finger(12,700,500,TouchPhase.Stationary),Finger(13,900,500,TouchPhase.Stationary)},.7f);
        UiTouchFrame(new[]{Finger(11,30,40,TouchPhase.Stationary)});Click(px+349,py+34);
        if(args.Contains("--expect-input-freeze")){
            Check(Get<bool>("MzOpen")&&Get<bool>("MzGestureBlock"),"old bytes reproduce frozen X after rejected three-finger chord while joystick remains held");
            Run("MzUiInputReset");Input.Touches=new[]{UiFinger(88,px+349,py+34,TouchPhase.Began)};Frame(EventType.MouseDown,px+349,py+34);
            UiTouchFrame(new[]{UiFinger(88,px+349,py+34,TouchPhase.Ended)});
            Check(Get<bool>("MzOpen")&&Get<bool>("MzGuiInputActive"),"old bytes reproduce lost IMGUI Up blocking native physical release");
            Console.WriteLine("PASS: negative control reproduces both stuck gesture gate and lost real-release starvation in R14.26.");return;
        }
        Check(!Get<bool>("MzOpen"),"X recovers from failed chord without releasing joystick");
        UiTouchTap(bx,by,true);Check(Get<bool>("MzOpen"),"native badge stays responsive after failed chord");
        // Down arrives as real IMGUI; only native Ended arrives afterwards.
        Input.Touches=new[]{UiFinger(88,px+349,py+34,TouchPhase.Began)};Frame(EventType.MouseDown,px+349,py+34);
        UiTouchFrame(new[]{UiFinger(88,px+349,py+34,TouchPhase.Ended)});
        Check(!Get<bool>("MzOpen")&&!Get<bool>("MzPointerCaptured")&&!Get<bool>("MzGuiInputActive"),"native physical release completes real X press immediately when IMGUI Up is missing");
        Frame(EventType.MouseUp,px+349,py+34);Check(!Get<bool>("MzOpen"),"late real Up cannot activate a completed physical press twice");
        UiTouchTap(bx,by);px=Get<float>("MzPanelX");py=Get<float>("MzPanelY");Click(px+43,py+415);
        bool original=Get<bool[]>("MzSwitch")[0];
        Input.Touches=new[]{UiFinger(89,px+40,py+94,TouchPhase.Began)};Frame(EventType.MouseDown,px+40,py+94);
        UiTouchFrame(new[]{UiFinger(89,px+40,py+94,TouchPhase.Ended)});Frame(EventType.MouseUp,px+40,py+94);
        Check(Get<bool[]>("MzSwitch")[0]!=original,"mixed source physical button toggles once");
        Input.Touches=new[]{UiFinger(90,px+30,py+25,TouchPhase.Began)};Frame(EventType.MouseDown,px+30,py+25);
        UiTouchFrame(new[]{UiFinger(90,px+75,py+55,TouchPhase.Moved)});UiTouchFrame(new[]{UiFinger(90,px+75,py+55,TouchPhase.Ended)});
        Check(Get<float>("MzPanelX")>px+40&&!Get<bool>("MzPointerCaptured"),"native motion and Ended continue a real header drag");px=Get<float>("MzPanelX");py=Get<float>("MzPanelY");
        // No physical match for a stale legacy mouse press: fresh Began wins.
        Input.Touches=new Touch[0];Frame(EventType.MouseDown,px+30,py+25);UiTouchTap(px+349,py+34,true);
        Check(!Get<bool>("MzOpen"),"new native tap replaces orphaned real capture without waiting 1.5 seconds");
        UiTouchTap(bx,by);Input.Touches=new[]{UiFinger(93,px+349,py+34,TouchPhase.Began)};Frame(EventType.MouseDown,px+349,py+34);
        UiTouchFrame(new[]{Finger(91,30,40,TouchPhase.Stationary)});
        Check(Get<bool>("MzOpen")&&!Get<bool>("MzPointerCaptured"),"disappeared real-owner finger cancels without a phantom click");UiTouchTap(px+349,py+34,true);Check(!Get<bool>("MzOpen"),"next real tap works while joystick stays held");
        UiTouchTap(bx,by);Input.Touches=new[]{UiFinger(94,px+349,py+34,TouchPhase.Began)};Frame(EventType.MouseDown,px+349,py+34);
        UiTouchFrame(new[]{UiFinger(94,px+349,py+34,TouchPhase.Canceled)});Check(Get<bool>("MzOpen")&&!Get<bool>("MzPointerCaptured"),"canceled physical owner releases capture without X action");
        // Ordinary gameplay can have joystick, fire, aim and UI touches together.
        var held=new[]{Finger(1,30,40,TouchPhase.Stationary),Finger(2,900,400,TouchPhase.Stationary),Finger(3,1000,300,TouchPhase.Stationary)};
        UiTouchFrame(held.Concat(new[]{UiFinger(95,px+349,py+34,TouchPhase.Began)}).ToArray());
        UiTouchFrame(held.Concat(new[]{UiFinger(95,px+349,py+34,TouchPhase.Ended)}).ToArray());
        Check(!Get<bool>("MzOpen"),"four-finger gameplay does not block native X");
        // Repeated scene/local changes, with no all-fingers-up frame.
        for(int n=0;n<12;n++){
            COW.GameFacade.Match=n%3==0?null:new HGLGCJPLLHH();COW.GameFacade.Local=n%3==0?null:Enemy();UiTouchFrame(new[]{Finger(91,30,40,TouchPhase.Stationary)});
            UiTouchTap(bx,by,true);Check(Get<bool>("MzOpen"),"native open after scene/local change "+n);
            float x=Get<float>("MzPanelX"),y=Get<float>("MzPanelY");
            UiTouchFrame(new[]{Finger(91,30,40,TouchPhase.Stationary),UiFinger(96,x+25,y+25,TouchPhase.Began)});
            UiTouchFrame(new[]{UiFinger(96,x+35,y+28,TouchPhase.Moved),Finger(91,30,40,TouchPhase.Stationary)});
            UiTouchFrame(new[]{Finger(91,30,40,TouchPhase.Stationary),UiFinger(96,x+35,y+28,TouchPhase.Ended)});
            Check(Get<float>("MzPanelX")>x&&!Get<bool>("MzPointerCaptured"),"header drag releases after scene/local change "+n);
            UiTouchTap(Get<float>("MzPanelX")+349,Get<float>("MzPanelY")+34,true);Check(!Get<bool>("MzOpen"),"native X after scene/local change "+n);
        }
        COW.GameFacade.Match=new HGLGCJPLLHH();COW.GameFacade.Local=local;UiTouchFrame(new Touch[0]);UiTouchTap(bx,by);px=Get<float>("MzPanelX");py=Get<float>("MzPanelY");
        COW.GameFacade.FailInputContext=true;Input.Touches=new[]{Finger(91,30,40,TouchPhase.Stationary)};
        Click(px+349,py+34);Check(!Get<bool>("MzOpen"),"loading singleton exceptions cannot cancel every real press");Click(bx,by);Check(Get<bool>("MzOpen"),"badge works throughout repeated singleton failures");COW.GameFacade.FailInputContext=false;
        UiTouchFrame(new Touch[0]);Input.Touches=new[]{UiFinger(97,px+349,py+34,TouchPhase.Began)};Frame(EventType.MouseDown,px+349,py+34);
        Event.RejectPaintRewrite=true;UiTouchFrame(new[]{UiFinger(97,px+349,py+34,TouchPhase.Ended)});Frame(EventType.MouseUp,px+349,py+34);Event.RejectPaintRewrite=false;
        Check(!Get<bool>("MzOpen"),"native synthesis failure preserves real Up fallback");
        UiTouchTap(bx,by);Input.Fail=true;Click(px+349,py+34);Check(!Get<bool>("MzOpen"),"native API failure preserves real input");Input.Fail=false;
        File.WriteAllText(Path.Combine(Path.GetDirectoryName(args[0]),"native-r1427-checks.json"),new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(new{checks=Checks-before,actualVm=true,gestureNoJoystickDeadlock=true,physicalReleaseBridgesRealInput=true,orphanCaptureRecovery=true,multiTouch=true,sceneCycles=12,contextErrorsIsolated=true,deviceVerified=false}));
        Console.WriteLine("PASS: R14.27 "+(Checks-before)+" input-stability checks; rejected chords,held joystick,missing GUI release,mixed-source drag,multi-touch,scene/local swaps and loading failures.");
    }
}
