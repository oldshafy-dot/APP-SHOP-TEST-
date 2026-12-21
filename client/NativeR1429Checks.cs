using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.Networking;
unsafe static partial class MizzeRuntimeTest {
    static void AccessGrant(string[] args)
    {
        PlayerPrefs.DeleteKey("Mizze.IFix.CredentialHashPairV10");FixtureUnlimitedLease=false;Set("MzKeyHash",new string('a',64));Set("MzRequest",null);PendingSignature();SubmitSigned(SignedEnvelope(SignaturePayload(),args[0]));Check((bool)Run("MzAuthorized"),"actual server-signed grant authorizes with runtime seal");Check(PlayerPrefs.GetString("Mizze.IFix.CredentialHashPairV10","")==new string('a',64),"only a fully verified grant saves the login hash");
    }
    static void NativeR1429Checks(string[] args)
    {
        int before=Checks;Run("get_UIModelRole");Driver=GameObject.Find("__mizze_driver").Added;Time.Now=10;
        PlayerPrefs.Saved["Mizze.IFix.CredentialHashPairV10"]=new string('a',64);int sent=UnityWebRequest.Requests.Count;Run("MzLicenseInit");Frame(EventType.Repaint);
        Check(Get<string>("MzKeyHash")==new string('a',64)&&!(bool)Run("MzAuthorized")&&UnityWebRequest.Requests.Count==sent+1,"remembered login requests a fresh server signature and cannot grant from cache");
        Check(GUI.Calls.Any(d=>d.Text=="MIZZE")&&!GUI.Calls.Any(d=>d.Text=="ESP"||d.Text=="AIM"),"locked screen is separate from feature tabs");
        Check(!BadgeVisible()&&Get<bool>("MzOpen"),"login opens immediately without launcher");
        int width=Screen.width,height=Screen.height;
        foreach(var size in new[]{new[]{1280,720},new[]{2436,1125},new[]{720,1280}}){Screen.Width=size[0];Screen.Height=size[1];Frame(EventType.Repaint);float scale=Get<float>("MzScale");Check(Math.Abs(Get<float>("MzPanelX")+191-Screen.width/scale*.5f)<.01f&&Math.Abs(Get<float>("MzPanelY")+150-Screen.height/scale*.5f)<.01f,"compact login card stays centered across screen sizes and orientation");}
        Screen.Width=width;Screen.Height=height;var pending=Get<UnityWebRequest>("MzRequest");if(pending!=null)pending.Dispose();Set("MzRequest",null);Set("MzNextRefresh",Time.Now+10000);Set("MzLicenseMessage","Nhập key");Frame(EventType.Repaint);
        Check(GUI.Calls.Count(d=>d.Text!=null)<=6&&!GUI.Calls.Any(d=>d.Text==Get<string>("MzDeviceHash")||(d.Text!=null&&d.Text.Contains("DEVICE BOUND"))),"login contains minimal text and no full device-hash block");
        NativePng(Path.Combine(Path.GetDirectoryName(args[0]),"R14.31-access.png"));
        string id=Get<string>("MzDeviceHash");Run("MzCopyDevice");Check(GUIUtility.systemCopyBuffer==id&&id.Length==64,"clipboard contains the complete server-bound device hash");
        GUIUtility.CopyFail=true;Run("MzCopyDevice");Check(Get<string>("MzCopyMessage").Contains("thất bại")&&!(bool)Run("MzAuthorized"),"clipboard error is reported without authorizing");GUIUtility.CopyFail=false;
        Fields["MzLeaseDeadline"].SetValue(null,Time.Now+500);Check(!(bool)Run("MzAuthorized"),"changing only the lease deadline cannot grant access");
        AccessGrant(args);float deadline=Get<float>("MzLeaseDeadline");Fields["MzLeaseDeadline"].SetValue(null,deadline+1);Check(!(bool)Run("MzAuthorized"),"extending a signed deadline revokes authorization");
        AccessGrant(args);Fields["MzDeviceHash"].SetValue(null,new string('b',64));Check(!(bool)Run("MzAuthorized"),"device hash tampering invalidates current grant");Fields["MzDeviceHash"].SetValue(null,id);
        AccessGrant(args);Fields["MzKeyHash"].SetValue(null,new string('c',64));Check(!(bool)Run("MzAuthorized"),"key hash tampering invalidates current grant");
        AccessGrant(args);float now=Time.Now;Time.Now-=1;Check(!(bool)Run("MzAuthorized"),"monotonic clock rollback revokes authorization");Time.Now=now;
        AccessGrant(args);Get<byte[]>("MzGuardSeal")[4]^=1;Time.Now+=1.1f;Check(!(bool)Run("MzAuthorized"),"corrupt runtime MAC fails closed");
        AccessGrant(args);Set("MzOpen",true);Set("MzOpenAnim",1f);Set("MzChooseLanguage",false);Set("MzTab",2);Frame(EventType.Repaint);Check(!Fields.ContainsKey("MzStreamer")&&!Methods.ContainsKey("MzStreamerSet")&&!GUI.Calls.Any(d=>d.Text=="STREAMER MODE"),"Streamer Mode and its state are removed from compiled menu");
        NativePng(Path.Combine(Path.GetDirectoryName(args[0]),"R14.32-account.png"));
        Set("MzTab",0);Frame(EventType.Repaint);ObservedChord();Frame(EventType.Repaint);Check(Get<bool>("MzUiHidden")&&!BadgeVisible()&&!GUI.Calls.Any(d=>d.Text=="ESP"||d.Text=="AIM"),"one tap hides all menu controls through OnGUI");
        GUIUtility.hotControl=888;Frame(EventType.MouseDown,Get<float>("MzPanelX")+50,Get<float>("MzPanelY")+140);Check(!Get<bool>("MzPointerCaptured")&&GUIUtility.hotControl==888,"hidden controls preserve game input");GUIUtility.hotControl=0;
        ObservedChord();Check(!Get<bool>("MzUiHidden"),"one tap restores controls");
        Run("MzUiInputReset");UiTouchFrame(new Touch[0],.8f);UiTouchFrame(Fingers(TouchPhase.Began));UiTouchFrame(Fingers(TouchPhase.Ended));Check(Get<bool>("MzUiHidden"),"explicit native Began and Ended hide in one tap");
        Run("MzToggleVisibility");Set("MzTab",0);Frame(EventType.Repaint);float x=Get<float>("MzPanelX"),y=Get<float>("MzPanelY");Click(x+299,y+30);Check(Get<bool>("MzUiHidden"),"explicit Hide action works without dragging the header");Run("MzToggleVisibility");
        Run("MzReject","denied");Frame(EventType.Repaint);Check(GUI.Calls.Any(d=>d.Text=="MIZZE")&&!GUI.Calls.Any(d=>d.Text=="ESP"),"revoked session returns to access screen");
        File.WriteAllText(Path.Combine(Path.GetDirectoryName(args[0]),"native-r1429-checks.json"),new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(new{checks=Checks-before,actualVm=true,rememberedLoginRequiresSignature=true,clipboard=true,runtimeSeal=true,streamerModeRemoved=true,singleThreeFingerTap=true,reusedFingerIds=true,physicalDeviceTested=false}));
        Console.WriteLine("PASS: R14.29 "+(Checks-before)+" access/stream checks; remembered login, centered compact layout, clipboard, signed session seal, tamper rejection, menu visibility and single-tap recovery.");
    }
}
