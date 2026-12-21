// Offline native doubles, excluded from the production IFix build.
using System;
using System.Collections.Generic;
using UnityEngine;
namespace GCommon {public class UDPClientMessageBase {}}
namespace message
{
    public class LKOEEILAPBN {public Vector3 Direction;}
    internal class JIIDLNKDKAG {public static Action BeforePack;public static LKOEEILAPBN CDJAHHKBCHB(Vector3 value){if(BeforePack!=null)BeforePack();return new LKOEEILAPBN {Direction=value};}}
    public class HPOCOJPALHC:GCommon.UDPClientMessageBase
    {
        public uint HMGPJFPFGNN;public float GNPBFALIAEL,ICKJEAHHHLC,FPFNFHNPGOE;
        public LKOEEILAPBN AEJMGOHJGCG;public string MPHBIGHHMEB;public byte NHELICKJIAD;
    }
}
namespace COW.GamePlay
{
    public struct HMGPJFPFGNN
    {
        public uint Value;public static uint BFPOOEPICCJ(HMGPJFPFGNN value){return value.Value;}
    }
    public partial class Player
    {
        public uint HitFlyId=123;public float HitFlyGravity=-50;public Transform RuntimeCamera;
        public HMGPJFPFGNN PlayerID {get{return new HMGPJFPFGNN {Value=HitFlyId};}}
        public Transform GetRuntimeMainCameraTransform(){return RuntimeCamera;}
        public float get_FallingGravity(){return HitFlyGravity;}
    }
}
namespace UnityEngine
{
    public partial class Object
    {
        public static Object TestMap;public static Object FindObjectOfType(Type type,bool includeInactive){return TestMap!=null&&type.IsInstanceOfType(TestMap)?TestMap:null;}
    }
}
namespace COW
{
    public class UIMapContentController:UnityEngine.Object
    {
        public bool m_HasLocalMapMarkRealPos;public Vector3 m_LocalMapMarkRealPos;public MapMarker m_LocalMapMarkController;
    }
    public class MapMarker {public Vector3 m_pos;}
    public static partial class GameFacade
    {
        public static bool HitFlyAccept=true,HitFlyThrow,HitFlyAutoMove;public static int HitFlySends;
        public static uint LastHitFlyCode;public static byte LastHitFlyOption;public static bool LastHitFlyCache;
        public static message.HPOCOJPALHC LastHitFlyMessage;
        public static bool Send(uint code,GCommon.UDPClientMessageBase value,byte option,bool cache)
        {
            HitFlySends++;LastHitFlyCode=code;LastHitFlyOption=option;LastHitFlyCache=cache;LastHitFlyMessage=(message.HPOCOJPALHC)value;
            if(HitFlyThrow)throw new Exception("send failed");
            if(HitFlyAccept&&HitFlyAutoMove){Local.PhysXOverride=5;Local.transform.position=Local.transform.position+new Vector3(0,2,1);}
            return HitFlyAccept;
        }
    }
    public class ClientInGameChatMessage {public uint PlayerID;public string MessageContent,SendTime;}
    public class UIModelInGameChat
    {
        public List<ClientInGameChatMessage> All=new List<ClientInGameChatMessage>(),Team=new List<ClientInGameChatMessage>();
        public List<ClientInGameChatMessage> GetAllMessageList(){return All;}
        public List<ClientInGameChatMessage> GetAllTeamChatMessageList(){return Team;}
    }
}
namespace GCommon
{
    public partial class UIModelManager
    {
        public static COW.UIModelInGameChat ChatModel=new COW.UIModelInGameChat();
        public object GetModel(Type type){return type==typeof(COW.UIModelInGameChat)?ChatModel:GetCosmeticModel(type);}
    }
}
