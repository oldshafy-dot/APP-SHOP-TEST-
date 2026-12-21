using System;
using System.IO;
using System.Linq;
using UnityEngine;
using COW;
using COW.GamePlay;
using GarenaMSDK;
unsafe static partial class MizzeRuntimeTest
{
    static void NativeR1420Checks(string[] args)
    {
        int before=Checks;Run("get_UIModelRole");Driver=GameObject.Find("__mizze_driver").Added;Time.Now=100;Set("MzKeyHash",new string('a',64));Set("MzRequestStarted",100f);
        PendingSignature();var p=SignaturePayload();long issued=Convert.ToInt64(p["issuedAt"]);p["licenseExpiresAt"]=issued+30L*86400000;p["activatedAt"]=issued;
        SubmitSigned(SignedEnvelope(p,args[0]));Check((bool)Run("MzAuthorized"),"signed lifetime proof authorizes ordinary bounded session");
        float lease=Get<float>("MzLeaseDeadline");string text=(string)Run("MzKeyTimeText");Check(text.Contains("30 ngày"),"menu displays full key duration, not session TTL");
        Time.Now+=2;string next=(string)Run("MzKeyTimeText");Check(next!=text&&next.Contains("29 ngày"),"key lifetime counts down from monotonic clock");
        Check((string)Run("MzKeyTimeText")==next,"time label is reused within second");Set("MzLanguage",1);Set("MzKeyTimeLabel",null);Check(((string)Run("MzKeyTimeText")).StartsWith("Key left:"),"English duration label");
        Time.Now=lease;Check(!(bool)Run("MzAuthorized"),"displaying long key lifetime cannot extend signed session");
        Run("MzReject","test rejection");Check(Get<double>("MzKeyRemainingAtGrant")==0,"rejection clears displayed signed metadata");
        foreach(string name in new[]{"licenseExpiresAt","activatedAt"}){
            Time.Now=100;Set("MzKeyHash",new string('a',64));Set("MzRequestStarted",100f);PendingSignature();p=SignaturePayload();p["licenseExpiresAt"]=issued+86400000;p["activatedAt"]=issued;p[name]=-1;
            SubmitSigned(SignedEnvelope(p,args[0]));Check(!(bool)Run("MzAuthorized"),"negative signed key metadata rejected: "+name);
        }
        PendingSignature();p=SignaturePayload();p["licenseExpiresAt"]=issued+1;p["activatedAt"]=0;SubmitSigned(SignedEnvelope(p,args[0]));Check(!(bool)Run("MzAuthorized"),"key expiry cannot be shorter than lease expiry");
        PendingSignature();p=SignaturePayload();SubmitSigned(SignedEnvelope(p,args[0]));Check((bool)Run("MzAuthorized")&&Get<double>("MzKeyRemainingAtGrant")==0,"old API proof remains compatible without inventing license lifetime");
        File.WriteAllText(Path.Combine(Path.GetDirectoryName(args[0]),"native-r1420-checks.json"),new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(new{checks=Checks-before,actualVm=true,guestResetRemoved=true,deviceVerified=false}));
        Console.WriteLine("PASS: R14.20 "+(Checks-before)+" checks; signed key duration display,session boundary,and key metadata validation.");
    }
}
