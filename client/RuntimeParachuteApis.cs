using System;
// Offline doubles only; this file is never part of the production patch.
namespace COW
{
    public static partial class GameFacade {public static bool BattleRoyale;public static bool IsBattleRoyale(){return BattleRoyale;}}
}
namespace COW.GamePlay
{
    public partial class Player
    {
        public bool OnBoard,SkySurfing,SkyDiving,Parachuting;
        public int PhysXOverride=-1;
        public global::FMMPPDGAMIJ GetPhysXState(){return (global::FMMPPDGAMIJ)(PhysXOverride>=0?PhysXOverride:OnBoard?3:Parachuting?2:SkySurfing||SkyDiving?4:0);}
        public UnityEngine.Quaternion GetAimRotation(){return UnityEngine.Vector3.Distance(LastRotation.Direction,new UnityEngine.Vector3())>0?LastRotation:UnityEngine.Quaternion.LookRotation(new UnityEngine.Vector3(0,0,1));}
        public bool get_IsOnBoard(){return OnBoard;}
        public bool get_IsSkySurfing(){return SkySurfing;}
        public bool get_IsSkyDiving(){return SkyDiving;}
        public bool get_IsParachuting(){return Parachuting;}
    }
    public partial class PlayerAttributes
    {
        private float[] chuteExtra=new float[3];
        public bool FailChuteGet,FailChuteSet,FailChuteSetAfterWrite,IgnoreChuteBonus;
        public int ChuteWrites;
        public Action ChuteTotalRead;
        public float SurfBase=10,DiveBase=20,ChuteBase=5;
        float ReadChute(int i){if(FailChuteGet)throw new Exception("test get unavailable");return chuteExtra[i];}
        void WriteChute(int i,float v){if(FailChuteSet)throw new Exception("test set unavailable");chuteExtra[i]=v;ChuteWrites++;if(FailChuteSetAfterWrite)throw new Exception("test post assignment failure");}
        public float ExtraSkySurfingMaxHSpeed {get{return ReadChute(0);}set{WriteChute(0,value);}}
        public float ExtraSkyDivingMaxHSpeed {get{return ReadChute(1);}set{WriteChute(1,value);}}
        public float ExtraParachutingMaxVSpeed {get{return ReadChute(2);}set{WriteChute(2,value);}}
        public float GetSkySurfingMaxHSpeed(){if(ChuteTotalRead!=null)ChuteTotalRead();return SurfBase+(IgnoreChuteBonus?0:ReadChute(0));}
        public float GetSkyDivingMaxHSpeed(){if(ChuteTotalRead!=null)ChuteTotalRead();return DiveBase+(IgnoreChuteBonus?0:ReadChute(1));}
        public float GetParachutingMaxVSpeed(){if(ChuteTotalRead!=null)ChuteTotalRead();return ChuteBase+(IgnoreChuteBonus?0:ReadChute(2));}
    }
}
public enum FMMPPDGAMIJ {Walking=0,Falling=1,Parachuting=2,OnBoard=3,SkyDiving=4}
