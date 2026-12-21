using System;
using System.IO;
using UnityEngine;
using COW.GamePlay;
unsafe static partial class MizzeRuntimeTest
{
    static Touch UiFinger(int id,float x,float y,TouchPhase phase){float scale=Get<float>("MzScale");return Finger(id,x*scale,Screen.height-y*scale,phase);}
    static void UiTouchFrame(Touch[] touches,float elapsed=.016f){Input.Touches=touches;Time.Now+=elapsed;Frame(EventType.Repaint);}
    static void UiTouchTap(float x,float y,bool joystick=false){
        var held=Finger(91,35,45,TouchPhase.Stationary);
        UiTouchFrame(joystick?new[]{held,UiFinger(92,x,y,TouchPhase.Began)}:new[]{UiFinger(92,x,y,TouchPhase.Began)});
        UiTouchFrame(joystick?new[]{UiFinger(92,x,y,TouchPhase.Ended),held}:new[]{UiFinger(92,x,y,TouchPhase.Ended)});
    }
    static void NativeR1424Checks(string[] args)
    {
        int before=Checks;Player local,target;R11Setup(out local,out target);Set("MzChooseLanguage",false);Set("MzUiHidden",false);Set("MzOpen",false);Frame(EventType.Repaint);
        float bx=Get<float>("MzBubbleX")+35,by=Get<float>("MzBubbleY")+35;
        GUIUtility.hotControl=777;UiTouchTap(bx,by,true);Check(Get<bool>("MzOpen")&&GUIUtility.hotControl==777,"native badge tap opens while joystick held and foreign GUI control remains untouched");
        float px=Get<float>("MzPanelX"),py=Get<float>("MzPanelY");UiTouchTap(px+102,py+415,true);Check(Get<int>("MzTab")==1,"native touch changes tab with concurrent joystick input");
        bool sw=Get<bool[]>("MzSwitch")[0];UiTouchTap(px+43,py+415,true);UiTouchTap(px+40,py+94,true);Check(Get<bool[]>("MzSwitch")[0]!=sw,"native touch toggles ESP with stable finger IDs despite reordered indices");
        Check(GUIUtility.hotControl==777&&!Get<bool>("MzPointerCaptured"),"native touch leaves game hot-control and no stale capture after release");GUIUtility.hotControl=0;
        UiTouchFrame(new[]{UiFinger(92,px+35,py+25,TouchPhase.Began)});UiTouchFrame(new[]{UiFinger(92,px+75,py+55,TouchPhase.Moved)});UiTouchFrame(new[]{UiFinger(92,px+75,py+55,TouchPhase.Ended)});Check(Get<float>("MzPanelX")>px&&!Get<bool>("MzPointerCaptured"),"native header drag moves and releases menu");
        px=Get<float>("MzPanelX");py=Get<float>("MzPanelY");
        UiTouchFrame(new[]{UiFinger(92,px+102,py+415,TouchPhase.Began)});COW.GameFacade.Match=new HGLGCJPLLHH();UiTouchFrame(new[]{UiFinger(92,px+102,py+415,TouchPhase.Ended)});Check(!Get<bool>("MzPointerCaptured")&&!Get<bool>("MzTouchUiHeld"),"scene transition cancels an incomplete native press without a phantom action");
        for(int n=0;n<8;n++){
            COW.GameFacade.Match=n%2==0?null:new HGLGCJPLLHH();UiTouchFrame(new Touch[0]);UiTouchTap(px+102,py+415,true);Check(Get<int>("MzTab")==1&&!Get<bool>("MzGestureBlock"),"menu recovers across lobby/match transition "+n);
            UiTouchTap(px+43,py+415,true);Check(Get<int>("MzTab")==0,"tab remains interactive after transition "+n);
        }
        UiTouchFrame(new[]{UiFinger(92,px+102,py+415,TouchPhase.Began)});UiTouchFrame(new Touch[0]);Check(!Get<bool>("MzPointerCaptured"),"missing Ended event is recovered on next no-touch frame");UiTouchTap(px+102,py+415);Check(Get<int>("MzTab")==1,"fresh tap works after lost release");
        UiTouchFrame(new[]{UiFinger(94,px+102,py+415,TouchPhase.Began)});UiTouchFrame(new[]{UiFinger(95,px+43,py+415,TouchPhase.Began)});UiTouchFrame(new[]{UiFinger(95,px+43,py+415,TouchPhase.Ended)});Check(Get<int>("MzTab")==0,"new finger tap replaces a lost prior finger without requiring a no-touch frame");
        UiTouchFrame(new[]{UiFinger(92,px+43,py+415,TouchPhase.Began)});UiTouchFrame(new[]{UiFinger(92,px+43,py+415,TouchPhase.Stationary)},2);Check(!Get<bool>("MzPointerCaptured"),"app pause/resume clock gap clears held input");UiTouchTap(px+43,py+415);Check(Get<int>("MzTab")==0,"resume needs no game restart to change tab");
        Input.Touches=new Touch[0];Frame(EventType.MouseDown,px+102,py+415);int control=GUIUtility.hotControl;GUIUtility.IdOffset=100;Frame(EventType.MouseUp,px+102,py+415);Check(Get<int>("MzTab")==1&&GUIUtility.hotControl==0,"mouse release uses captured ID even after Unity control ID changes");GUIUtility.IdOffset=0;
        Frame(EventType.MouseDown,px+43,py+415);Time.Now+=2;Frame(EventType.Repaint);Check(!Get<bool>("MzPointerCaptured")&&GUIUtility.hotControl==0,"stale legacy mouse capture expires after inactivity");
        // Ordinary two-finger game controls must not poison three-finger recognition.
        UiTouchFrame(new[]{Finger(5,50,40,TouchPhase.Began),Finger(6,900,400,TouchPhase.Began)});UiTouchFrame(new[]{Finger(5,70,40,TouchPhase.Moved),Finger(6,950,450,TouchPhase.Moved)},.4f);Check(!Get<bool>("MzGestureBlock"),"failed two-finger chord never blocks menu indefinitely");UiTouchTap(px+43,py+415,true);Check(Get<int>("MzTab")==0,"menu remains usable while ordinary multi-touch continues");
        UiTouchFrame(new Touch[0]);bool hidden=Get<bool>("MzUiHidden");GestureTap();Check(Get<bool>("MzUiHidden")!=hidden,"one three-finger tap hides UI");GestureRest(.9f);GestureTap();Check(Get<bool>("MzUiHidden")==hidden,"same gesture still shows UI");
        // Physics state has precedence over stale boarding/animation flags.
        COW.GameFacade.Match=new HGLGCJPLLHH();COW.GameFacade.Local=local;COW.GameFacade.BattleRoyale=true;local.Attributes=new PlayerAttributes(local);local.OnBoard=true;local.Parachuting=false;local.SkyDiving=false;local.SkySurfing=false;local.PhysXOverride=2;
        Set("MzParachuteEnabled",true);Set("MzParachuteScale",2f);ChuteFrame();Check(Get<int>("MzParachuteState")==4&&local.Attributes.GetParachutingMaxVSpeed()==10,"real parachuting state bypasses stale onboard flag and applies descent cap");
        local.PhysXOverride=4;ChuteFrame();Check(Get<int>("MzParachuteState")==3&&local.Attributes.GetSkyDivingMaxHSpeed()==40,"real skydiving state works when all legacy flight booleans are false");
        local.PhysXOverride=0;local.Parachuting=true;ChuteFrame();Check(local.Attributes.GetSkyDivingMaxHSpeed()==20&&local.Attributes.GetParachutingMaxVSpeed()==5,"authoritative walking state releases caps despite stale parachute boolean");
        local.PhysXOverride=3;ChuteFrame();Check(Get<int>("MzParachuteState")==10,"aircraft status is specific rather than generic waiting");COW.GameFacade.BattleRoyale=false;ChuteFrame();Check(Get<int>("MzParachuteState")==8,"unsupported mode has its own diagnostic");Set("MzParachuteEnabled",false);ChuteFrame();
        // Soft Drag follows the current native aim, targets the full head without retaining a hard lock.
        local.PhysXOverride=0;local.OnBoard=false;local.Parachuting=false;COW.GameFacade.Match.Players.Add(target);Set("MzOpen",false);Run("MzSelectAim",4);local.Firing=true;local.LastRotation=Quaternion.LookRotation(new Vector3(0,0,1));
        DragAimFrame(new[]{Finger(11,900,300,TouchPhase.Began)});DragAimFrame(new[]{Finger(11,900,306,TouchPhase.Moved)});var initial=Get<Vector3>("MzAimPoint");var rotation=local.LastRotation.Direction;
        Check(Vector3.Distance(initial,target.Head.position)<.00001f,"soft Drag uses the real head point from the first swipe");Check(Vector3.Distance(rotation,Vector3.Normalize(initial-Camera.main.transform.position))>.001f,"first drag applies only a fraction of angular correction");
        float y=306;for(int n=0;n<12;n++){y+=9;DragAimFrame(new[]{Finger(11,900,y,TouchPhase.Moved)});}Check(Vector3.Distance(Get<Vector3>("MzAimPoint"),target.Head.position)<.00001f&&Vector3.Distance(local.LastRotation.Direction,Vector3.Normalize(initial-Camera.main.transform.position))<Vector3.Distance(rotation,Vector3.Normalize(initial-Camera.main.transform.position)),"continued upward drag softly converges to the full head");
        int aimCalls=local.AimCalls;DragAimFrame(new[]{Finger(11,900,y,TouchPhase.Stationary)});Check(local.AimCalls==aimCalls&&Get<float>("MzDragAimLift")==0,"stationary touch immediately releases soft aim and lift progress");
        DragAimFrame(new[]{Finger(11,900,y,TouchPhase.Ended)});Check(local.AimCalls==aimCalls,"release never retains a hard head lock");Run("MzSelectAim",1);Time.Frame++;Run("MzRunAim");Check(Vector3.Distance(local.LastRotation.Direction,Vector3.Normalize(target.Head.position-Camera.main.transform.position))<.0001f,"ordinary Head mode keeps its original direct behavior");
        File.WriteAllText(Path.Combine(Path.GetDirectoryName(args[0]),"native-r1424-checks.json"),new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(new{checks=Checks-before,actualVm=true,nativeTouchRecovery=true,physicsStateRouting=true,softFullHeadDrag=true,deviceVerified=false}));
        Console.WriteLine("PASS: R14.24 "+(Checks-before)+" checks; scene/resume/native touch,gesture recovery,physics parachute routing,and soft full-head Drag.");
    }
}

