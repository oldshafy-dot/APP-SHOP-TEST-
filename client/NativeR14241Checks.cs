using System;
using System.IO;
using System.Linq;
using UnityEngine;
using COW.GamePlay;
unsafe static partial class MizzeRuntimeTest
{
    static void NativeR14241Checks(string[] args)
    {
        int before=Checks;COW.GameFacade.Match=null;COW.GameFacade.Local=null;
        Run("get_UIModelRole");Driver=GameObject.Find("__mizze_driver").Added;
        int matchReads=COW.GameFacade.MatchReads,localReads=COW.GameFacade.LocalReads;
        Frame(EventType.Repaint);Check(!BadgeVisible()&&GUI.Calls.Any(d=>d.Text=="MIZZE"),"cold lobby renders access screen with optional gameplay bindings blocked");
        Check(COW.GameFacade.MatchReads==matchReads&&COW.GameFacade.LocalReads==localReads,"locked cold lobby renders without querying unready game singletons");
        Check(Get<object>("MzPhysXRead")==null&&Get<object>("MzAimRotationRead")==null&&Get<object>("MzAimSlerp")==null,"startup does not resolve optional gameplay APIs");
        Set("MzChooseLanguage",false);UiTouchTap(Get<float>("MzBubbleX")+35,Get<float>("MzBubbleY")+35);Check(Get<bool>("MzOpen"),"access screen remains open without optional native bindings");
        NativeR1424Checks(args);
        Player local,target;R11Setup(out local,out target);local.Attributes=new PlayerAttributes(local);COW.GameFacade.BattleRoyale=true;local.PhysXOverride=2;
        Set("MzParachuteEnabled",true);Set("MzParachuteScale",2f);
        var wrong=typeof(string).GetProperty("Length").GetGetMethod();
        Set("MzPhysXRead",wrong);ChuteFrame();Check(Get<int>("MzParachuteState")==12,"optional physics invocation failure has a dedicated status instead of escaping into UI");
        Frame(EventType.Repaint);Check(BadgeVisible(),"badge remains visible after optional physics failure");
        Set("MzPhysXRead",null);Set("MzPhysXBindAfter",0f);ChuteFrame();Check(Get<int>("MzParachuteState")==4,"optional physics can bind again and restore parachute behavior");
        Set("MzParachuteEnabled",false);ChuteFrame();
        Set("MzAimRotationRead",wrong);int calls=local.AimCalls;
        Check(!(bool)Run("MzSoftRotation",local,new Vector3(0,0,1),.2f)&&local.AimCalls==calls,"failed optional native rotation never falls back to a hard head snap");
        Frame(EventType.Repaint);Check(BadgeVisible(),"badge remains visible after optional rotation failure");
        Set("MzAimRotationRead",null);Set("MzRotationBindAfter",0f);
        Check((bool)Run("MzSoftRotation",local,new Vector3(0,0,1),.2f)&&local.AimCalls==calls+1,"soft rotation recovers on a successful lazy bind");
        File.WriteAllText(Path.Combine(Path.GetDirectoryName(args[0]),"native-r14241-checks.json"),new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(new{checks=Checks-before,eagerR1424BindingsBlocked=true,coldLobbyAccess=true,noGameplayQueriesForLockedUi=true,optionalFailurePreservesUi=true,retainedRecoveryChecks=119,deviceVerified=false}));
        Console.WriteLine("PASS: R14.24.1 "+(Checks-before)+" compatibility checks; blocked eager native APIs,cold lobby menu,retained recovery,optional failures and lazy recovery.");
    }
}
