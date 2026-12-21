using System.Collections.Generic;
namespace COW {public partial class UIModelWeaponSkinUpgrader {
 public static Dictionary<uint,List<DownloadResourceDouble>> SkinFiles=new Dictionary<uint,List<DownloadResourceDouble>>();
 public List<DownloadResourceDouble> GetNeedDownloadResListBySkinId(uint id){List<DownloadResourceDouble> v;return SkinFiles.TryGetValue(id,out v)?v:new List<DownloadResourceDouble>();}
}}
