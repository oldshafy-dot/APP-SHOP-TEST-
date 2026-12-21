using System;using UnityEngine;
namespace COW.GamePlay {public partial class SceneEditBoxSelectTool {
 public static bool MzAuthorized(){return true;}
 public static void MzLicenseInit(){MzLanguageInit();MzChooseLanguage=false;MzOpen=true;MzOpenAnim=1;MzTab=0;MzUiHidden=false;MzEmbeddedRightsNotice=MzRightsNotice();MzEmbeddedRightsContextNotice=MzRightsContextNotice();MzLicenseMessage="HDOAN · Menu không key";MzStateRead();MzSettingsLoad();}
 public static void MzLicensePoll(){}
 public static bool MzAuthHex(string value,int size){if(value==null||value.Length!=size)return false;for(int i=0;i<value.Length;i++){char c=value[i];if(!((c>='0'&&c<='9')||(c>='a'&&c<='f')))return false;}return true;}
}}
