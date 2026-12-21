using System;
using System.Reflection;

namespace COW.GamePlay
{
    public partial class SceneEditBoxSelectTool
    {
        // FFVN / FFMAX: bootstrap on the first main-thread game Update after
        // IFix installs the patch, without waiting for a player or lobby model.
        public static void MzStartupUpdate(object entry)
        {
            MethodInfo original=typeof(COW.COWGameEntry).GetMethod("Update",
                BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.DeclaredOnly);
            if(original==null||original.IsStatic||original.ReturnType!=typeof(void)||original.GetParameters().Length!=0)
                throw new InvalidOperationException("HDOAN: unsupported startup callback");

            Type wrapperType=typeof(COW.COWGameEntry).Assembly.GetType("IFix.ILFixDynamicMethodWrapper");
            FieldInfo wrapperField=wrapperType==null?null:wrapperType.GetField("wrapperArray",BindingFlags.Static|BindingFlags.Public);
            Array table=wrapperField==null?null:wrapperField.GetValue(null) as Array;
            int slot=GCommon.IL2CPPOptimize.GetPositionIndex(original);
            if(table==null||slot<0||slot>=table.Length)
                throw new InvalidOperationException("HDOAN: unsupported startup IFix slot");
            object redirect=table.GetValue(slot);
            if(redirect==null)
                throw new InvalidOperationException("HDOAN: startup redirect is missing");

            // Normal IFix injection falls through to the complete native body when
            // this slot is null. Never clear the table or replace the native body.
            table.SetValue(null,slot);
            try
            {
                try { original.Invoke(entry,null); }
                catch(TargetInvocationException error) { throw error.InnerException??error; }
            }
            finally
            {
                // Menu creation must not replace a native exception or reopen a
                // menu the user already closed. MzEnsure initializes only once.
                try { MzEnsure(); } catch(Exception) {}
                // Success removes this one-shot hook; future Updates are native.
                // Retry only our own unchanged slot; preserve any newer patch.
                if(MzDriver==null&&System.Object.ReferenceEquals(wrapperField.GetValue(null),table)&&table.GetValue(slot)==null)
                    table.SetValue(redirect,slot);
            }
        }
    }
}
