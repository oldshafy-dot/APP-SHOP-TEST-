using System;
using System.IO;
using System.Linq;
using System.Web.Script.Serialization;
using UnityEngine;
using COW.GamePlay;
unsafe static partial class MizzeRuntimeTest
{
    static Touch Finger(int id,float x,float y,TouchPhase phase){return new Touch {Id=id,Pos=new Vector2(x,y),Phase=phase};}
    static Touch[] Fingers(TouchPhase phase,float shift=0){return new[]{Finger(2,400+shift,300,phase),Finger(7,500+shift,300,phase),Finger(13,600+shift,300,phase),Finger(19,700+shift,300,phase)};}
    static void GestureFrame(Touch[] touches,float elapsed=.04f){Input.Touches=touches;Time.Now+=elapsed;Time.Frame++;Run("MzGesturePoll");}
    static void GestureRest(float elapsed=.04f){GestureFrame(new Touch[0],elapsed);}
    static void GestureTap(float shift=0){GestureFrame(Fingers(TouchPhase.Began,shift));GestureFrame(Fingers(TouchPhase.Ended,shift));GestureRest();}
    static void NativeR1418Checks(string[] args)
    {
        int before=Checks;Player local,target;R11Setup(out local,out target);var sw=Get<bool[]>("MzSwitch");
        Check(Methods.ContainsKey("MzAimkillTick")&&!Methods.ContainsKey("MzAutoTick")&&!Methods.ContainsKey("MzAimlagTick")&&!Methods.ContainsKey("MzGrenadeDraw")&&!Methods.ContainsKey("MzPullTick")&&!Methods.ContainsKey("MzFeatureRate"),"only user-requested Aimkill is restored; other retired feature implementations stay absent");
        Check(Fields.ContainsKey("MzAimkillEnabled")&&!Fields.ContainsKey("MzRapidEnabled")&&!Fields.ContainsKey("MzGrenadeBoost")&&!Fields.ContainsKey("MzPullEnabled")&&!Fields.ContainsKey("MzAimlagEnabled"),"restored Aimkill state exists and other retired feature state stays absent");
        Set("MzUiHidden",false);Set("MzOpen",true);Set("MzOpenAnim",1f);Set("MzChooseLanguage",false);sw[0]=true;sw[1]=true;sw[13]=false;
        GestureTap();Check(!Get<bool>("MzUiHidden"),"one completed four-finger tap only arms the hide gesture");
        GestureTap();Check(Get<bool>("MzUiHidden"),"two completed four-finger taps hide menu");
        Frame(EventType.Repaint);Check(Get<bool>("MzOpen")&&Get<int>("MzQuadCount")>0&&!GUI.Calls.Any(d=>d.Text=="ESP"||d.Text=="AIM"),"hidden menu preserves ESP and its previous open state");
        Check(!GUI.Calls.Any(d=>d.Texture==Get<Texture2D>("MzBadgeTexture")),"floating badge is hidden too");
        Frame(EventType.MouseDown,Get<float>("MzBubbleX")+20,Get<float>("MzBubbleY")+20);Check(GUIUtility.hotControl==0&&!Get<bool>("MzPointerCaptured"),"hidden badge never captures a game pointer");
        GestureRest(.9f);GestureTap();Check(Get<bool>("MzUiHidden"),"a delayed single four-finger tap cannot restore the menu");
        GestureTap();Check(!Get<bool>("MzUiHidden")&&Get<bool>("MzOpen"),"the second four-finger tap restores badge and original open panel");
        Set("MzOpen",false);GestureRest(.9f);GestureTap();GestureTap();Check(Get<bool>("MzUiHidden"),"closed menu double tap hides floating logo");GUI.Calls.Clear();Run("MzBadge");Check(GUI.Calls.Count==0,"badge renderer refuses hidden UI directly");GestureRest(.9f);GestureTap();GestureTap();Check(!Get<bool>("MzUiHidden")&&Get<bool>("MzOpen"),"double tap restores panel even when previously closed");
        GestureRest(.9f);GestureFrame(Fingers(TouchPhase.Began));GestureFrame(Fingers(TouchPhase.Moved,90));GestureFrame(Fingers(TouchPhase.Ended,90));GestureRest();Check(!Get<bool>("MzUiHidden"),"four-finger swipe is rejected");
        GestureFrame(Fingers(TouchPhase.Began));GestureFrame(Fingers(TouchPhase.Stationary),.7f);GestureFrame(Fingers(TouchPhase.Ended));GestureRest();Check(!Get<bool>("MzUiHidden"),"long hold is rejected");
        GestureFrame(Fingers(TouchPhase.Began));GestureFrame(Fingers(TouchPhase.Canceled));GestureRest();Check(!Get<bool>("MzUiHidden"),"cancelled contact cannot toggle");
        GestureFrame(new[]{Finger(1,100,100,TouchPhase.Began),Finger(2,200,100,TouchPhase.Began),Finger(3,300,100,TouchPhase.Began)});GestureRest();Check(!Get<bool>("MzUiHidden"),"three fingers cannot trigger a four-finger tap");
        GestureFrame(new[]{Finger(2,400,300,TouchPhase.Began)});GestureFrame(new[]{Finger(2,400,300,TouchPhase.Stationary),Finger(7,500,300,TouchPhase.Began)});GestureFrame(new[]{Finger(13,600,300,TouchPhase.Began),Finger(7,500,300,TouchPhase.Stationary),Finger(2,400,300,TouchPhase.Stationary)});GestureFrame(new[]{Finger(19,700,300,TouchPhase.Began),Finger(13,600,300,TouchPhase.Stationary),Finger(7,500,300,TouchPhase.Stationary),Finger(2,400,300,TouchPhase.Stationary)});GestureFrame(Fingers(TouchPhase.Ended));GestureRest();Check(!Get<bool>("MzUiHidden"),"staggered fingers and reordered native indices arm one tap");
        GestureTap();Check(Get<bool>("MzUiHidden"),"a second tap completes the gesture after staggered input");
        int reads=Input.Reads;GestureFrame(Fingers(TouchPhase.Began));Run("MzGesturePoll");Run("MzGesturePoll");Check(Input.Reads==reads+3,"native touches are sampled once per Unity frame");GestureFrame(Fingers(TouchPhase.Canceled));GestureRest();
        Input.Fail=true;GestureFrame(new Touch[0]);Input.Fail=false;GestureRest();Check(!Get<bool>("MzUiHidden"),"touch API failure leaves UI accessible");
        // Native one-finger input remains functional alongside gesture tracking.
        float bubbleX=Get<float>("MzBubbleX")+30,bubbleY=Get<float>("MzBubbleY")+30;bool open=Get<bool>("MzOpen");
        Input.Touches=new[]{UiFinger(21,bubbleX,bubbleY,TouchPhase.Began)};Time.Now+=.016f;Frame(EventType.Repaint);
        Input.Touches=new[]{UiFinger(21,bubbleX,bubbleY,TouchPhase.Ended)};Time.Now+=.016f;Frame(EventType.Repaint);Check(Get<bool>("MzOpen")!=open,"ordinary native single-finger badge tap opens/closes the panel");GestureRest();
        // Retained settings are typed, bounded, atomic, and separate from auth.
        Run("MzSelectAim",2);sw[0]=false;sw[1]=false;sw[7]=true;sw[10]=true;sw[13]=true;Set("MzNoReloadEnabled",true);Set("MzHeadChance",37f);Set("MzFov",222f);Set("MzRange",275f);Set("MzLineOrigin",2);Set("MzBubbleX",40f);Set("MzBubbleY",80f);Set("MzPanelX",30f);Set("MzPanelY",12f);
        Run("MzSettingsSave");string key=(string)Run("MzSettingsKey"),saved=PlayerPrefs.GetString(key,"");int flushes=PlayerPrefs.Flushes;
        Check(saved.StartsWith("1|")&&!saved.Contains("signature")&&!saved.Contains("lease"),"settings record contains preferences rather than license material");
        for(int i=0;i<20;i++)Run("MzSettingsSave");Check(PlayerPrefs.Flushes==flushes,"unchanged settings never cause repeated disk flushes");
        Array.Clear(sw,0,sw.Length);Set("MzNoReloadEnabled",false);Set("MzAimNeck",false);Set("MzHeadChance",100f);Set("MzRange",50f);Run("MzSettingsLoad");
        Check(!sw[0]&&!sw[1]&&sw[7]&&sw[10]&&sw[13]&&!sw[15]&&(int)Run("MzAimMode")==2&&Get<bool>("MzAimNeck"),"ON and OFF states plus exclusive neck aim restore from storage");
        Check(Get<float>("MzHeadChance")==37&&Get<float>("MzFov")==222&&Get<float>("MzRange")==275&&Get<int>("MzLineOrigin")==2&&Get<bool>("MzNoReloadEnabled"),"head chance,FOV,range,line origin and retained no-reload restore");
        Check(Get<float>("MzBubbleX")==40&&Get<float>("MzPanelY")==12,"badge and panel positions restore");
        Set("MzLeaseDeadline",0f);Run("MzSettingsLoad");Check(!(bool)Run("MzAuthorized"),"saved enabled options cannot restore authorization");Set("MzLeaseDeadline",100000f);
        string beforeCorrupt=(string)Run("MzSettingsSnapshot");foreach(string corrupt in new[]{"bad","2|0|0|0|0|20|50|0|0|0|0|0","1|65535|3|1|100|200|200|0|10|10|10|10","1|0|0|0|101|20|50|0|0|0|0|0","1|0|0|0|0|20|50|0|0|0|0|-1"}){PlayerPrefs.SetString(key,corrupt);Run("MzSettingsLoad");Check((string)Run("MzSettingsSnapshot")==beforeCorrupt,"malformed/out-of-range settings are rejected atomically");}
        PlayerPrefs.SetString(key,saved);Set("MzHeadChance",38f);PlayerPrefs.FailSave=true;Run("MzSettingsSave");Check(Get<bool>("MzPrefsDirty"),"failed disk save remains dirty for retry");PlayerPrefs.FailSave=false;Run("MzSettingsSave");Check(!Get<bool>("MzPrefsDirty")&&PlayerPrefs.Flushes>flushes,"next successful save flushes the pending settings");
        Set("MzPrefsDirty",true);flushes=PlayerPrefs.Flushes;Run("MzSettingsSave");Check(PlayerPrefs.Flushes==flushes+1,"color/language changes flush even when feature snapshot is unchanged");
        // Retained manual aim / silent paths still consume real player state.
        Array.Clear(sw,0,sw.Length);Run("MzSelectAim",1);local.Firing=true;Time.Frame++;Run("MzRunAim");Check(local.AimCalls>0,"manual head aim still runs after feature removal");
        Run("MzSelectAim",3);Set("MzHeadChance",100f);Time.Frame++;Run("MzRunAim");Run("get_LastAimingInfoFromWeapon",local);Check(local.AHIECPJOJOL.GNJEAJLMLOD==target.gameObject,"retained silent path updates native aim record while firing");local.Firing=false;Run("get_LastAimingInfoFromWeapon",local);Check(local.AHIECPJOJOL.GNJEAJLMLOD==null,"retained silent restores native record on release");
        Set("MzChooseLanguage",false);Set("MzOpen",true);Set("MzOpenAnim",1f);Set("MzTab",1);Set("MzTabAnim",1f);Frame(EventType.Repaint);Get<float[]>("MzScroll")[1]=276;Get<float[]>("MzScrollTarget")[1]=276;Frame(EventType.Repaint);
        Check(GUI.Calls.Any(d=>d.Text=="Không nạp đạn")&&!GUI.Calls.Any(d=>d.Text!=null&&(d.Text.Contains("Aimkill")||d.Text.Contains("Autofire")||d.Text.Contains("Aimlag")||d.Text.Contains("bom")||d.Text.Contains("Bắn nhanh"))),"current AIM menu exposes retained controls only");
        NativePng(Path.Combine(Path.GetDirectoryName(args[0]),"native-r1418-menu.png"));
        Input.Touches=new Touch[0];Set("MzNoReloadEnabled",false);Run("MzWeaponRestore");Run("MzResetAim");
        local.Attributes=new PlayerAttributes(local);Set("MzNoReloadEnabled",true);Time.Now+=.1f;Time.Frame++;Run("MzWeaponFeaturesTick");Check(local.Attributes.ShootNoReload&&local.Attributes.IsAmmoFree&&local.Attributes.FireIntervalScale==1,"retained no-reload applies without changing fire rate");Set("MzNoReloadEnabled",false);Time.Now+=.1f;Time.Frame++;Run("MzWeaponFeaturesTick");Check(!local.Attributes.ShootNoReload&&!local.Attributes.IsAmmoFree,"retained no-reload restores on OFF");
        File.WriteAllText(Path.Combine(Path.GetDirectoryName(args[0]),"settings-reload-fixture.json"),new JavaScriptSerializer().Serialize(new System.Collections.Generic.Dictionary<string,string>{{key,saved},{"Mizze.Language","en"},{"Mizze.Color.ESP","FF0000"}}));
        File.WriteAllText(Path.Combine(Path.GetDirectoryName(args[0]),"native-r1418-checks.json"),new JavaScriptSerializer().Serialize(new{checks=Checks-before,fourFingerDoubleTap=true,hiddenUiDoesNotDisableEsp=true,settingsPersisted=true,settingsNeverAuthorize=true,otherRetiredFeaturesAbsent=true,userRequestedAimkillRestored=true,deviceVerified=false}));
        Console.WriteLine("PASS: R14.18 "+(Checks-before)+" checks; four-finger double tap,hidden input,preferences,retired features absent,and retained manual/silent paths.");
    }
    static void NativeSettingsColdReload(string[] args)
    {
        int before=Checks;var path=Path.Combine(Path.GetDirectoryName(args[0]),"settings-reload-fixture.json");var values=new JavaScriptSerializer().Deserialize<System.Collections.Generic.Dictionary<string,string>>(File.ReadAllText(path));foreach(var pair in values)PlayerPrefs.Saved[pair.Key]=pair.Value;
        Check(!Get<bool>("MzInitialized"),"reload test starts with a fresh VM process");Run("get_UIModelRole");var sw=Get<bool[]>("MzSwitch");
        Check(!sw[0]&&!sw[1]&&sw[7]&&sw[10]&&sw[13]&&!sw[15],"cold bootstrap restores enabled and disabled ESP options");
        Check((int)Run("MzAimMode")==2&&Get<bool>("MzNoReloadEnabled")&&Get<float>("MzHeadChance")==37&&Get<float>("MzFov")==222&&Get<float>("MzRange")==275,"cold bootstrap restores aim mode,no-reload and all saved sliders");
        Check(Get<int>("MzLanguage")==1&&Get<Color>("MzEspColor").r==1&&Get<Color>("MzEspColor").g==0,"saved language and colors survive cold bootstrap too");
        Check(!Get<bool>("MzUiHidden")&&!(bool)Run("MzAuthorized")&&Get<float>("MzLeaseDeadline")==0,"cold startup is visible and stored settings cannot restore a license lease");
        File.WriteAllText(Path.Combine(Path.GetDirectoryName(args[0]),"settings-cold-reload-checks.json"),new JavaScriptSerializer().Serialize(new{checks=Checks-before,freshVmProcess=true,restoresPreferencesOnly=true}));
        Console.WriteLine("PASS: cold settings reload "+(Checks-before)+" checks; fresh VM bootstrap restores preferences without authorization or a hidden UI.");
    }
}

