using System;
using System.IO;
using System.Linq;
using UnityEngine;
using COW.GamePlay;
unsafe static partial class MizzeRuntimeTest
{
    static void DragAimFrame(Touch[] touches,float elapsed=.016f){Input.Touches=touches;Time.Frame++;Time.Now+=elapsed;Run("MzRunAim");}
    static void NativeR1422Checks(string[] args)
    {
        int before=Checks;Player local,target;R11Setup(out local,out target);Set("MzOpen",false);Set("MzChooseLanguage",false);Set("MzScale",1f);Screen.Width=1280;Screen.Height=720;local.Firing=true;
        Run("MzSelectAim",4);Check((int)Run("MzAimMode")==4&&!Get<bool[]>("MzSwitch")[11]&&!Get<bool[]>("MzSwitch")[12],"drag is a fourth mutually exclusive mode");
        int calls=local.AimCalls,projections=Camera.ProjectionCalls;DragAimFrame(new Touch[0]);Check(local.AimCalls==calls&&Camera.ProjectionCalls==projections,"idle drag does not rotate or scan actors");
        DragAimFrame(new[]{Finger(1,900,300,TouchPhase.Began)});Check(local.AimCalls==calls,"touch-down alone never snaps aim");
        DragAimFrame(new[]{Finger(1,900,309,TouchPhase.Moved)});Check(local.AimCalls==calls+1,"moving aim finger while firing rotates once");
        Check(Vector3.Distance(Get<Vector3>("MzAimPoint"),target.Head.position)<.00001f&&Vector3.Distance(local.LastRotation.Direction,Vector3.Normalize(target.Head.position-Camera.main.transform.position))>.001f,"drag targets the full head immediately with soft rotation instead of an instant snap");
        Check(local.AHIECPJOJOL.GNJEAJLMLOD==null,"drag is physical head aim and never rewrites silent hit records");
        int reads=Input.Reads;Run("MzRunAim");Run("MzRunAim");Check(local.AimCalls==calls+1&&Input.Reads==reads,"duplicate repaint reads input and writes rotation at most once per frame");
        DragAimFrame(new[]{Finger(1,900,309,TouchPhase.Stationary)});Check(local.AimCalls==calls+1&&Get<Player>("MzAimTarget")==null,"stationary finger immediately releases target");
        DragAimFrame(new[]{Finger(1,900,309,TouchPhase.Moved)});Check(local.AimCalls==calls+1,"Moved phase with zero delta is not dragging");
        DragAimFrame(new[]{Finger(1,900,310,TouchPhase.Moved)});Check(local.AimCalls==calls+1,"subpixel jitter is below drag threshold");
        DragAimFrame(new[]{Finger(1,900,319,TouchPhase.Moved)});Check(local.AimCalls==calls+2,"fresh movement resumes head aim");
        DragAimFrame(new[]{Finger(1,900,319,TouchPhase.Ended)});DragAimFrame(new[]{Finger(1,900,320,TouchPhase.Canceled)});Check(local.AimCalls==calls+2,"end and cancel do not retain a drag lock");
        DragAimFrame(new[]{Finger(2,100,300,TouchPhase.Began)});DragAimFrame(new[]{Finger(2,120,340,TouchPhase.Moved)});Check(local.AimCalls==calls+2,"left joystick movement cannot activate drag aim");
        DragAimFrame(new[]{Finger(2,120,340,TouchPhase.Stationary),Finger(3,900,300,TouchPhase.Began)});
        DragAimFrame(new[]{Finger(3,900,310,TouchPhase.Moved),Finger(2,120,350,TouchPhase.Moved)});Check(local.AimCalls==calls+3,"two-finger play survives touch index reordering");
        Set("MzBubbleX",900f);Set("MzBubbleY",200f);DragAimFrame(new[]{Finger(4,920,500,TouchPhase.Began)});DragAimFrame(new[]{Finger(4,1050,510,TouchPhase.Moved)});Check(local.AimCalls==calls+3,"finger beginning on badge never becomes game drag after leaving it");
        Set("MzOpen",true);DragAimFrame(new[]{Finger(5,900,300,TouchPhase.Began)});DragAimFrame(new[]{Finger(5,900,320,TouchPhase.Moved)});Check(local.AimCalls==calls+3,"open menu suppresses drag aim");Set("MzOpen",false);
        Set("MzPointerCaptured",true);DragAimFrame(new[]{Finger(5,900,330,TouchPhase.Moved)});Check(local.AimCalls==calls+3,"owned menu/slider capture suppresses drag aim");Set("MzPointerCaptured",false);
        DragAimFrame(Fingers(TouchPhase.Moved));Check(local.AimCalls==calls+3,"three-finger hide gesture cannot trigger aim");
        Input.Fail=true;DragAimFrame(new Touch[0]);Input.Fail=false;Check(local.AimCalls==calls+3&&!Get<bool>("MzAimRunning"),"touch API failure restores transaction guards");
        local.Firing=false;DragAimFrame(new[]{Finger(6,900,300,TouchPhase.Began)});DragAimFrame(new[]{Finger(6,900,320,TouchPhase.Moved)});Check(local.AimCalls==calls+3,"drag without manual fire preserves ordinary aim");local.Firing=true;
        Set("MzLeaseDeadline",0f);DragAimFrame(new[]{Finger(6,900,340,TouchPhase.Moved)});Check(local.AimCalls==calls+3,"expired license cannot rotate through drag mode");Set("MzLeaseDeadline",100000f);
        Run("MzDragAimClear");DragAimFrame(new[]{Finger(7,900,300,TouchPhase.Began)});target.Downed=true;DragAimFrame(new[]{Finger(7,900,310,TouchPhase.Moved)});Check(local.AimCalls==calls+3,"downed target never receives drag aim");target.Downed=false;
        Run("MzDragAimClear");DragAimFrame(new[]{Finger(8,900,300,TouchPhase.Began)});DragAimFrame(new[]{Finger(8,900,310,TouchPhase.Moved)},.5f);Check(local.AimCalls==calls+3,"pause/resume cannot reuse old finger displacement");
        Run("MzSettingsSave");string saved=PlayerPrefs.GetString((string)Run("MzSettingsKey"),"");Run("MzSelectAim",3);Run("MzSettingsLoad");Check((int)Run("MzAimMode")==4&&!Get<bool>("MzDragAimMoving"),"settings restore drag selection without restoring a live gesture");
        Run("MzSelectAim",1);Check((int)Run("MzAimMode")==1&&!Get<bool>("MzAimDragEnabled"),"choosing head aim clears drag mode");Run("MzSelectAim",4);Run("MzSelectAim",0);Check((int)Run("MzAimMode")==0,"drag can be switched OFF");
        Check(!Methods.Keys.Any(n=>n.StartsWith("MzGuest"))&&!Fields.Keys.Any(n=>n.StartsWith("MzGuest")),"guest reset methods and state are absent from final bytecode");
        Set("MzOpen",true);Set("MzOpenAnim",1f);Set("MzPanelX",120f);Set("MzPanelY",16f);Set("MzTab",1);Set("MzTabAnim",1f);Input.Touches=new Touch[0];Frame(EventType.Repaint);
        Check(GUI.Calls.Any(d=>d.Text=="Aim Drag · Kéo khi bắn"),"fourth aim mode is visible in the native menu");NativePng(Path.Combine(Path.GetDirectoryName(args[0]),"native-r1422-aim.png"));
        Set("MzTab",2);GUI.Calls.Clear();Frame(EventType.Repaint);Check(!GUI.Calls.Any(d=>d.Text!=null&&(d.Text.Contains("khách")||d.Text.Contains("reset")))&&GUI.Calls.Any(d=>d.Text=="ĐĂNG XUẤT"),"key panel keeps key logout while removing guest reset UI");
        File.WriteAllText(Path.Combine(Path.GetDirectoryName(args[0]),"native-r1422-checks.json"),new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(new{checks=Checks-before,actualVm=true,dragRequiresFire=true,stationaryDoesNotAim=true,guestResetRemoved=true,deviceVerified=false}));
        Console.WriteLine("PASS: R14.22 "+(Checks-before)+" checks; drag gating,head point,release,multitouch,UI exclusion,persistence,and guest reset removal.");
    }
}
