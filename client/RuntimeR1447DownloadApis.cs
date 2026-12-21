using System.Collections.Generic;
namespace COW {
 public struct DownloadResourceDouble {public int Recipe;public int Part;}
 public partial class UIModelAvatar {
  public static Dictionary<int,List<DownloadResourceDouble>> MissingRecipes=new Dictionary<int,List<DownloadResourceDouble>>();
  public static void GetRecipeResID(int recipe,ref List<DownloadResourceDouble> missing,bool skipDownloadedCheck,bool needAll){List<DownloadResourceDouble> value;if(MissingRecipes.TryGetValue(recipe,out value))missing.AddRange(value);}
 }
 public class UIModelOptionalDownload {
  public int Requests,ReadChecks;public bool AllMode,InGame,Manual;public List<DownloadResourceDouble> Requested=new List<DownloadResourceDouble>();
  public bool NeedDownloadRes(DownloadResourceDouble id){ReadChecks++;return !UIModelAvatar.Ready;}
  public void DownloadMutileRes(List<DownloadResourceDouble> resources,bool all,bool ingame,bool manual){Requests++;AllMode=all;InGame=ingame;Manual=manual;Requested=new List<DownloadResourceDouble>(resources);}
 }
}
namespace GCommon {public partial class UIModelManager {public static COW.UIModelOptionalDownload OptionalDownloads=new COW.UIModelOptionalDownload();}}
