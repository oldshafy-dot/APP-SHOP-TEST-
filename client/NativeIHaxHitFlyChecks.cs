using System;
using System.IO;
using UnityEngine;
using COW.GamePlay;
unsafe static partial class MizzeRuntimeTest
{
    static void HitFlyFrame(){Time.Frame++;Time.Now+=.016f;Run("MzHitFlyTick");}
    static void HitFlyReset()
    {
        Set("MzHitFlyQueued",false);Set("MzHitFlyWaiting",false);Set("MzHitFlyCooldown",0f);Set("MzHitFlyFrame",-1);
        COW.GameFacade.HitFlySends=0;COW.GameFacade.HitFlyAccept=true;COW.GameFacade.HitFlyThrow=false;COW.GameFacade.HitFlyAutoMove=false;
        UnityEngine.Object.TestMap=null;message.JIIDLNKDKAG.BeforePack=null;
    }
    static void NativeIHaxHitFlyChecks(string[] args)
    {
        int before=Checks;Player local,target;R11Setup(out local,out target);HitFlyReset();local.PhysXOverride=0;local.transform.position=new Vector3(10,0,20);
        local.RuntimeCamera=new Transform {ForwardValue=new Vector3(1,0,0)};
        Check(Get<object>("MzHitFlySend")==null,"Hit Fly binding is lazy during normal menu startup");
        Run("MzHitFlyRequest");Check(Get<bool>("MzHitFlyQueued")&&COW.GameFacade.HitFlySends==0,"button queues one local-player action without sending during pointer event");
        HitFlyFrame();var msg=COW.GameFacade.LastHitFlyMessage;
        Check(COW.GameFacade.HitFlySends==1&&COW.GameFacade.LastHitFlyCode==657&&COW.GameFacade.LastHitFlyOption==2&&!COW.GameFacade.LastHitFlyCache,"actual IFix VM sends the IHax 657 request with option 2,never vehicle event 925");
        Check(msg.HMGPJFPFGNN==local.HitFlyId&&msg.HMGPJFPFGNN!=target.HitFlyId+1,"message targets the local player ID");
        Check(msg.GNPBFALIAEL==1&&msg.ICKJEAHHHLC==25&&msg.FPFNFHNPGOE==20,"unmarked launch matches IHax duration 1, horizontal 25, vertical 20");
        Check(Vector3.Distance(msg.AEJMGOHJGCG.Direction,new Vector3(1,0,0))<.0001f,"unmarked launch follows the native runtime camera");
        Check(msg.NHELICKJIAD==0&&msg.MPHBIGHHMEB==null,"remaining native message fields retain IHax defaults");
        Check(Get<bool>("MzHitFlyWaiting")&&Get<string>("MzHitFlyMessage")=="Đã gửi yêu cầu · chờ game","successful enqueue never claims that the character flew");
        Run("MzHitFlyTick");Run("MzHitFlyRequest");Check(COW.GameFacade.HitFlySends==1,"duplicate callback and repeat click cannot send again");
        local.transform.position+=new Vector3(0,2,0);HitFlyFrame();Check(Get<bool>("MzHitFlyWaiting"),"ordinary displacement without native HitFly state cannot confirm the launch");
        local.PhysXOverride=5;HitFlyFrame();Check(!Get<bool>("MzHitFlyWaiting")&&Get<string>("MzHitFlyMessage")=="Game đã hất nhân vật","success requires native state 5 and observed movement");
        Run("MzHitFlyRequest");Check(COW.GameFacade.HitFlySends==1&&!Get<bool>("MzHitFlyQueued"),"three-second cooldown blocks repeat sends");
        HitFlyReset();local.PhysXOverride=0;local.transform.position=new Vector3(10,0,20);
        UnityEngine.Object.TestMap=new COW.UIMapContentController {m_HasLocalMapMarkRealPos=true,m_LocalMapMarkRealPos=new Vector3(310,0,420)};
        Run("MzHitFlyRequest");HitFlyFrame();msg=COW.GameFacade.LastHitFlyMessage;
        float flight=6,scale=2.55f;Check(Get<bool>("MzHitFlyPinned")&&Math.Abs(msg.GNPBFALIAEL-flight)<.001f&&Math.Abs(msg.ICKJEAHHHLC-500/flight*scale)<.01f&&msg.FPFNFHNPGOE==150,"map pin reproduces IHax ballistic values and horizontal boost");
        Check(Vector3.Distance(msg.AEJMGOHJGCG.Direction,new Vector3(.6f,0,.8f))<.0001f,"map direction is horizontal and points from the local player to the pin");
        Time.Now+=3.1f;HitFlyFrame();Check(!Get<bool>("MzHitFlyWaiting")&&Get<string>("MzHitFlyMessage")=="Game chưa xác nhận cú hất","timeout is explicit when the game does not apply the request");
        HitFlyReset();UnityEngine.Object.TestMap=new COW.UIMapContentController {m_LocalMapMarkController=new COW.MapMarker {m_pos=new Vector3(10,0,120)}};
        local.HitFlyGravity=-100;Run("MzHitFlyRequest");HitFlyFrame();msg=COW.GameFacade.LastHitFlyMessage;
        Check(Get<bool>("MzHitFlyPinned")&&Math.Abs(msg.GNPBFALIAEL-3)<.001f&&Math.Abs(msg.ICKJEAHHHLC-100/3f*2.2f)<.01f,"marker-controller fallback uses native signed gravity magnitude");
        HitFlyReset();local.HitFlyGravity=float.NaN;UnityEngine.Object.TestMap=new COW.UIMapContentController {m_HasLocalMapMarkRealPos=true,m_LocalMapMarkRealPos=new Vector3(110,0,20)};
        Run("MzHitFlyRequest");HitFlyFrame();Check(Math.Abs(COW.GameFacade.LastHitFlyMessage.GNPBFALIAEL-6)<.001f,"invalid gravity uses the IHax fallback of 50");
        HitFlyReset();local.HitFlyGravity=-50;COW.GameFacade.HitFlyAccept=false;Run("MzHitFlyRequest");HitFlyFrame();Check(!Get<bool>("MzHitFlyWaiting")&&Get<string>("MzHitFlyMessage")=="Game chưa nhận yêu cầu Hit Fly","native send refusal never starts success tracking");
        HitFlyReset();COW.GameFacade.HitFlyThrow=true;Run("MzHitFlyRequest");HitFlyFrame();Check(!Get<bool>("MzHitFlyWaiting")&&!Get<bool>("MzHitFlyQueued"),"native exception stays isolated from menu rendering");
        HitFlyReset();local.HP=0;Run("MzHitFlyRequest");HitFlyFrame();Check(COW.GameFacade.HitFlySends==0,"dead player cannot send");local.HP=100;
        HitFlyReset();Run("MzHitFlyRequest");var match=COW.GameFacade.Match;COW.GameFacade.Match=new HGLGCJPLLHH();HitFlyFrame();Check(COW.GameFacade.HitFlySends==0&&!Get<bool>("MzHitFlyQueued"),"match switch cancels a queued action");COW.GameFacade.Match=match;
        HitFlyReset();Run("MzHitFlyRequest");message.JIIDLNKDKAG.BeforePack=delegate{COW.GameFacade.Local=target;};HitFlyFrame();Check(COW.GameFacade.HitFlySends==0,"context is rechecked after native packing and before send");COW.GameFacade.Local=local;
        HitFlyReset();local.HitFlyId=0;Run("MzHitFlyRequest");HitFlyFrame();Check(COW.GameFacade.HitFlySends==0,"missing local player ID never creates an invalid self request");local.HitFlyId=123;
        HitFlyReset();Set("MzLeaseDeadline",0f);Run("MzHitFlyRequest");HitFlyFrame();Check(COW.GameFacade.HitFlySends==0,"expired Mizze lease cannot send Hit Fly");Set("MzLeaseDeadline",100000f);
        HitFlyReset();Set("MzOpen",true);Set("MzOpenAnim",1f);Set("MzTab",1);Set("MzChooseLanguage",false);Frame(EventType.Repaint);
        var scroll=Get<float[]>("MzScroll");var goal=Get<float[]>("MzScrollTarget");scroll[1]=528;goal[1]=528;Frame(EventType.Repaint);
        Check(GUI.Calls.Exists(d=>d.Text=="Hit Fly · hiện nút nổi"),"Hit Fly action is visible at the end of the AIM list");
        float x=Get<float>("MzPanelX")+30,y=Get<float>("MzPanelY")+76+762-528+20;Click(x,y);Frame(EventType.Repaint);
        Check(Get<bool>("MzHitFlyFloatVisible")&&COW.GameFacade.HitFlySends==0,"real menu pointer shows the independent Hit Fly button without sending");
        Set("MzOpen",false);Frame(EventType.Repaint);float fx=Get<float>("MzHitFlyFloatX"),fy=Get<float>("MzHitFlyFloatY");Click(fx+65,fy+45);Frame(EventType.Repaint);Check(Get<bool>("MzHitFlyEnabled")&&COW.GameFacade.HitFlySends==1,"floating toggle launches with the main menu closed");
        Click(fx+65,fy+45);Frame(EventType.Repaint);Check(!Get<bool>("MzHitFlyEnabled")&&!Get<bool>("MzHitFlyWaiting"),"floating toggle off cancels repeats and pending work");
        Frame(EventType.MouseDown,fx+20,fy+12);Frame(EventType.MouseDrag,fx-120,fy+42);Frame(EventType.MouseUp,fx-120,fy+42);
        Check(Get<float>("MzHitFlyFloatX")<fx-100&&!Get<bool>("MzHitFlyEnabled")&&!Get<bool>("MzPointerCaptured"),"floating header drag moves the control without a launch or stuck pointer");
        fx=Get<float>("MzHitFlyFloatX");fy=Get<float>("MzHitFlyFloatY");HitFlyReset();UiTouchTap(fx+65,fy+45);Frame(EventType.Repaint);Check(Get<bool>("MzHitFlyEnabled")&&COW.GameFacade.HitFlySends==1,"native touch Began/Ended toggles the floating button with the main menu closed");UiTouchTap(fx+65,fy+45);
        Frame(EventType.Repaint);NativePng(Path.Combine(Path.GetDirectoryName(args[0]),"preview-hitfly-floating.png"));
        Set("MzOpen",true);Set("MzHitFlyFloatX",Get<float>("MzPanelX")+20);Set("MzHitFlyFloatY",Get<float>("MzPanelY")+65);Frame(EventType.Repaint);bool esp=Get<bool[]>("MzSwitch")[0];HitFlyReset();Click(Get<float>("MzHitFlyFloatX")+60,Get<float>("MzHitFlyFloatY")+45);Frame(EventType.Repaint);Check(Get<bool>("MzHitFlyEnabled")&&Get<bool[]>("MzSwitch")[0]==esp,"floating toggle has input priority over underlying menu controls");
        Set("MzLeaseDeadline",0f);Frame(EventType.Repaint);Check(!Get<bool>("MzHitFlyFloatVisible")&&!Get<bool>("MzHitFlyEnabled"),"lease expiry hides and disables the floating action");Set("MzLeaseDeadline",100000f);
        File.WriteAllText(Path.Combine(Path.GetDirectoryName(args[0]),"native-ihax-hitfly-checks.json"),new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(new{checks=Checks-before,actualVm=true,messageId=657,vehicleMessageNotUsed=925,pinAndCameraParity=true,contextChecks=true,menuButton=true,deviceVerified=false,serverAccepted=false}));
        Console.WriteLine("PASS: IHax Hit Fly "+(Checks-before)+" checks; VM message, camera/pin physics, failure/context/cooldown gates and real menu button.");
    }
}
