using System;using System.IO;using System.Linq;using UnityEngine;using UnityEngine.Networking;
unsafe static partial class MizzeRuntimeTest {
 static void AuthTick(float seconds){Time.Now+=seconds;Run("MzLicensePoll");}
 static void AuthMzfLogin(){Run("MzFirebaseLogin","MZF-ABCDEF0123456789ABCDEF0123456789ABCD");FirebaseResponse(200,"{\"idToken\":\""+new string('a',160)+"\",\"localId\":\"fixtureUid\"}");FirebaseResponse(200,FirebaseRecord(Get<string>("MzFirebaseDevice")));}
 static void AuthColdBootChecks(string[] args,bool pair){
  int before=Checks;Time.Now=0;PlayerPrefs.Saved["Mizze.Firebase.SavedLogin.v1"]=File.ReadAllText(Path.Combine(Path.GetDirectoryName(args[0]),pair?"COLD-PAIR-PREF.txt":"COLD-MZF-PREF.txt"));
  Run("MzEnsure");Check(!(bool)Run("MzAuthorized"),"fresh VM with saved preference stays locked until verified");
  if(pair){Check(Get<int>("MzAuthMode")==2&&Get<UnityWebRequest>("MzPairRequest")!=null&&!Get<bool>("MzPairCanClaim"),"fresh VM automatically reads saved pair without keyboard or claim");PairResponse(200,PairRecord(Get<string>("MzPairDevice")));}
  else {Check(Get<int>("MzAuthMode")==1&&Get<UnityWebRequest>("MzFirebaseRequest")!=null&&!Get<bool>("MzFirebaseClaim"),"fresh VM automatically authenticates saved MZF without keyboard or claim");FirebaseResponse(200,"{\"idToken\":\""+new string('a',160)+"\",\"localId\":\"fixtureUid\"}");FirebaseResponse(200,FirebaseRecord(Get<string>("MzFirebaseDevice")));}
  Check((bool)Run("MzAuthorized")&&Get<TouchScreenKeyboard>("MzFirebaseKeyboard")==null,"cold boot completes online login without key re-entry");
  Console.WriteLine("PASS: cold boot "+(pair?"pair ":"MZF ")+(Checks-before)+" actual IFix VM checks in a new process.");
 }
 static void AuthRecoveryChecks(string[] args){
  int before=Checks;Time.Now=10;Run("MzEnsure");Driver=GameObject.Find("__mizze_driver").Added;
  string storage=(string)Run("MzAuthStorageKey");Check(!PlayerPrefs.Saved.ContainsKey(storage),"empty preferences do not grant or invent a login");
  PairLogin();Check(!PlayerPrefs.Saved.ContainsKey(storage),"unverified pair is never persisted");
  string device=Get<string>("MzPairDevice");PairResponse(200,PairRecord(device));
  string stored=PlayerPrefs.Saved[storage];File.WriteAllText(Path.Combine(Path.GetDirectoryName(args[0]),"COLD-PAIR-PREF.txt"),stored);Check(stored=="2|"+Get<string>("MzPairHash")+"|"+device&&!stored.Contains("PasswordMixed234")&&!stored.Contains("ABCDEFGH23456789"),"persist only device-bound pair proof after server confirmation, no raw password/key");
  int writes=PlayerPrefs.Flushes;float deadline=Get<float>("MzPairDeadline");AuthTick(10);var req=Get<UnityWebRequest>("MzPairRequest");PairResponse(503,"{}");
  Check(req.Disposed&&Get<UnityWebRequest>("MzPairRequest")==null&&(bool)Run("MzAuthorized")&&Get<float>("MzPairDeadline")==deadline,"503 disposes refresh while preserving only the original verified lease");
  Check(Get<string>("MzLicenseMessage").Contains("HTTP 503")&&Get<bool>("MzAuthRetry"),"transient failure gives explicit status and schedules recovery");
  AuthTick(1);Check(Get<UnityWebRequest>("MzPairRequest")==null,"backoff avoids busy-loop requests");AuthTick(1);Check(Get<UnityWebRequest>("MzPairRequest")!=null,"backoff automatically retries without key input");PairResponse(200,PairRecord(device));
  Check((bool)Run("MzAuthorized")&&Get<int>("MzAuthFailures")==0&&PlayerPrefs.Flushes==writes,"successful retry clears failure count without rewriting unchanged credentials");
  Run("MzSharedReset");Run("MzLicenseInit");Check(Get<int>("MzAuthMode")==2&&Get<UnityWebRequest>("MzPairRequest")!=null&&!(bool)Run("MzAuthorized")&&!Get<bool>("MzPairCanClaim"),"restart restores pair proof but requires online confirmation and cannot reclaim a reset device");
  PairResponse(200,PairRecord(device));Check((bool)Run("MzAuthorized"),"restored valid pair enters without key/password entry");
  Run("MzSharedReset");Run("MzLicenseInit");PairResponse(200,PairRecord(null));Check(!(bool)Run("MzAuthorized")&&Get<UnityWebRequest>("MzPairRequest")==null&&!Get<bool>("MzAuthRetry"),"auto-login cannot reattach a removed device");
  Run("MzAuthRestore");PairResponse(200,PairRecord(device,enabled:false));Check(!(bool)Run("MzAuthorized")&&!Get<bool>("MzAuthRetry"),"cached key cannot bypass disabled state");
  Run("MzAuthRestore");PairResponse(200,PairRecord(device,end:1791633599000L));Check(!(bool)Run("MzAuthorized"),"cached key cannot bypass expiry");
  Run("MzAuthRestore");req=Get<UnityWebRequest>("MzPairRequest");AuthTick(16);Check(req.Disposed&&Get<UnityWebRequest>("MzPairRequest")==null&&! (bool)Run("MzAuthorized")&&Get<string>("MzLicenseMessage").Contains("TIMEOUT"),"independent watchdog releases a stuck request and busy state");
  AuthTick(2);PairResponse(0,"{}");AuthTick(5);PairResponse(429,"{}");Check(!Get<bool>("MzAuthRetry")&&Get<UnityWebRequest>("MzPairRequest")==null&&Get<string>("MzLicenseMessage").Contains("thử lại"),"three initial transport failures stop spinning and expose manual retry");
  int count=UnityWebRequest.Requests.Count;AuthTick(100);Check(UnityWebRequest.Requests.Count==count,"paused initial login does not restart itself indefinitely");
  Frame(EventType.Repaint);Check(GUI.Calls.Any(x=>x.Text=="Thử lại key đã lưu"),"failed saved login has a retry button without requiring plaintext credentials");NativePng(Path.Combine(Path.GetDirectoryName(args[0]),"MIZZE-AUTOLOGIN-RETRY.png"));
  var retryRect=GUI.Calls.First(x=>x.Text=="Thử lại key đã lưu").Rect;Click(retryRect.x+retryRect.width/2,retryRect.y+retryRect.height/2);Check(Get<UnityWebRequest>("MzPairRequest")!=null,"saved retry button starts the request through real GUI input");PairResponse(200,PairRecord(device));Check((bool)Run("MzAuthorized"),"manual saved-key retry recovers");
  AuthTick(10);PairResponse(401,"{}");Check(!(bool)Run("MzAuthorized")&&!Get<bool>("MzAuthRetry")&&Get<string>("MzLicenseMessage").Contains("HTTP 401"),"permission denial immediately revokes and reports Rules/auth, never retains a lease");
  Run("MzAuthRestore");PairResponse(200,PairRecord(device));deadline=Get<float>("MzPairDeadline");AuthTick(10);PairResponse(500,"{}");Time.Now=deadline+1;Check(!(bool)Run("MzAuthorized"),"retries never extend an offline lease beyond its server-confirmed bound");
  Run("MzAuthRestore");req=Get<UnityWebRequest>("MzPairRequest");AuthTick(61);Check(req.Disposed&&!Get<bool>("MzAuthRetry")&&Get<string>("MzLicenseMessage").Contains("60 giây"),"whole-attempt watchdog bounds even a suspended multi-stage login");
  PlayerPrefs.Saved[storage]="2|"+new string('a',64)+"|"+new string('b',64);Run("MzSharedReset");Run("MzLicenseInit");Check(Get<int>("MzAuthMode")==0&&!PlayerPrefs.Saved.ContainsKey(storage),"copied proof from another device is discarded");
  PlayerPrefs.Saved[storage]="broken";Run("MzLicenseInit");Check(Get<int>("MzAuthMode")==0&&!PlayerPrefs.Saved.ContainsKey(storage),"corrupt saved record cannot authorize or stick the UI");
  PairLogin();PlayerPrefs.FailSave=true;PairResponse(200,PairRecord(device));Check((bool)Run("MzAuthorized")&&Get<string>("MzLicenseMessage").Contains("chưa lưu"),"local storage failure does not break a valid online login");PlayerPrefs.FailSave=false;
  Run("MzSharedLogout");Check(!PlayerPrefs.Saved.ContainsKey(storage)&&! (bool)Run("MzAuthHasSaved"),"explicit logout deletes saved credentials");
  AuthMzfLogin();File.WriteAllText(Path.Combine(Path.GetDirectoryName(args[0]),"COLD-MZF-PREF.txt"),PlayerPrefs.Saved[storage]);Check((bool)Run("MzAuthorized")&&PlayerPrefs.Saved[storage].StartsWith("1|MZF-"),"MZF key is saved after successful Auth plus device record verification");
  Run("MzSharedReset");Run("MzLicenseInit");Check(Get<int>("MzAuthMode")==1&&Get<UnityWebRequest>("MzFirebaseRequest").Method=="POST"&&!Get<bool>("MzFirebaseClaim")&&!(bool)Run("MzAuthorized"),"MZF restart reauthenticates without restoring old token/deadline or claiming rights");
  FirebaseResponse(200,"{\"idToken\":\""+new string('a',160)+"\",\"localId\":\"fixtureUid\"}");FirebaseResponse(200,FirebaseRecord(null));Check(!(bool)Run("MzAuthorized")&&Get<UnityWebRequest>("MzFirebaseRequest")==null,"MZF auto-login also cannot reclaim a removed binding");
  AuthMzfLogin();deadline=Get<float>("MzFirebaseDeadline");AuthTick(20);req=Get<UnityWebRequest>("MzFirebaseRequest");req.error="SSL certificate error";FirebaseResponse(0,"{}");Check(Get<string>("MzLicenseMessage").Contains("TLS")&&(bool)Run("MzAuthorized")&&Get<float>("MzFirebaseDeadline")==deadline,"MZF TLS failure reports transport category without extending or instantly destroying a valid lease");
  AuthTick(2);FirebaseResponse(401,"{}");Check(Get<UnityWebRequest>("MzFirebaseRequest").Method=="POST"&&Get<bool>("MzAuthRefreshTried"),"MZF 401 refreshes credentials once");
  FirebaseResponse(200,"{\"idToken\":\""+new string('a',160)+"\",\"localId\":\"fixtureUid\"}");FirebaseResponse(401,"{}");Check(!Get<bool>("MzAuthRetry")&&Get<UnityWebRequest>("MzFirebaseRequest")==null&&!(bool)Run("MzAuthorized"),"repeated MZF 401 surfaces a hard failure instead of an auth loop");
  AuthMzfLogin();Run("MzFirebaseCheckRecord",FirebaseRecord(Get<string>("MzFirebaseDevice")),"");Check(!(bool)Run("MzAuthorized"),"missing Date cannot authorize the MZF cached path");
  Run("MzSharedLogout");Run("MzLicenseInit");Check(Get<int>("MzAuthMode")==0&&Get<UnityWebRequest>("MzFirebaseRequest")==null,"logout persists through restart");
  PairLogin();req=Get<UnityWebRequest>("MzPairRequest");PairResponse(200,PairRecord(device));AuthTick(10);req=Get<UnityWebRequest>("MzPairRequest");Time.Now+=16;Frame(EventType.Repaint);Check(req.Disposed&&Get<UnityWebRequest>("MzPairRequest")==null,"real GUI repaint drives stuck-request recovery before rendering");
  Run("MzSharedLogout");Check(!UnityWebRequest.Requests.Any(x=>x.Url.Contains("144.79.172.172")||x.Url.Contains("/v9/lease")),"recovery introduces no API/Caddy dependency");
  Console.WriteLine("PASS: auth recovery "+(Checks-before)+" actual IFix VM checks: retry, watchdog, persistence, revocation, expiry, MZF refresh, UI and local storage failures.");
 }
}
