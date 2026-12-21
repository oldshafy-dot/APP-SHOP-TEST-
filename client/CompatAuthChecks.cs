using System;using System.IO;using System.Linq;using UnityEngine;using UnityEngine.Networking;
unsafe static partial class MizzeRuntimeTest {
 static void CompatAuthChecks(string[] args){
  int before=Checks;Time.Now=10;Run("MzEnsure");Driver=GameObject.Find("__mizze_driver").Added;
  PairLogin();string device=Get<string>("MzPairDevice");
  string actual=File.ReadAllText(Path.Combine(Path.GetDirectoryName(args[0]),"emulator-array-record.json")).Replace(new string('1',64),device);
  PairResponse(200,actual,DateTime.UtcNow.ToString("R"));Check((bool)Run("MzAuthorized"),"actual RTDB REST array response authenticates matching device");
  string other=new string('b',64);
  string full=PairRecord(other,1,true,true).Replace("\"directSlots\":{\"1\":\""+other+"\"}","\"directSlots\":[null,\""+other+"\"]");
  PairLogin();PairResponse(200,full);Check(!(bool)Run("MzAuthorized")&&Get<UnityWebRequest>("MzPairRequest")==null&&Get<string>("MzLicenseMessage").Contains("đủ số thiết bị"),"array occupied slot cannot be mistaken for empty slot");
  PairLogin();PairResponse(200,full.Replace("\"maxDevices\":1","\"maxDevices\":2"));var req=Get<UnityWebRequest>("MzPairRequest");Check(req!=null&&req.Body.Contains("directSlots/2")&&req.Body.Contains("\"slot\":2"),"array first slot occupied selects available second slot");
  string dense=PairRecord(device,1,true,true).Replace("\"directSlots\":{\"1\":\""+device+"\"}","\"directSlots\":[null,\""+device+"\"]");
  PairLogin();PairResponse(200,dense);Check((bool)Run("MzAuthorized"),"existing dense array binding authorizes");
  PairLogin();PairResponse(200,PairRecord(device,1,true,true));Check((bool)Run("MzAuthorized"),"object slot representation remains supported");
  string partial=PairRecord(device,1,true,true).Replace(",\"slot\":1","").Replace(",\"directSlots\":{\"1\":\""+device+"\"}","");
  PairLogin();PairResponse(200,partial);Check((bool)Run("MzAuthorized"),"legacy matching binding accepted when partial migration marker lacks allocation metadata");
  PairLogin();PairResponse(200,PairRecord(device));Check((bool)Run("MzAuthorized"),"unchanged old V9 binding accepted without resetting device");
  PairLogin();PairResponse(200,partial.Replace("\"version\":1","\"version\":2"));Check(!(bool)Run("MzAuthorized"),"invalid original device protocol is still rejected");
  PairLogin();PairResponse(200,partial.Replace("\"enabled\":true","\"enabled\":false"));Check(!(bool)Run("MzAuthorized"),"legacy compatibility cannot bypass disabled key");
  PairLogin();PairResponse(200,partial.Replace("1791637200000","1791633599000"));Check(!(bool)Run("MzAuthorized"),"legacy compatibility cannot bypass expiration");
  PairLogin();PairResponse(200,PairRecord(other));Check(!(bool)Run("MzAuthorized")&&Get<UnityWebRequest>("MzPairRequest")==null&&Get<string>("MzLicenseMessage").Contains("ID máy khác"),"another existing device is not silently replaced");
  PairLogin();PairResponse(200,PairRecord(device,1,true,true).Replace("\"slot\":1","\"slot\":50").Replace("\"1\":\""+device+"\"","\"50\":\""+device+"\""));Check((bool)Run("MzAuthorized"),"sparse historic slot index does not reject authoritative existing device");
  Run("MzSharedLogout");Console.WriteLine("PASS: compatibility "+(Checks-before)+" actual IFix VM checks, including raw Firebase array response and preserved old binding.");
 }
}
