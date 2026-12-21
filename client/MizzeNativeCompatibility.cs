using System;
using System.Reflection;
using UnityEngine;
namespace COW.GamePlay
{
    public partial class SceneEditBoxSelectTool
    {
        // These APIs are optional. Keeping their MethodInfo descriptors out of
        // the patch's eager extern table lets the existing R14.23 UI bootstrap
        // load even when an iOS build cannot resolve a newer gameplay binding.
        public static MethodInfo MzAimRotationRead,MzAimSlerp;
        public static float MzRotationBindAfter;
        public static object[] MzNativeNoArgs,MzSlerpArgs;
        public static bool MzSoftRotation(Player local,Vector3 direction,float amount)
        {
            try{
                if(MzNativeNoArgs==null)MzNativeNoArgs=new object[0];
                if(MzAimRotationRead==null||MzAimSlerp==null){
                    float now=Time.realtimeSinceStartup;if(now<MzRotationBindAfter)return false;MzRotationBindAfter=now+2;
                    var read=typeof(Player).GetMethod("GetAimRotation",new Type[0]);
                    var blend=typeof(Quaternion).GetMethod("Slerp",new Type[]{typeof(Quaternion),typeof(Quaternion),typeof(float)});
                    if(read==null||blend==null||read.ReturnType!=typeof(Quaternion)||blend.ReturnType!=typeof(Quaternion))return false;
                    MzAimRotationRead=read;MzAimSlerp=blend;
                }
                var current=(Quaternion)MzAimRotationRead.Invoke(local,MzNativeNoArgs);
                float norm=current.x*current.x+current.y*current.y+current.z*current.z+current.w*current.w;
                if(!MzFinite(norm)||norm<.0001f)return false;
                if(MzSlerpArgs==null)MzSlerpArgs=new object[3];
                MzSlerpArgs[0]=current;MzSlerpArgs[1]=Quaternion.LookRotation(direction);MzSlerpArgs[2]=amount;
                var rotation=(Quaternion)MzAimSlerp.Invoke(null,MzSlerpArgs);
                if(!MzFinite(rotation.x)||!MzFinite(rotation.y)||!MzFinite(rotation.z)||!MzFinite(rotation.w))return false;
                local.SetAimRotation(rotation,true);return true;
            }catch(Exception){return false;}
        }
    }
}
