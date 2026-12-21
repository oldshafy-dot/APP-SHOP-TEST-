using System.Collections.Generic;
namespace COW {
 public class CSSharedItemData {public string Name;public string get_name(){return Name;}}
 public class CSSharedItemDataManager:GCommon.SingletonModule<CSSharedItemDataManager> {public Dictionary<uint,CSSharedItemData> Items=new Dictionary<uint,CSSharedItemData>();public CSSharedItemData FindCSSharedItemDataById(uint id){CSSharedItemData d;return Items.TryGetValue(id,out d)?d:null;}}
}
