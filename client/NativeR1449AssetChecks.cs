using System;using System.IO;using System.Collections.Generic;using COW;using COW.GamePlay;
unsafe static partial class MizzeRuntimeTest {static void NativeR1449AssetChecks(string[] args){
 int before=Checks;Player local,enemy;R11Setup(out local,out enemy);Run("MzCosInit");
 var skin=new WeaponSkinData{iID=3000,WeaponID=1};var a=new DownloadResourceDouble{Recipe=3000,Part=1};var b=new DownloadResourceDouble{Recipe=3000,Part=2};
 UIModelWeaponSkinUpgrader.SkinFiles[3000]=new List<DownloadResourceDouble>{a,b,a};UIModelAvatar.Ready=false;
 var model=GCommon.UIModelManager.OptionalDownloads;Check(!(bool)Run("MzSkinAssetsReady",skin),"fist waits for both selected hand resources");
 Check(model.Requests==1&&model.Requested.Count==2&&!model.AllMode,"deduplicated skin resources requested without full pack");
 for(int i=0;i<120;i++)Run("MzSkinAssetsReady",skin);Check(model.Requests==1,"skin wait never repeats download requests");
 Check(Get<string>("MzFistStatus").Contains("2"),"missing hand files are reported to user");
 UIModelAvatar.Ready=true;Check((bool)Run("MzSkinAssetsReady",skin)&&Get<bool>("MzVisualRefreshPending"),"download completion schedules one native visual refresh");
 Set("MzVisualRefreshPending",false);for(int i=0;i<100;i++)Run("MzSkinAssetsReady",skin);Check(!Get<bool>("MzVisualRefreshPending")&&model.Requests==1,"ready skin remains stable without periodic refresh");
 File.WriteAllText(Path.Combine(Path.GetDirectoryName(args[0]),"native-r1449-asset-checks.json"),new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(new{checks=Checks-before,actualVm=true,handAssetRequestsBounded=true,physicalDeviceVerified=false}));Console.WriteLine("PASS: R14.49 "+(Checks-before)+" selected skin asset checks.");
}}
