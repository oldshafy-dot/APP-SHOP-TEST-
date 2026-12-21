using System;using System.IO;using System.Linq;using UnityEngine;using UnityEngine.Networking;
unsafe static partial class MizzeRuntimeTest {
 static void FirebaseResponse(int status,string data,string date="Sat, 10 Oct 2026 12:00:00 GMT") {var req=Get<UnityWebRequest>("MzFirebaseRequest");Check(req!=null,"request exists");req.responseCode=status;req.downloadHandler=new DownloadHandler{text=data};req.Date=date;req.isDone=true;Run("MzLicensePoll");}
 static string FirebaseRecord(string device,bool enabled=true,long expiry=1791637200000L){return "{\"enabled\":"+(enabled?"true":"false")+",\"expiresAt\":"+expiry+",\"deviceHash\":"+(device==null?"null":"\""+device+"\"")+"}";}
 static void FirebaseDirectChecks(string[] args){
  int before=Checks;Time.Now=10;Run("MzEnsure");Driver=GameObject.Find("__mizze_driver").Added;
  Check(!(bool)Run("MzAuthorized"),"cold boot requires key, never authorizes from defaults");Frame(EventType.Repaint);Check(GUI.Calls.Any(d=>d.Text=="MIZZE"),"locked client shows Mizora key panel");
  Check((string)Run("MzFirebaseOrigin")=="https://vghgfhf-7000b-default-rtdb.firebaseio.com","client uses requested Firebase project");
  Run("MzFirebaseLogin","bad");Check(!(bool)Run("MzAuthorized")&&Get<UnityWebRequest>("MzFirebaseRequest")==null,"invalid key rejected without network");
  string key="MZF-ABCDEF0123456789ABCDEF0123456789ABCD";Run("MzFirebaseLogin",key);var req=Get<UnityWebRequest>("MzFirebaseRequest");Check(req.Method=="POST"&&req.Url.StartsWith("https://identitytoolkit.googleapis.com/v1/accounts:signInWithPassword?key="),"direct Firebase Auth HTTPS login");Check(req.Body.Contains((string)Run("MzHash",key)+"@keys.mizze.invalid"),"client derivation matches admin-issued Auth account");
  FirebaseResponse(400,"{}");Check(!(bool)Run("MzAuthorized"),"failed Auth cannot unlock");
  Run("MzFirebaseLogin",key);FirebaseResponse(200,"{\"idToken\":\""+new string('a',160)+"\",\"localId\":\"fixtureUid\"}");req=Get<UnityWebRequest>("MzFirebaseRequest");Check(req.Method=="GET"&&req.Url.StartsWith("https://vghgfhf-7000b-default-rtdb.firebaseio.com/mizzeDirectLicenses/fixtureUid.json?auth="),"reads only signed-in key UID with its Firebase token");
  FirebaseResponse(200,FirebaseRecord(null));req=Get<UnityWebRequest>("MzFirebaseRequest");Check(req.Method=="PUT"&&req.Url.Contains("/fixtureUid/deviceHash.json?auth=")&&!(bool)Run("MzAuthorized"),"unbound key sends isolated device claim without granting access");
  FirebaseResponse(200,"\"saved\"");Check(Get<UnityWebRequest>("MzFirebaseRequest").Method=="GET","claim must be re-read before authorization");
  string device=Get<string>("MzFirebaseDevice");FirebaseResponse(200,FirebaseRecord(device));Check((bool)Run("MzAuthorized")&&Get<float>("MzFirebaseDeadline")<=55,"valid own device grants at most 45 seconds");
  Set("MzOpen",true);Set("MzOpenAnim",1f);Set("MzTab",2);Frame(EventType.Repaint);Check(GUI.Calls.Any(d=>d.Text=="KEY MIZZE")&&GUI.Calls.Any(d=>d.Text=="KEY"),"new key tab and account page rendered");NativePng(Path.Combine(Path.GetDirectoryName(args[0]),"MIZORA-FIREBASE-KEY.png"));
  Run("MzFirebaseCheckRecord",FirebaseRecord("another-device"),"Sat, 10 Oct 2026 12:00:00 GMT");Check(!(bool)Run("MzAuthorized"),"other device binding revokes access");
  Run("MzFirebaseCheckRecord",FirebaseRecord(device,false),"Sat, 10 Oct 2026 12:00:00 GMT");Check(!(bool)Run("MzAuthorized"),"admin disabled key rejected");
  Run("MzFirebaseCheckRecord",FirebaseRecord(device,true,1791633599000L),"Sat, 10 Oct 2026 12:00:00 GMT");Check(!(bool)Run("MzAuthorized"),"expired key rejected using server Date rather than device clock");
  Run("MzFirebaseCheckRecord",FirebaseRecord(device),"Sat, 10 Oct 2026 12:00:00 GMT");Check((bool)Run("MzAuthorized"),"valid record recovers");Time.Now=56;Check(!(bool)Run("MzAuthorized"),"offline elapsed lease cannot authorize");
  Run("MzFirebaseCheckRecord",FirebaseRecord(null),"Sat, 10 Oct 2026 12:00:00 GMT");Check(!(bool)Run("MzAuthorized")&&Get<UnityWebRequest>("MzFirebaseRequest")==null,"admin reset does not let running old device automatically reclaim");
  Run("MzFirebaseLogin",key);Set("MzFirebaseStarted",0f);Run("MzLicensePoll");Check(!(bool)Run("MzAuthorized")&&Get<UnityWebRequest>("MzFirebaseRequest")==null,"transport timeout fails closed and disposes request");
  Run("MzFirebaseLogout");Check(Get<string>("MzFirebaseKey")==null&&Get<string>("MzFirebaseToken")==null,"logout clears token and key from memory");Frame(EventType.Repaint);NativePng(Path.Combine(Path.GetDirectoryName(args[0]),"MIZORA-FIREBASE-LOGIN.png"));
  Console.WriteLine("PASS: Mizora Firebase "+(Checks-before)+" VM checks; direct auth, binding, expiry, revocation, timeout and key UI. Live project setup not verified.");
 }
}
