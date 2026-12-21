using System;
using System.IO;
using System.Linq;
using UnityEngine;
using COW.GamePlay;
unsafe static partial class MizzeRuntimeTest
{
    static void SameUnityFrame(EventType type,float x=0,float y=0){Time.Frame--;Frame(type,x,y);}
    static void NativeR14242Checks(string[] args)
    {
        int before=Checks;Player local,target;R11Setup(out local,out target);
        Set("MzChooseLanguage",false);Set("MzUiHidden",false);Set("MzOpen",true);Frame(EventType.Repaint);
        float px=Get<float>("MzPanelX"),py=Get<float>("MzPanelY");
        // Unity can deliver IMGUI down/up while its native touch snapshot is
        // already Stationary. Repaint-only native polling cannot recreate Began.
        Input.Touches=new[]{UiFinger(70,px+349,py+34,TouchPhase.Stationary)};
        Click(px+349,py+34);
        if(args.Contains("--expect-dead-touch")){
            Check(Get<bool>("MzOpen"),"negative control reproduces frozen X with valid IMGUI events and a nonempty native touch snapshot");
            Console.WriteLine("PASS: negative control reproduces the R14.24.1 dead X: native touchCount suppresses real IMGUI down/up.");return;
        }
        Check(!Get<bool>("MzOpen"),"real IMGUI close works even when native touch has no Began phase");
        float bx=Get<float>("MzBubbleX")+35,by=Get<float>("MzBubbleY")+35;
        Click(bx,by);Check(Get<bool>("MzOpen"),"real IMGUI reopens badge with nonzero native touchCount");
        Input.Touches=new[]{Finger(1,30,40,TouchPhase.Stationary),Finger(2,900,300,TouchPhase.Stationary)};
        GUIUtility.hotControl=777;
        for(int tab=0;tab<7;tab++){Click(px+15+tab*50+24,py+415);Check(Get<int>("MzTab")==tab,"all seven tabs accept real input with concurrent native touches: "+tab);}
        Click(px+43,py+415);bool initial=Get<bool[]>("MzSwitch")[0];Click(px+40,py+94);Check(Get<bool[]>("MzSwitch")[0]!=initial,"ESP switch responds while joystick is held");
        Click(px+40,py+94);Check(Get<bool[]>("MzSwitch")[0]==initial,"second physical switch tap changes state exactly once");
        Check(GUIUtility.hotControl==777,"real IMGUI leaves a foreign game's hotControl untouched");GUIUtility.hotControl=0;
        Click(px+102,py+415);Get<float[]>("MzScroll")[1]=288;Get<float[]>("MzScrollTarget")[1]=288;Frame(EventType.Repaint);float fov=Get<float>("MzFov");
        Frame(EventType.MouseDown,px+64,py+244);Frame(EventType.MouseDrag,px+294,py+244);Frame(EventType.MouseUp,px+294,py+244);
        Check(Math.Abs(Get<float>("MzFov")-fov)>1&&!Get<bool>("MzPointerCaptured"),"FOV slider drags and releases with native touches present");
        Click(px+43,py+415);Get<float[]>("MzScroll")[0]=0;Get<float[]>("MzScrollTarget")[0]=0;
        Frame(EventType.MouseDown,px+50,py+320);Frame(EventType.MouseDrag,px+50,py+180);Frame(EventType.MouseUp,px+50,py+180);
        Check(Get<float[]>("MzScroll")[0]>50&&!Get<bool>("MzPointerCaptured"),"menu list scroll accepts the real gesture");
        Frame(EventType.MouseDown,px+30,py+25);Frame(EventType.MouseDrag,px+70,py+45);Frame(EventType.MouseUp,px+70,py+45);
        Check(Get<float>("MzPanelX")>px,"header drag works through real events while native touches remain held");px=Get<float>("MzPanelX");py=Get<float>("MzPanelY");
        Click(px+182,py+48);Check(Get<bool>("MzChooseLanguage"),"language selector button accepts input");Click(px+70,py+310);Check(Get<int>("MzLanguage")==1&&!Get<bool>("MzChooseLanguage"),"language choice accepts input");
        Click(px+161,py+415);Click(px+60,py+264);Frame(EventType.Repaint);px=Get<float>("MzPanelX");py=Get<float>("MzPanelY");Click(px+190,py+150);Check(Get<TouchScreenKeyboard>("MzKeyboard")!=null,"key entry button opens the native keyboard");
        Set("MzKeyHash",new string('a',64));Set("MzLeaseDeadline",100000f);Frame(EventType.Repaint);px=Get<float>("MzPanelX");py=Get<float>("MzPanelY");Click(px+349,py+34);Check(!Get<bool>("MzOpen"),"X still closes after reauthorization with the credential keyboard open");Run("MzLoginClear");Set("MzLeaseDeadline",100000f);Click(bx,by);
        // Real and native representations of one physical tap cannot both toggle.
        Click(px+43,py+415);Get<float[]>("MzScroll")[0]=0;Get<float[]>("MzScrollTarget")[0]=0;initial=Get<bool[]>("MzSwitch")[0];
        Input.Touches=new[]{UiFinger(80,px+40,py+94,TouchPhase.Began)};Frame(EventType.MouseDown,px+40,py+94);SameUnityFrame(EventType.Repaint);
        SameUnityFrame(EventType.MouseUp,px+40,py+94);SameUnityFrame(EventType.Repaint);Input.Touches=new[]{UiFinger(80,px+40,py+94,TouchPhase.Ended)};Frame(EventType.Repaint);
        Check(Get<bool[]>("MzSwitch")[0]!=initial&&!Get<bool>("MzTouchUiHeld"),"one tap delivered by both input paths toggles exactly once across multiple OnGUI passes");
        // A joystick mouse release must not cancel a different native menu finger.
        initial=Get<bool[]>("MzSwitch")[0];UiTouchFrame(new[]{UiFinger(81,px+40,py+94,TouchPhase.Began)});
        Frame(EventType.MouseDown,2,2);Frame(EventType.MouseUp,2,2);Check(Get<bool>("MzTouchUiHeld")&&Get<bool>("MzPointerCaptured"),"unaccepted game events cannot release a native-owned menu gesture");
        UiTouchFrame(new[]{UiFinger(81,px+40,py+94,TouchPhase.Ended)});Check(Get<bool[]>("MzSwitch")[0]!=initial,"native fallback releases its own finger and activates the intended button");
        initial=Get<bool[]>("MzSwitch")[0];UiTouchFrame(new[]{UiFinger(82,px+40,py+94,TouchPhase.Began)});
        Frame(EventType.MouseDown,px+40,py+94);SameUnityFrame(EventType.Repaint);Frame(EventType.MouseUp,px+40,py+94);
        UiTouchFrame(new[]{UiFinger(82,px+40,py+94,TouchPhase.Ended)});Check(Get<bool[]>("MzSwitch")[0]!=initial,"real down can take over native fallback without double activation");
        // A failure to synthesize input during Repaint must not disable real input.
        Set("MzOpen",true);Event.RejectPaintRewrite=true;
        UiTouchFrame(new[]{UiFinger(83,px+349,py+34,TouchPhase.Began)});Click(px+349,py+34);Check(!Get<bool>("MzOpen"),"X works via real events even when native synthesis during Repaint throws");Event.RejectPaintRewrite=false;
        Input.Fail=true;Click(bx,by);Check(Get<bool>("MzOpen"),"real badge input works when the native touch API throws");Click(px+349,py+34);Check(!Get<bool>("MzOpen"),"real X works when the native touch API throws");Input.Fail=false;
        for(int n=0;n<6;n++){
            COW.GameFacade.Match=n%2==0?null:new HGLGCJPLLHH();Input.Touches=new[]{Finger(3,30,40,TouchPhase.Stationary)};Frame(EventType.Repaint);
            Click(bx,by);Check(Get<bool>("MzOpen"),"badge responds after lobby/match transition with held joystick "+n);Click(px+349,py+34);Check(!Get<bool>("MzOpen"),"X responds after lobby/match transition with held joystick "+n);
        }
        Input.Touches=new Touch[0];Click(bx,by);Frame(EventType.MouseDown,px+30,py+25);Frame(EventType.Ignore);Check(!Get<bool>("MzGuiInputActive")&&!Get<bool>("MzPointerCaptured"),"cancel releases the real gesture arbiter");Click(px+349,py+34);Check(!Get<bool>("MzOpen"),"fresh close works after cancellation");
        File.WriteAllText(Path.Combine(Path.GetDirectoryName(args[0]),"native-r14242-checks.json"),new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(new{checks=Checks-before,actualVm=true,realImGuiWithNativeTouches=true,closeAndAllTabs=true,switchesSliderScrollLanguageAndKey=true,mixedSourcesNoDoubleActivation=true,unacceptedReleaseCannotCancelNative=true,nativeSynthesisFailurePreservesRealInput=true,deviceVerified=false}));
        Console.WriteLine("PASS: R14.24.2 "+(Checks-before)+" touch-routing checks; dead-X regression,all tabs,switches,slider,scroll,keyboard,mixed events,foreign capture,and native failure recovery.");
    }
}
