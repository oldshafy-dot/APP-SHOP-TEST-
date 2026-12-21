// Offline test doubles only. Not compiled into production bytes.
namespace GarenaMSDK
{
    public enum AccountPlatform {None=0,Guest=4,Facebook=3}
    public class GarenaMSDKMgr:UnityEngine.Component
    {
        public static GarenaMSDKMgr Current;
        public static GarenaMSDKMgr Instance {get{return Current;}}
        public AccountPlatform Platform {get;set;}
        public AccountPlatform LoginPlatform {get;set;}
        public string GuestOpenID {get;set;}
        public int ResetCalls;
        public bool Fail;
        public void ResetGuest(){if(Fail)throw new System.Exception("test SDK failure");ResetCalls++;GuestOpenID=null;}
    }
}
