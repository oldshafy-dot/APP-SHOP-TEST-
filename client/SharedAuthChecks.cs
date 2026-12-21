using System;using System.IO;using System.Linq;using System.Web.Script.Serialization;using UnityEngine;using UnityEngine.Networking;
unsafe static partial class MizzeRuntimeTest {
 static void PairResponse(int status,string data,string date="Sat, 10 Oct 2026 12:00:00 GMT"){
  var request=Get<UnityWebRequest>("MzPairRequest");Check(request!=null,"direct pair request exists");request.responseCode=status;request.downloadHandler=new DownloadHandler{text=data};request.Date=date;request.isDone=true;Run("MzLicensePoll");
 }
 static string PairRecord(string device=null,int maximum=1,bool enabled=true,bool mapped=false,bool first=false,long activation=0,long end=1791637200000L){
  string body="{\"protocol\":9,\"credentialMode\":2,\"enabled\":"+(enabled?"true":"false")+",\"createdAt\":1791600000000,\"expiresAt\":"+end+",\"maxDevices\":"+maximum;
  if(first)body+=",\"timeMode\":\"firstUse\",\"durationMs\":3600000,\"activatedAt\":"+activation;
  if(device!=null)body+=",\"devices\":{\""+device+"\":{\"version\":1,\"claimedAt\":1791633600000"+(mapped?",\"slot\":1":"")+"}}";
  if(mapped)body+=",\"directVersion\":1,\"directSlots\":{\"1\":\""+device+"\"}";
  return body+"}";
 }
 static void PairLogin(string key="ABCDEFGH23456789",string password="PasswordMixed234"){
  Run("MzFirebaseLogin",key);Check(Get<int>("MzPairLoginStep")==2&&Get<UnityWebRequest>("MzPairRequest")==null,"bot key accepted and password requested before network");
  Run("MzFirebaseLogin",password);Check(Get<int>("MzPairLoginStep")==0&&Get<string>("MzPairInputKey")==null,"password step clears plaintext input");
 }
 static void SharedAuthChecks(string[] args){
  int before=Checks;Time.Now=10;Run("MzEnsure");Driver=GameObject.Find("__mizze_driver").Added;
  Check(!(bool)Run("MzAuthorized"),"shared client starts locked");Frame(EventType.Repaint);Check(GUI.Calls.Any(d=>d.Text=="Nhập key"),"single login screen shown");
  Run("MzFirebaseLogin","bad");Check(Get<int>("MzAuthMode")==0&&Get<UnityWebRequest>("MzPairRequest")==null,"invalid short key rejected locally");
  var v=new JavaScriptSerializer().Deserialize<System.Collections.Generic.Dictionary<string,string>>(File.ReadAllText(Path.Combine(Path.GetDirectoryName(args[0]),"bot-hash-vector.json")));
  Check((string)Run("MzPairCredentialHash",v["key"],v["password"])==v["hash"],"actual IFix hash matches unchanged Telegram bot JS framing");
  Check((string)Run("MzPairCredentialHash","  "+v["key"].ToLowerInvariant()+"  ",v["password"])==v["hash"],"key normalization matches bot while password preserves case");
  Check((string)Run("MzPairCredentialHash",v["key"],v["password"].ToUpperInvariant())!=v["hash"],"password remains case sensitive");
  PairLogin(v["key"],v["password"]);var req=Get<UnityWebRequest>("MzPairRequest");
  Check(req.Method=="GET"&&req.Url=="https://vghgfhf-7000b-default-rtdb.firebaseio.com/licensesV9/"+v["hash"]+".json","pair reads existing bot branch directly over Firebase HTTPS");
  Check(Get<UnityWebRequest>("MzFirebaseRequest")==null,"pair does not require Auth users or VPS API");
  string device=Get<string>("MzPairDevice");Check(device==(string)Run("MzHash","mizze-ifix-device-v1:"+SystemInfo.deviceUniqueIdentifier),"device ID matches existing V9 binding");
  PairResponse(403,"{}");Check(!(bool)Run("MzAuthorized"),"wrong pair or unpublished Rules cannot unlock");
  PairLogin();PairResponse(200,PairRecord(device));Check((bool)Run("MzAuthorized"),"existing legacy bot-bound device works without moving data");
  Set("MzOpen",true);Set("MzOpenAnim",1f);Set("MzTab",2);Frame(EventType.Repaint);Check(GUI.Calls.Any(d=>d.Text=="KEY MIZZE"),"verified account panel works for pair");
  NativePng(Path.Combine(Path.GetDirectoryName(args[0]),"MIZZE-PAIR-ACCOUNT.png"));
  Time.Now+=10;Run("MzLicensePoll");PairResponse(200,PairRecord(device,1,false));Check(!(bool)Run("MzAuthorized"),"bot disable revokes next direct refresh");
  PairLogin();PairResponse(200,PairRecord(null,1,true,false,true,0,0));req=Get<UnityWebRequest>("MzPairRequest");Check(req.Method=="PATCH"&&req.Body=="{\"activatedAt\":{\".sv\":\"timestamp\"}}"&&!(bool)Run("MzAuthorized"),"first use starts Firebase server timestamp without granting access");
  PairResponse(200,"{}");PairResponse(200,PairRecord(null,1,true,false,true,1791633600000L,0));req=Get<UnityWebRequest>("MzPairRequest");Check(req.Method=="PUT"&&req.Url.EndsWith("/expiresAt.json")&&req.Body=="1791637200000","expiry is fixed to server activation plus unchanged bot duration");
  PairResponse(200,"1791637200000");PairResponse(200,PairRecord(null,1,true,false,true,1791633600000L));req=Get<UnityWebRequest>("MzPairRequest");Check(req.Method=="PATCH"&&req.Body.Contains("devices/"+device)&&req.Body.Contains("directSlots/1")&&req.Body.Contains("\"directVersion\":1")&&!(bool)Run("MzAuthorized"),"claim couples V9 device and quota slot, never grants before reread");
  PairResponse(200,"{}");PairResponse(200,PairRecord(device,1,true,true,true,1791633600000L));Check((bool)Run("MzAuthorized")&&Get<float>("MzPairDeadline")<=Time.Now+30,"fresh pair authorizes only its server-confirmed device for bounded lease");
  Run("MzPairCheck",PairRecord(null,1,true,false,true,1791633600000L),Date);Check(!(bool)Run("MzAuthorized")&&Get<UnityWebRequest>("MzPairRequest")==null,"bot reset does not silently let running old device reclaim");
  PairLogin();PairResponse(200,PairRecord(new string('b',64),1,true,true));Check(!(bool)Run("MzAuthorized")&&Get<UnityWebRequest>("MzPairRequest")==null&&Get<string>("MzLicenseMessage").Contains("đủ số thiết bị"),"occupied quota refuses another device locally");
  PairLogin();PairResponse(200,PairRecord(new string('b',64)));Check(!(bool)Run("MzAuthorized")&&Get<string>("MzLicenseMessage").Contains("ID máy khác"),"unknown device remains denied instead of accepting somebody else binding");
  PairLogin();PairResponse(200,PairRecord(device,1,true,true));Check((bool)Run("MzAuthorized"),"valid mapped device recovers");float deadline=Get<float>("MzPairDeadline");Time.Now=deadline;Check(!(bool)Run("MzAuthorized"),"offline timeout cannot extend direct lease");
  PairLogin();PairResponse(200,PairRecord(device,1,true,true,end:1791633599000L));Check(!(bool)Run("MzAuthorized"),"expired record cannot unlock");
  PairLogin();PairResponse(200,PairRecord(device),"");Check(!(bool)Run("MzAuthorized"),"missing server Date fails closed");
  PairLogin();req=Get<UnityWebRequest>("MzPairRequest");Time.Now+=16;Run("MzLicensePoll");Check(req.Disposed&&Get<UnityWebRequest>("MzPairRequest")==null&&!(bool)Run("MzAuthorized"),"stuck direct request times out and closes access");
  PairLogin();req=Get<UnityWebRequest>("MzPairRequest");string m="MZF-ABCDEF0123456789ABCDEF0123456789ABCD";Run("MzFirebaseLogin",m);Check(req.Disposed&&Get<UnityWebRequest>("MzPairRequest")==null&&Get<int>("MzAuthMode")==1&&Get<string>("MzPairHash")==null,"switching to MZF cancels old pair request and clears pair credential");
  FirebaseResponse(200,"{\"idToken\":\""+new string('a',160)+"\",\"localId\":\"fixtureUid\"}");FirebaseResponse(200,FirebaseRecord(Get<string>("MzFirebaseDevice")));Check((bool)Run("MzAuthorized"),"existing MZF Auth flow still works in same bytes");
  PairLogin();Check(!(bool)Run("MzAuthorized")&&Get<string>("MzFirebaseToken")==null,"switching back to pair revokes previous MZF session");
  Run("MzSharedLogout");Check(Get<int>("MzAuthMode")==0&&Get<string>("MzPairHash")==null&&Get<string>("MzPairInputKey")==null&&Get<UnityWebRequest>("MzPairRequest")==null&&!(bool)Run("MzAuthorized"),"logout clears both authorization paths and plaintext input");
  Frame(EventType.Repaint);NativePng(Path.Combine(Path.GetDirectoryName(args[0]),"MIZZE-PAIR-LOGIN.png"));
  Check(!UnityWebRequest.Requests.Any(x=>x.Url.Contains("144.79.172.172")||x.Url.Contains("/v9/lease")),"all observed login traffic uses Firebase without API/Caddy");
  Console.WriteLine("PASS: shared direct login "+(Checks-before)+" actual IFix VM checks; unchanged bot pair, no API/Caddy, MZF retained.");
 }
}
