using System;
using UnityEngine;
// Offline native doubles only; never included in the production patch.
namespace UnityEngine
{
    public enum CollisionFlags {None=0,Sides=1,Above=2,Below=4}
    public class CharacterController:Collider
    {
        public bool Grounded,FailMove,IgnoreMove;public float Floor=-10000;public int Moves;public Vector3 LastMove;
        public bool isGrounded {get{return Grounded;}}
        public CollisionFlags Move(Vector3 motion){
            if(FailMove)throw new InvalidOperationException("test move unavailable");Moves++;LastMove=motion;if(IgnoreMove)return CollisionFlags.None;
            var position=transform.position;position=new Vector3(position.x+motion.x,Math.Max(Floor,position.y+motion.y),position.z+motion.z);transform.position=position;
            if(position.y<=Floor){Grounded=true;return CollisionFlags.Below;}return CollisionFlags.None;
        }
    }
}
namespace COW
{
    public static partial class GameFacade
    {
        public static bool FailAirCap;public static float SurfVertical=40,DiveVertical=50,ChuteVertical=5;
        static float AirCap(float value){if(FailAirCap)throw new InvalidOperationException("test cap unavailable");return value;}
        public static float GetSkySurfingMaxVSpeed(){return AirCap(SurfVertical);}
        public static float GetSkyDivingMaxVSpeed(){return AirCap(DiveVertical);}
        public static float GetParachutingMaxVSpeed(){return AirCap(ChuteVertical);}
    }
}
namespace COW.GamePlay
{
    public partial class Player
    {
        public CharacterController AirController;public bool AirControllerUnavailable;
        public CharacterController get_CharacterController(){if(AirControllerUnavailable)return null;if(AirController==null)AirController=new CharacterController{gameObject=gameObject};return AirController;}
    }
}
