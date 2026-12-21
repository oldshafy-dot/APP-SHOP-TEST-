using System;using System.Reflection;using UnityEngine;
namespace COW.GamePlay {public partial class SceneEditBoxSelectTool {
public static int MzAutoCoverState;public static Array MzAutoHits;public static MethodInfo MzAutoRaycast;public static PropertyInfo MzAutoHitCollider,MzAutoHitDistance;public static object[] MzAutoRayArgs;
        public static bool MzAimVisible(Player local,Player target,Vector3 origin,Vector3 point) {return MzAimTrace(local,target,origin,point,true);}
        public static bool MzAimCoverTrigger(Collider collider) {
            var go=collider==null?null:collider.gameObject;if(go==null)return false;
            Type helperType=MzNativeType("COW.GamePlay.HitDetectColliderHelper");object helper=helperType==null?null:MzInvokeOptional(go,"GetComponentInParent",new object[]{helperType});
            if(helper==null&&helperType!=null)helper=MzInvokeOptional(go,"GetComponent",new object[]{helperType});
            if(helper!=null&&(System.Object.Equals(MzInvokeOptional(helper,"IsIceWall",null),true)||System.Object.Equals(MzInvokeOptional(helper,"IsSpaceShield",null),true)||System.Object.Equals(MzInvokeOptional(helper,"IsArcShield",null),true)||System.Object.Equals(MzInvokeOptional(helper,"IsWeaponShield",null),true)||System.Object.Equals(MzInvokeOptional(helper,"IsShield",null),true)))return true;
            Type iceWall=MzNativeType("COW.GamePlay.LevelIceWall");return iceWall!=null&&MzObjectAlive(MzInvokeOptional(go,"GetComponentInParent",new object[]{iceWall}));
        }
        public static bool MzAimTrace(Player local,Player target,Vector3 origin,Vector3 point,bool cover) {
            MzAutoCoverState=15;if(local==null||target==null)return false;var root=target.RootTransform;if(root==null)return false;
            Vector3 delta=point-origin;float distance=Vector3.Distance(point,origin);
            if(!MzPoint(origin)||!MzPoint(point)||!MzFinite(distance)||distance<=.001f)return false;
            try {
            if(MzAutoRaycast==null){
                var assembly=typeof(Collider).Assembly;var physics=assembly.GetType("UnityEngine.Physics");var hitType=assembly.GetType("UnityEngine.RaycastHit");var query=assembly.GetType("UnityEngine.QueryTriggerInteraction");
                if(physics==null||hitType==null||query==null)return false;
                var method=physics.GetMethod("RaycastNonAlloc",BindingFlags.Public|BindingFlags.Static,null,new Type[]{typeof(Vector3),typeof(Vector3),hitType.MakeArrayType(),typeof(float),typeof(int),query},null);if(method==null)return false;
                MzAutoHitCollider=hitType.GetProperty("collider");MzAutoHitDistance=hitType.GetProperty("distance");if(MzAutoHitCollider==null||MzAutoHitDistance==null)return false;
                MzAutoHits=Array.CreateInstance(hitType,16);MzAutoRayArgs=new object[6];MzAutoRayArgs[2]=MzAutoHits;MzAutoRayArgs[4]=-5;MzAutoRayArgs[5]=Enum.ToObject(query,1);MzAutoRaycast=method;
            }
            MzAutoCoverState=3;MzAutoRayArgs[4]=cover?-1:-5;MzAutoRayArgs[5]=Enum.ToObject(MzAutoRaycast.GetParameters()[5].ParameterType,cover?2:1);
            Array.Clear(MzAutoHits,0,16);MzAutoRayArgs[0]=origin;MzAutoRayArgs[1]=Vector3.Normalize(delta);MzAutoRayArgs[3]=distance;
            int count=(int)MzAutoRaycast.Invoke(null,MzAutoRayArgs);
            if(count<0||count>=16){MzAutoCoverState=15;return false;}float wall=distance+1,targetAt=distance+1;
            for(int i=0;i<count;i++){
                object hit=MzAutoHits.GetValue(i);var collider=MzAutoHitCollider.GetValue(hit,null) as Collider;float at=Convert.ToSingle(MzAutoHitDistance.GetValue(hit,null));if(collider==null||!MzFinite(at)||at<0){MzAutoCoverState=15;return false;}
                var transform=collider.transform;if(transform==null){MzAutoCoverState=15;return false;}
                if(cover){object trigger=MzInvokeOptional(collider,"get_isTrigger",null);if(!(trigger is bool)){MzAutoCoverState=15;return false;}if((bool)trigger&&!MzAimCoverTrigger(collider))continue;}
                var localRoot=local.RootTransform;var localObject=local.gameObject;
                if(collider==local.HeadCollider||(localRoot!=null&&transform.IsChildOf(localRoot))||(localObject!=null&&transform.IsChildOf(localObject.transform)))continue;
                var targetObject=target.gameObject;bool own=collider==target.HeadCollider||transform.IsChildOf(root)||(targetObject!=null&&transform.IsChildOf(targetObject.transform));
                if(own){if(at<targetAt)targetAt=at;}else if(at<wall)wall=at;
            }
            return wall>distance||targetAt<wall;
            }catch(Exception){MzAutoCoverState=15;return false;}
            finally{if(MzAutoHits!=null)Array.Clear(MzAutoHits,0,MzAutoHits.Length);}
        }
}}