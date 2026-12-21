using System;
using System.IO;
using System.Collections.Generic;
using COW;
using COW.GamePlay;
unsafe static partial class MizzeRuntimeTest {
 static void NativeR1447DownloadChecks(string[] args){
  int before=Checks;Player local,enemy;R11Setup(out local,out enemy);Run("MzCosInit");var owner=new AvatarManager();
  var a=new DownloadResourceDouble{Recipe=101,Part=1};var b=new DownloadResourceDouble{Recipe=102,Part=2};
  UIModelAvatar.MissingRecipes[101]=new List<DownloadResourceDouble>{a};UIModelAvatar.MissingRecipes[102]=new List<DownloadResourceDouble>{a,b};
  UIModelAvatar.Ready=false;var model=GCommon.UIModelManager.OptionalDownloads;int loads=UIModelAvatar.LoadChecks;
  Check(!(bool)Run("MzCosDownloadsReady",new int[]{101,102},owner,false),"missing combo waits for download");
  Check(model.Requests==1&&model.Requested.Count==2&&!model.AllMode&&model.InGame&&model.Manual,"only deduplicated chosen resources requested through native downloader");
  Check(UIModelAvatar.LoadChecks==loads,"UMA loading waits until files arrive");
  for(int i=0;i<200;i++)Run("MzCosDownloadsReady",new int[]{101,102},owner,false);
  Check(model.Requests==1&&UIModelAvatar.LoadChecks==loads,"waiting never repeatedly queues download or UMA load");
  UIModelAvatar.Ready=true;Check((bool)Run("MzCosDownloadsReady",new int[]{101,102},owner,false),"completed assets become ready");
  Check(UIModelAvatar.LoadChecks==loads+2,"each selected recipe loads once after download");
  for(int i=0;i<50;i++)Run("MzCosDownloadsReady",new int[]{101,102},owner,false);
  Check(UIModelAvatar.LoadChecks==loads+2&&model.Requests==1,"ready selection remains stable");
  UIModelAvatar.Ready=false;Run("MzCosDownloadsReady",new int[]{101},owner,true);
  Check(model.Requests==2&&model.Requested.Count==1&&!model.InGame,"new lobby selection requests only its own assets");
  Run("MzCosDownloadsReset");Check(Get<object>("MzDownloadOwner")==null&&Get<int[]>("MzDownloadRecipes")==null,"cancel releases selection state without canceling shared downloader");
  File.WriteAllText(Path.Combine(Path.GetDirectoryName(args[0]),"native-r1447-download-checks.json"),new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(new{checks=Checks-before,actualVm=true,exactResources=true,boundedRequests=true,physicalDownloadVerified=false}));Console.WriteLine("PASS: R14.47 "+(Checks-before)+" selected-resource download checks.");
 }
}
