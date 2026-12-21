using System;
using System.IO;
using System.Linq;
using UnityEngine;
using COW.GamePlay;
unsafe static partial class MizzeRuntimeTest
{
    static void ObservedChord(float elapsed=.04f){UiTouchFrame(Fingers(TouchPhase.Stationary),elapsed);UiTouchFrame(new Touch[0],.04f);}
    static void NativeR1428Checks(string[] args)
    {
        int before=Checks;Player local,target;R11Setup(out local,out target);Set("MzChooseLanguage",false);Set("MzUiHidden",false);Set("MzOpen",true);Frame(EventType.Repaint);
        COW.GameFacade.BattleRoyale=true;local.Attributes=new PlayerAttributes(local);local.Attributes.ChuteBase=-8;
        COW.GameFacade.SurfVertical=-12;COW.GameFacade.DiveVertical=-15;COW.GameFacade.ChuteVertical=-8;
        local.transform.position=new Vector3(12,5000,19);local.PhysXOverride=4;local.SkySurfing=true;
        Set("MzParachuteEnabled",true);Set("MzParachuteScale",20f);FlashFrame();
        if(args.Contains("--expect-signed-air-failure")){
            Check(Get<int>("MzAirState")==2&&local.get_CharacterController().Moves==0,"old bytes reject real native negative downward speed and do not move");
            Set("MzParachuteEnabled",false);Run("MzUiInputReset");ObservedChord();ObservedChord();Check(!Get<bool>("MzUiHidden"),"old bytes miss three-finger double tap if the first observed phases are Stationary and Ended is skipped");
            Console.WriteLine("PASS: negative control reproduces native signed-speed rejection and missed-snapshot hide gesture in R14.27.");return;
        }
        Check(Get<int>("MzAirState")==5&&Get<float>("MzAirMoved")>4.5f,"signed -12 surfing cap produces observed downward displacement at 20x");
        Check(local.Attributes.GetSkySurfingMaxHSpeed()==200&&Get<float>("MzAirTargetSpeed")==300,"horizontal cap stays positive while negative vertical cap becomes a speed magnitude");
        local.SkySurfing=false;FlashFrame();Check(Get<int>("MzAirState")==5&&Get<float>("MzAirMoved")>4.5f,"signed -15 diving cap also moves downward");
        local.PhysXOverride=2;FlashFrame();Check(Get<int>("MzParachuteState")==4&&local.Attributes.GetParachutingMaxVSpeed()==-160,"opened canopy preserves native negative sign when multiplying its cap");
        Check(Get<int>("MzAirState")==5&&Get<float>("MzAirMoved")>2.2f&&Get<float>("MzAirTargetSpeed")==300,"canopy supplements negative native speed toward the Flash target");
        for(int n=0;n<20;n++)FlashFrame();Check(local.Attributes.GetParachutingMaxVSpeed()==-160,"signed canopy multiplier never compounds across ticks");
        Set("MzParachuteEnabled",false);FlashFrame();Check(local.Attributes.GetParachutingMaxVSpeed()==-8,"OFF restores original signed canopy cap");
        Set("MzParachuteEnabled",true);FlashFrame();local.Attributes.ExtraParachutingMaxVSpeed=-2;FlashFrame();Check(local.Attributes.GetParachutingMaxVSpeed()==-200,"native negative bonus is acquired as a new baseline");
        Set("MzParachuteEnabled",false);FlashFrame();Check(local.Attributes.ExtraParachutingMaxVSpeed==-2,"native signed bonus survives release");
        local.Attributes.ExtraParachutingMaxVSpeed=0;local.Attributes.ChuteBase=0;Set("MzParachuteEnabled",true);FlashFrame();Check(Get<int>("MzParachuteState")==6,"zero native vertical cap remains invalid");
        local.Attributes.ChuteBase=-8;COW.GameFacade.ChuteVertical=float.NaN;FlashFrame();Check(Get<int>("MzAirState")==2,"NaN cap remains rejected after signed-speed fix");COW.GameFacade.ChuteVertical=-8;
        var cc=local.get_CharacterController();cc.FailMove=true;FlashFrame();Set("MzTab",1);Set("MzTabAnim",1f);Get<float[]>("MzScroll")[1]=466;Get<float[]>("MzScrollTarget")[1]=466;Frame(EventType.Repaint);Check(GUI.Calls.Any(d=>d.Text!=null&&d.Text.Contains("Game chưa cho dịch chuyển rơi")),"native Move failure has a specific diagnostic rather than generic retry");cc.FailMove=false;
        Set("MzParachuteEnabled",false);FlashFrame();Run("MzUiInputReset");Input.Touches=new Touch[0];Frame(EventType.Repaint);
        bool open=Get<bool>("MzOpen");ObservedChord();
        Check(Get<bool>("MzUiHidden")&&Get<bool>("MzOpen")==open,"one three-finger tap hides through full OnGUI even when Began and Ended are missing");
        Frame(EventType.Repaint);Check(!BadgeVisible(),"hidden badge is absent from repaint");
        UiTouchFrame(new Touch[0],.9f);ObservedChord();Check(!Get<bool>("MzUiHidden")&&Get<bool>("MzOpen")==open,"one more tap restores through full OnGUI");
        UiTouchFrame(Fingers(TouchPhase.Began));UiTouchFrame(new[]{Finger(7,500,300,TouchPhase.Stationary),Finger(13,600,300,TouchPhase.Stationary)});UiTouchFrame(new[]{Finger(13,600,300,TouchPhase.Stationary)});UiTouchFrame(new Touch[0]);
        Check(Get<bool>("MzUiHidden"),"staggered missing release snapshots still complete exactly one tap");
        ObservedChord();Check(!Get<bool>("MzUiHidden"),"recovery works after staggered releases");
        UiTouchFrame(Fingers(TouchPhase.Began));UiTouchFrame(Fingers(TouchPhase.Stationary),.4f);UiTouchFrame(Fingers(TouchPhase.Ended));UiTouchFrame(new Touch[0]);Check(Get<bool>("MzUiHidden"),"a human 0.4-second tap is accepted");ObservedChord();
        UiTouchFrame(Fingers(TouchPhase.Stationary));UiTouchFrame(Fingers(TouchPhase.Moved,90));UiTouchFrame(new Touch[0]);Check(!Get<bool>("MzUiHidden"),"large three-finger swipe does not hide the menu");
        UiTouchFrame(Fingers(TouchPhase.Stationary));UiTouchFrame(Fingers(TouchPhase.Canceled));UiTouchFrame(new Touch[0]);Check(!Get<bool>("MzUiHidden"),"cancelled snapshot does not hide the menu");
        UiTouchFrame(Fingers(TouchPhase.Stationary));UiTouchFrame(new Touch[0],.7f);Check(!Get<bool>("MzUiHidden"),"long hold remains excluded");
        UiTouchFrame(Fingers(TouchPhase.Began));UiTouchFrame(Fingers(TouchPhase.Ended));Check(Get<bool>("MzUiHidden"),"Ended frame completes the tap without waiting for a zero-touch snapshot");
        for(int i=0;i<4;i++)UiTouchFrame(Fingers(TouchPhase.Ended));Check(Get<bool>("MzUiHidden"),"repeated Ended snapshots cannot toggle twice");
        UiTouchFrame(Fingers(TouchPhase.Began));UiTouchFrame(Fingers(TouchPhase.Ended));Check(!Get<bool>("MzUiHidden"),"reused finger IDs and no empty frame still permit the next tap");UiTouchFrame(new Touch[0]);
        Set("MzOpen",false);Set("MzOpenAnim",0f);ObservedChord();Check(Get<bool>("MzUiHidden"),"gesture also hides a closed menu's badge");ObservedChord();Check(!Get<bool>("MzUiHidden")&&!Get<bool>("MzOpen"),"restoring a hidden badge preserves the closed panel state");
        COW.GameFacade.SurfVertical=40;COW.GameFacade.DiveVertical=50;COW.GameFacade.ChuteVertical=5;
        File.WriteAllText(Path.Combine(Path.GetDirectoryName(args[0]),"native-r1428-checks.json"),new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(new{checks=Checks-before,actualVm=true,nativeSignedDefaults=new[]{-12,-15,-8},signedCanopyRestore=true,observedThreeFingerSingleTap=true,missingEndedSnapshots=true,fullOnGuiPath=true,deviceVerified=false}));
        Console.WriteLine("PASS: R14.28 "+(Checks-before)+" signed-air/gesture checks; native negative caps,canopy sign/restore,missed Began/Ended,staggered releases,hide/show,single tap and invalid gestures.");
    }
}
