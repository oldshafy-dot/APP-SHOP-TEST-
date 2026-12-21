using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text;
using System.Web.Script.Serialization;
using UnityEngine;
using UnityEngine.Networking;
unsafe static partial class MizzeRuntimeTest
{
    static void NativeLiveV9Checks(string[] args)
    {
        Run("get_UIModelRole");Driver=GameObject.Find("__mizze_driver").Added;Frame(EventType.Repaint);
        var serializer=new JavaScriptSerializer();string json=File.ReadAllText(Environment.GetEnvironmentVariable("MIZZE_LIVE_V9_ENVELOPE"));
        var request=serializer.Deserialize<Dictionary<string,object>>(File.ReadAllText(Environment.GetEnvironmentVariable("MIZZE_LIVE_V9_REQUEST")));
        Set("MzRequest",null);Set("MzKeyHash",(string)request["keyHash"]);Set("MzDeviceHash",(string)request["deviceHash"]);Set("MzLicenseNonce",(string)request["nonce"]);Set("MzRequestStarted",Time.Now);
        Run("MzCheckSignedLease",json);Check((bool)Run("MzAuthorized"),"actual production direct V9 response verifies in final menu bytecode");
        Check(Get<float>("MzLeaseDeadline")<=Time.Now+30&&(string)Run("MzBrandLabel")=="MIZZE × ĐÔNG NHẬT","live lease and owner branding match new client");
        Run("MzCheckSignedLease",json);Check(!(bool)Run("MzAuthorized"),"same production proof cannot be replayed after nonce consumption");
        Console.WriteLine("PASS: live production direct V9 signature, branding, lifetime and replay checks inside actual IFix VM.");
    }
    static void NativeIncidentChecks(string[] args)
    {
        int before=Checks;Run("get_UIModelRole");Driver=UnityEngine.GameObject.Find("__mizze_driver").Added;
        string envelopeFile=Environment.GetEnvironmentVariable("MIZZE_INCIDENT_ENVELOPE"),requestFile=Environment.GetEnvironmentVariable("MIZZE_INCIDENT_REQUEST");
        if(String.IsNullOrEmpty(envelopeFile)||String.IsNullOrEmpty(requestFile))throw new InvalidOperationException("Provide private incident fixture paths; never package HAR or user identifiers.");
        string raw=File.ReadAllText(envelopeFile);var serializer=new JavaScriptSerializer();var envelope=serializer.Deserialize<Dictionary<string,object>>(raw);var input=serializer.Deserialize<Dictionary<string,object>>(File.ReadAllText(requestFile));
        Set("MzKeyHash",(string)input["keyHash"]);Set("MzDeviceHash",(string)input["deviceHash"]);Set("MzLicenseNonce",(string)input["nonce"]);Set("MzRequest",null);
        Check((string)envelope["kid"]!=(string)Run("MzLicenseKeyId"),"captured response uses a different signing identity from owner release");
        byte[] payload=Convert.FromBase64String((string)envelope["payload"]),signature=Convert.FromBase64String((string)envelope["signature"]);
        Check(!(bool)Run("MzVerifyLeaseSignature",payload,signature),"captured foreign-server RSA signature rejected by actual owner bytecode");
        SubmitSigned(raw);Check(!(bool)Run("MzAuthorized")&&Get<float>("MzLeaseDeadline")==0,"captured foreign proof cannot authorize even at configured owner endpoint with matched request hashes/nonce");
        Set("MzLicenseNonce",(string)input["nonce"]);envelope["kid"]=(string)Run("MzLicenseKeyId");SubmitSigned(serializer.Serialize(envelope));
        Check(!(bool)Run("MzAuthorized")&&Get<float>("MzLeaseDeadline")==0,"relabeling only captured key ID cannot defeat signature verification");
        var rogue=UnityWebRequest.Put("https://genztool.site/v10/lease",new byte[0]);rogue.method="POST";int sent=UnityWebRequest.Requests.Count;Run("MzStartRequest",rogue,1);
        Check(rogue.Disposed&&UnityWebRequest.Requests.Count==sent&&Get<UnityWebRequest>("MzRequest")==null,"captured replacement endpoint blocked before transmission by original URL guard");
        Set("MzNextRefresh",100000f);Frame(EventType.Repaint);Check(BadgeVisible(),"untrusted response rejection preserves native menu");
        File.WriteAllText(Path.Combine(Path.GetDirectoryName(args[0]),"native-incident-checks.json"),serializer.Serialize(new {checks=Checks-before,actualOwnerVm=true,capturedForeignSignatureRejected=true,relabelledKidRejected=true,foreignEndpointBlocked=true,menuKeptVisible=true,privateValuesLogged=false,untrustedBytecodeExecuted=false,modifiedClientBypassFixed=false,deviceVerified=false}));
        Console.WriteLine("PASS: incident "+(Checks-before)+" checks; actual HAR response/foreign identity rejected by owner verifier; endpoint blocked; no private values logged. Does not prevent replacement of the entire verifier.");
    }
    static string SignaturePatchPath;
    static void NativeSessionChecks(string[] args)
    {
        int before=Checks;Run("get_UIModelRole");Driver=GameObject.Find("__mizze_driver").Added;
        Set("MzChooseLanguage",false);Set("MzKeyHash",new string('a',64));Set("MzRequest",null);Time.Now=10;
        foreach(int status in new[]{0,408,429,500,503}){
            PendingSignature();SubmitSigned(SignedEnvelope(SignaturePayload(),args[0]));
            float deadline=Get<float>("MzLeaseDeadline");Set("MzOpen",true);Set("MzOpenAnim",1f);Set("MzTab",1);
            Run("MzBeginRead");Check((bool)Run("MzAuthorized"),"background refresh does not deactivate signed session");
            var request=Get<UnityWebRequest>("MzRequest");request.responseCode=status;request.isDone=true;request.downloadHandler=new DownloadHandler{text="untrusted error body"};Run("MzLicensePoll");
            Check((bool)Run("MzAuthorized")&&Get<float>("MzLeaseDeadline")==deadline,"transient HTTP preserves only original signed deadline: "+status);
            Check(request.Disposed&&Get<UnityWebRequest>("MzRequest")==null&&Get<string>("MzLicenseNonce")=="","transient response releases request and consumes failed challenge");
            Frame(EventType.Repaint);Check(BadgeVisible()&&Get<bool>("MzOpen")&&Get<int>("MzTab")==1,"refresh failure preserves launcher, open menu and selected tab");
            Time.Now=deadline;Check(!(bool)Run("MzAuthorized"),"transport outage cannot extend session past signed deadline");
            Set("MzNextRefresh",Time.Now+100);Frame(EventType.Repaint);Check(!BadgeVisible()&&GUI.Calls.Any(d=>d.Text=="MIZZE")&&Get<bool>("MzOpen")&&Get<int>("MzTab")==1,"expired session shows access screen and remembers selected tab without authorizing");
            Run("MzLeaseTransportFailure");Check(!(bool)Run("MzAuthorized")&&Get<float>("MzLeaseDeadline")==deadline,"repeated failures cannot mint offline grace");
            Time.Now+=1;
        }
        PendingSignature();SubmitSigned(SignedEnvelope(SignaturePayload(),args[0]));float original=Get<float>("MzLeaseDeadline");
        Run("MzBeginRead");var stuck=Get<UnityWebRequest>("MzRequest");Time.Now+=8;Run("MzLicensePoll");
        Check(stuck.Disposed&&Get<UnityWebRequest>("MzRequest")==null&&(bool)Run("MzAuthorized")&&Get<float>("MzLeaseDeadline")==original,"watchdog clears stuck request without extending valid lease");
        int sent=UnityWebRequest.Requests.Count;Run("MzLicensePoll");Check(UnityWebRequest.Requests.Count==sent,"transport retries respect backoff");
        Time.Now+=5;Run("MzLicensePoll");var retry=Get<UnityWebRequest>("MzRequest");Check(retry!=null&&UnityWebRequest.Requests.Count==sent+1,"retry starts fresh challenge after backoff");
        var payload=SignaturePayload();retry.responseCode=200;retry.isDone=true;retry.downloadHandler=new DownloadHandler{text=SignedEnvelope(payload,args[0])};Run("MzLicensePoll");
        Check((bool)Run("MzAuthorized")&&Get<float>("MzLeaseDeadline")>original,"only valid new signed response renews session");
        foreach(int status in new[]{401,403}){
            PendingSignature();SubmitSigned(SignedEnvelope(SignaturePayload(),args[0]));Run("MzBeginRead");var denied=Get<UnityWebRequest>("MzRequest");denied.responseCode=status;denied.isDone=true;Run("MzLicensePoll");
            Check(!(bool)Run("MzAuthorized")&&Get<float>("MzLeaseDeadline")==0,"explicit server denial revokes valid session immediately: "+status);
        }
        PendingSignature();SubmitSigned(SignedEnvelope(SignaturePayload(),args[0]));Run("MzBeginRead");
        var bad=SignaturePayload();bad["deviceHash"]=new string('b',64);SubmitSigned(SignedEnvelope(bad,args[0]));
        Check(!(bool)Run("MzAuthorized"),"wrong device signed response cannot retain prior session");
        PendingSignature();var fractional=SignaturePayload();fractional["issuedAt"]=1791633600000.5d;SubmitSigned(SignedEnvelope(fractional,args[0]));
        Check(!(bool)Run("MzAuthorized"),"fractional signed timestamps are rejected");
        Set("MzLeaseDeadline",100000f);Time.Now=Single.NaN;Check(!(bool)Run("MzAuthorized"),"invalid monotonic clock fails closed");Time.Now=200;
        File.WriteAllText(Path.Combine(Path.GetDirectoryName(args[0]),"native-session-checks.json"),new JavaScriptSerializer().Serialize(new{checks=Checks-before,actualVm=true,offlineGrace=false,unchangedServerProtocol=true,deviceVerified=false}));
        Console.WriteLine("PASS: session "+(Checks-before)+" checks; bounded signed lease, retry, UI continuity and denial/tamper rejection.");
    }
    static Dictionary<string,object> SignaturePayload()
    {
        return new Dictionary<string,object>{{"v",9},{"aud","mizze-th-license-v9"},{"keyHash",Get<string>("MzKeyHash")},
            {"deviceHash",Get<string>("MzDeviceHash")},{"nonce",Get<string>("MzLicenseNonce")},{"issuedAt",1791633600000L},{"expiresAt",1791633630000L},{"maxDevices",2}};
    }
    static void SubmitSigned(string json,int status=200,float elapsed=0)
    {
        var request=UnityWebRequest.Put((string)Run("MzLicenseApi"),new byte[0]);request.method="POST";
        Run("MzStartRequest",request,1);Time.Now+=elapsed;request.responseCode=status;request.downloadHandler=new DownloadHandler {text=json};request.isDone=true;Run("MzLicensePoll");
    }
    static void PendingSignature(){Set("MzLicenseNonce",Guid.NewGuid().ToString("N"));Set("MzLeaseDeadline",0f);}
    static void NativeR149SignatureChecks(string[] args)
    {
        int before=Checks;SignaturePatchPath=args[0];Run("get_UIModelRole");Driver=GameObject.Find("__mizze_driver").Added;Frame(EventType.Repaint);
        Set("MzKeyHash",new string('a',64));Set("MzRequest",null);Time.Now=10;
        byte[] message=Encoding.UTF8.GetBytes("cross-platform RSA-3072 SHA-256 test");byte[] signed=TestSigner(args[0]).SignData(message,System.Security.Cryptography.CryptoConfig.MapNameToOID("SHA256"));
        Check((bool)Run("MzVerifyLeaseSignature",message,signed),"RSA-3072 signature from platform crypto verifies inside actual IFix VM");
        string retired=Environment.GetEnvironmentVariable("MIZZE_RETIRED_TEST_SIGNER_FILE");
        if(!String.IsNullOrEmpty(retired)){using(var old=new System.Security.Cryptography.RSACryptoServiceProvider()){old.PersistKeyInCsp=false;old.FromXmlString(File.ReadAllText(retired));Check(!(bool)Run("MzVerifyLeaseSignature",message,old.SignData(message,System.Security.Cryptography.CryptoConfig.MapNameToOID("SHA256"))),"retired operator signing key cannot verify inside new client");}}
        int pow=OfflineMonoBigInteger.ModPowCalls;
        foreach(int index in new[]{0,1,31,100,200,383}){byte[] bad=(byte[])signed.Clone();bad[index]^=1;Check(!(bool)Run("MzVerifyLeaseSignature",message,bad),"signature corruption rejected at byte "+index);}
        Check(!(bool)Run("MzVerifyLeaseSignature",message,new byte[383])&&!(bool)Run("MzVerifyLeaseSignature",message,new byte[385]),"signature length must exactly match pinned RSA modulus");
        Check(!(bool)Run("MzVerifyLeaseSignature",Encoding.UTF8.GetBytes("tampered"),signed),"changed payload rejected");
        var pub=TestSigner(args[0]).ExportParameters(false);Check(!(bool)Run("MzVerifyLeaseSignature",message,pub.Modulus),"signature integer equal to modulus rejected before modular reduction");
        Check(Get<bool>("MzVerifierReady")&&OfflineMonoBigInteger.ModPowCalls>pow,"lazy verifier caches reflection handles and public key");
        PendingSignature();var valid=SignaturePayload();SubmitSigned(SignedEnvelope(valid,args[0]));
        Check((bool)Run("MzAuthorized")&&Get<int>("MzDeviceLimit")==2&&Get<string>("MzLicenseNonce")=="","valid server-signed proof authorizes this request and consumes nonce");
        SubmitSigned(SignedEnvelope(valid,args[0]));Check(!(bool)Run("MzAuthorized"),"already consumed nonce cannot be replayed");
        foreach(string field in new[]{"v","aud","keyHash","deviceHash","nonce","issuedAt","expiresAt","maxDevices"}){
            PendingSignature();var wrong=SignaturePayload();wrong[field]=field=="v"?(object)10:field=="issuedAt"?(object)0:field=="expiresAt"?(object)1791634200001L:field=="maxDevices"?(object)51:(object)"wrong";
            SubmitSigned(SignedEnvelope(wrong,args[0]));Check(!(bool)Run("MzAuthorized"),"cryptographically signed but wrongly bound/limited proof rejected: "+field);
        }
        PendingSignature();var envelope=new JavaScriptSerializer().Deserialize<Dictionary<string,object>>(SignedEnvelope(SignaturePayload(),args[0]));envelope["kid"]="other-key";
        SubmitSigned(new JavaScriptSerializer().Serialize(envelope));Check(!(bool)Run("MzAuthorized"),"different signing identity rejected");
        PendingSignature();SubmitSigned(Record(Get<string>("MzDeviceHash")));Check(!(bool)Run("MzAuthorized"),"legacy unsigned JSON cannot authorize even when all old fields look valid");
        PendingSignature();SubmitSigned(SignedEnvelope(SignaturePayload(),args[0]),200,31);Check(!(bool)Run("MzAuthorized"),"delayed response cannot renew a stale challenge");
        foreach(int status in new[]{403,429,503}){PendingSignature();SubmitSigned(SignedEnvelope(SignaturePayload(),args[0]),status);Check(!(bool)Run("MzAuthorized"),"HTTP error cannot activate even with a signed response body: "+status);}
        PendingSignature();Set("MzCanClaim",true);Run("MzBeginRead");var outgoing=Get<UnityWebRequest>("MzRequest");
        Check(outgoing!=null&&outgoing.Method=="POST"&&outgoing.Headers["Content-Type"]=="application/json"&&outgoing.Url=="https://144.79.172.172/v9/lease","native client uses the pinned current HTTPS JSON POST endpoint");
        var requestBody=new JavaScriptSerializer().Deserialize<Dictionary<string,object>>(outgoing.Body);Check(requestBody.Count==4&&(bool)requestBody["claim"]&&((string)requestBody["nonce"]).Length==32&&!requestBody.ContainsKey("v")&&!requestBody.ContainsKey("release"),"outgoing proof request contains current hash/device/claim and fresh nonce only");
        outgoing.Dispose();Set("MzRequest",null);
        PendingSignature();SubmitSigned(SignedEnvelope(SignaturePayload(),args[0]));
        Set("MzChooseLanguage",false);Set("MzOpen",true);Set("MzOpenAnim",1f);Set("MzTab",0);Set("MzTabAnim",0f);Set("MzLanguage",0);
        Get<bool[]>("MzSwitch")[0]=true;Get<float[]>("MzSwitchAnim")[0]=1;Frame(EventType.Repaint);
        Check(GUI.Calls.Any(d=>d.Rect.width==36&&d.Rect.height==18&&d.Color.b>.85f&&d.Color.r>.80f&&d.Color.g>.80f),"enabled switch uses the silver track");
        Check(GUI.Calls.Any(d=>d.Rect.width==12&&d.Rect.height==12&&d.Color.r<.15f&&d.Color.g<.15f),"enabled toggle has a small dark contrast thumb");
        Check(GUI.Calls.Any(d=>d.Texture==Get<Texture2D>("MzBadgeTexture")&&d.Rect.width==76&&d.Radius==38),"smaller supplied image launcher is actually clipped round");
        NativePng(Path.Combine(Path.GetDirectoryName(args[0]),"native-r149-esp-ui.png"));
        Check((bool)Run("MzBrandValid")&&GUI.Calls.Any(d=>d.Text=="MZ"),"owner branding integrity remains valid with the compact MZ rail");
        Set("MzTab",1);Set("MzTabAnim",1f);Frame(EventType.Repaint);NativePng(Path.Combine(Path.GetDirectoryName(args[0]),"native-r1435-aim-ui.png"));
        Get<float[]>("MzScroll")[1]=264;Get<float[]>("MzScrollTarget")[1]=264;Set("MzHeadChance",46);Set("MzFov",338f);Set("MzRange",500f);Frame(EventType.Repaint);NativePng(Path.Combine(Path.GetDirectoryName(args[0]),"native-r1435-aim-detail.png"));Get<float[]>("MzScroll")[1]=0;Get<float[]>("MzScrollTarget")[1]=0;
        Set("MzBrandState",-1);Check(!(bool)Run("MzAuthorized")&&Get<float>("MzLeaseDeadline")==0,"branding integrity failure revokes an existing signed session");Set("MzBrandState",0);
        PendingSignature();SubmitSigned(SignedEnvelope(SignaturePayload(),args[0]));

        Set("MzTab",2);Set("MzTabAnim",2f);Set("MzLanguage",1);Frame(EventType.Repaint);NativePng(Path.Combine(Path.GetDirectoryName(args[0]),"native-r149-key-ui.png"));
        Set("MzVerifierReady",false);OfflineLicenseTypeBridge.Unavailable=true;
        PendingSignature();SubmitSigned(SignedEnvelope(SignaturePayload(),args[0]));Check(!(bool)Run("MzAuthorized"),"missing optional game crypto fails closed with no unsigned fallback");
        Frame(EventType.Repaint);Check(!BadgeVisible()&&GUI.Calls.Any(d=>d.Text=="MIZZE"),"missing crypto keeps the access screen usable");OfflineLicenseTypeBridge.Unavailable=false;
        File.WriteAllText(Path.Combine(Path.GetDirectoryName(args[0]),"native-r149-signature-checks.json"),new JavaScriptSerializer().Serialize(new {checks=Checks-before,actualVm=true,rsa3072=true,strictSignatureLength=true,nonceDeviceAndKeyBinding=true,unsignedFallback=false,optionalCryptoFailureKeepsMenu=true,privateKeyIncludedInClient=false,deviceVerified=false}));
        Console.WriteLine("PASS: R14.9 "+(Checks-before)+" signature checks; actual RSA/SHA256, corruption, pinned identity, nonce/device/key binding, lifetime, HTTP failures, no unsigned fallback and optional-crypto isolation.");
    }
}
