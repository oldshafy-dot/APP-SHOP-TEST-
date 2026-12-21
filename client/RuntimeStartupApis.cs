// Offline startup dispatch doubles only. Excluded from the explicit production list.
using System;
using System.Reflection;
namespace IFix
{
    public class ILFixDynamicMethodWrapper
    {
        public static ILFixDynamicMethodWrapper[] wrapperArray;
        public Action<object> Callback;
    }
}
namespace GCommon
{
    public static class IL2CPPOptimize
    {
        public const int StartupSlot=13468;
        public static int PositionOverride=int.MinValue,Lookups;
        public static int GetPositionIndex(MethodBase method)
        {
            Lookups++;
            if(PositionOverride!=int.MinValue)return PositionOverride;
            return method!=null&&method.DeclaringType==typeof(COW.COWGameEntry)&&method.Name=="Update"?StartupSlot:-1;
        }
    }
}
namespace COW
{
    public class COWGameEntry:UnityEngine.MonoBehaviour
    {
        public int NativeUpdates,PatchedUpdates;
        public Action NativeAction;
        public Exception NativeException;
        public void Tick(){Update();}
        private void Update()
        {
            // Simulate normal IFix injection: null redirect falls through to native body.
            var table=IFix.ILFixDynamicMethodWrapper.wrapperArray;
            if(table!=null&&table.Length>GCommon.IL2CPPOptimize.StartupSlot&&table[GCommon.IL2CPPOptimize.StartupSlot]!=null){PatchedUpdates++;table[GCommon.IL2CPPOptimize.StartupSlot].Callback(this);return;}
            NativeUpdates++;if(NativeAction!=null)NativeAction();if(NativeException!=null)throw NativeException;
        }
    }
}
