using System;
using System.IO;
using UnityEngine;
using SimpleJSON;
namespace COW.GamePlay {
 public partial class SceneEditBoxSelectTool {
  public static string MzStateKey,MzStatePendingKey,MzStateLast;
  public static string MzStatePath(){return Path.Combine(Application.persistentDataPath,"HDOAN.menu-state.json");}
  public static bool MzStateKeyValid(string key){
   if(String.IsNullOrEmpty(key)||key.Length<8||key.Length>128)return false;
   for(int i=0;i<key.Length;i++){char c=key[i];if(!((c>='0'&&c<='9')||(c>='A'&&c<='Z')||(c>='a'&&c<='z')||c=='-'||c=='_'))return false;}return true;
  }
  public static string MzStateRead(){
   try{string path=MzStatePath();if(!File.Exists(path))return null;var info=new FileInfo(path);if(info.Length<=0||info.Length>4096)return null;
    JSONNode node=JSONNode.Parse(File.ReadAllText(path));if(node==null||!node.IsObject||!node["version"].IsNumber||(node["version"].AsInt!=1&&node["version"].AsInt!=2))return null;
    string key=null,settings=node["settings"].IsString?node["settings"].Value:null;if(settings!=null&&settings.Length>180)return null;
    if(!String.IsNullOrEmpty(settings)){PlayerPrefs.SetString(MzSettingsKey(),settings);MzPrefsDirty=true;MzSettingsLoad();}
    MzStateKey=key;return key;
   }catch(Exception){return null;}
  }
  public static void MzStateWrite(){
   try{if(!MzInitialized)return;string settings=MzSettingsSnapshot();if(settings==null||settings.Length>180)return;
    string json="{\"version\":2,\"settings\":\""+settings+"\"}";if(json==MzStateLast)return;
    string path=MzStatePath(),tmp=path+".tmp";File.WriteAllText(tmp,json);if(File.Exists(path))File.Delete(path);File.Move(tmp,path);MzStateLast=json;
   }catch(Exception){}
  }
  public static void MzStateForgetKey(){MzStateKey=null;MzStatePendingKey=null;MzStateLast=null;try{File.Delete(MzStatePath());}catch(Exception){}}
 }
}
