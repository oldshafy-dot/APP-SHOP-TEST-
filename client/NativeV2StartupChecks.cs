// Future integration: execute newly compiled startup hook bytes in the pinned IFix VM.
// This test has no successful license fixture, match, player or lobby-model bootstrap.
using System;
using System.IO;
using System.Linq;
using System.Web.Script.Serialization;
using UnityEngine;
using IFix;
unsafe static partial class MizzeRuntimeTest
{
    static ILFixDynamicMethodWrapper[] V2StartupTable()
    {
        var table=new ILFixDynamicMethodWrapper[GCommon.IL2CPPOptimize.StartupSlot+2];
        table[0]=new ILFixDynamicMethodWrapper {Callback=e=>{throw new Exception("unrelated redirect must not execute");}};
        table[GCommon.IL2CPPOptimize.StartupSlot]=new ILFixDynamicMethodWrapper {Callback=e=>Run("Update",e)};
        table[table.Length-1]=new ILFixDynamicMethodWrapper();
        ILFixDynamicMethodWrapper.wrapperArray=table;return table;
    }
    static Exception V2StartupError(Action action){try{action();return null;}catch(Exception error){return error;}}
    static void NativeV2StartupChecks(string[] args)
    {
        int before=Checks;
        Check(Methods.ContainsKey("Update")&&Methods.ContainsKey("MzStartupUpdate"),"new startup hook and helper exist in this bytecode");
        COW.GameFacade.Match=null;COW.GameFacade.Local=null;COW.GameFacade.m_modelRole=null;
        GCommon.IL2CPPOptimize.PositionOverride=int.MinValue;
        int modelCalls=GCommon.UIModelManager.instance.Calls;
        var table=V2StartupTable();var other=table[0];var last=table[table.Length-1];var entry=new COW.COWGameEntry();
        Check(GameObject.Find("__mizze_driver")==null,"fresh VM has no pre-created menu driver");
        entry.Tick();
        Check(entry.NativeUpdates==1&&entry.PatchedUpdates==1,"early hooked Update preserves exactly one native update");
        var driver=Get<GameObject>("MzDriver");Check(driver!=null&&driver.Persistent&&driver.Added!=null,"real VM MzEnsure creates the persistent menu driver");Driver=driver.Added;
        Check(Get<bool>("MzOpen")&&Get<float>("MzOpenAnim")==1&&Get<int>("MzTab")==0&&!Get<bool>("MzUiHidden"),"real VM opens no-key menu immediately");
        Check(COW.GameFacade.Match==null&&COW.GameFacade.Local==null&&COW.GameFacade.m_modelRole==null&&GCommon.UIModelManager.instance.Calls==modelCalls,"startup does not require match, player or UIModelRole access");
        Check(table[GCommon.IL2CPPOptimize.StartupSlot]==null&&System.Object.ReferenceEquals(table[0],other)&&System.Object.ReferenceEquals(table[table.Length-1],last),"bootstrap detaches only its own startup redirect");
        Check((bool)Run("MzAuthorized")&&!Methods.ContainsKey("MzAuthSend"),"no-key menu retains IPA-only authorization contract");
        Frame(EventType.Repaint);Check(GUI.Calls.Count>0,"real bytecode draws HDOAN menu before a match exists");
        Set("MzOpen",false);Set("MzOpenAnim",0f);for(int i=0;i<4;i++)entry.Tick();
        Check(entry.NativeUpdates==5&&entry.PatchedUpdates==1&&!Get<bool>("MzOpen"),"later native frames do not force a closed menu to reopen");
        Check(System.Object.ReferenceEquals(driver,Get<GameObject>("MzDriver")),"startup driver persists after hook removal");
        // Simulate component-creation failure without weakening the real MzEnsure implementation.
        Set("MzDriver",null);GameObject.World.Clear();table=V2StartupTable();var retry=table[GCommon.IL2CPPOptimize.StartupSlot];entry=new COW.COWGameEntry();
        try{GameObject.FailAdd=true;entry.Tick();}finally{GameObject.FailAdd=false;}
        Check(entry.NativeUpdates==1&&Get<GameObject>("MzDriver")==null&&System.Object.ReferenceEquals(table[GCommon.IL2CPPOptimize.StartupSlot],retry),"real component failure preserves native update and restores startup retry");
        entry.Tick();Check(entry.NativeUpdates==2&&Get<GameObject>("MzDriver")!=null&&table[GCommon.IL2CPPOptimize.StartupSlot]==null,"startup retry recovers once component creation becomes available");
        // Native failure still runs real bootstrap cleanup and preserves the exception instance.
        Set("MzDriver",null);GameObject.World.Clear();table=V2StartupTable();entry=new COW.COWGameEntry();var sentinel=new InvalidOperationException("offline native update sentinel");entry.NativeException=sentinel;
        var error=V2StartupError(entry.Tick);Check(System.Object.ReferenceEquals(error,sentinel)&&entry.NativeUpdates==1,"native update exception is preserved through the VM startup hook");
        Check(Get<GameObject>("MzDriver")!=null&&table[GCommon.IL2CPPOptimize.StartupSlot]==null,"native failure still performs real bootstrap in finally");
        // A concurrent replacement must not be overwritten during failed-bootstrap retry cleanup.
        Set("MzDriver",null);GameObject.World.Clear();table=V2StartupTable();entry=new COW.COWGameEntry();var replacement=V2StartupTable();ILFixDynamicMethodWrapper.wrapperArray=table;entry.NativeAction=()=>ILFixDynamicMethodWrapper.wrapperArray=replacement;
        try{GameObject.FailAdd=true;entry.Tick();}finally{GameObject.FailAdd=false;}
        Check(System.Object.ReferenceEquals(ILFixDynamicMethodWrapper.wrapperArray,replacement)&&replacement[GCommon.IL2CPPOptimize.StartupSlot]!=null,"failed bootstrap cannot overwrite a replaced wrapper table");
        table=V2StartupTable();entry=new COW.COWGameEntry();var replacementSlot=new ILFixDynamicMethodWrapper();entry.NativeAction=()=>table[GCommon.IL2CPPOptimize.StartupSlot]=replacementSlot;
        try{GameObject.FailAdd=true;entry.Tick();}finally{GameObject.FailAdd=false;}
        Check(System.Object.ReferenceEquals(table[GCommon.IL2CPPOptimize.StartupSlot],replacementSlot),"failed bootstrap cannot overwrite a newer redirect in the same table");
        table=V2StartupTable();entry=new COW.COWGameEntry();var saved=table[GCommon.IL2CPPOptimize.StartupSlot];GCommon.IL2CPPOptimize.PositionOverride=-1;
        error=V2StartupError(()=>Run("MzStartupUpdate",entry));
        Check(error is InvalidOperationException&&System.Object.ReferenceEquals(table[GCommon.IL2CPPOptimize.StartupSlot],saved)&&entry.NativeUpdates==0,"bad startup slot fails before table mutation or native invocation");
        GCommon.IL2CPPOptimize.PositionOverride=int.MinValue;
        File.WriteAllText(Path.Combine(Path.GetDirectoryName(args[0]),"native-v2-startup-checks.json"),new JavaScriptSerializer().Serialize(new {result="PASS",checks=Checks-before,actualIfixVm=true,nativeDispatchSimulated=true,gameBuildVerified=false,deviceVerified=false}));
        Console.WriteLine("PASS: V2 startup "+(Checks-before)+" IFix VM checks; early bootstrap, native forwarding, one-shot detach, retries and failure cleanup. Native dispatch is simulated; iPhone not verified.");
    }
}
