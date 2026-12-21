using System;
using System.IO;
using System.Collections.Generic;
using System.Web.Script.Serialization;
using UnityEngine;
using COW.GamePlay;
namespace COW.GamePlay
{
    // Offline declarations mirror the exact pinned native metadata; never ship.
    public class BaseLevelObject:Component
    {
        public BaseLevelObject(){gameObject=new GameObject("grenade-entity");}
        public static int Reads,ShownReads;public Vector3 Position;public bool Shown=true,Fail;
        public Vector3 get_Position(){Reads++;if(Fail)throw new Exception("native object gone");return Position;}
        public bool get_ModelIsShowed(){ShownReads++;return Shown;}
    }
    public class LPLGGKDIGIF
    {
        public List<BaseLevelObject> Grenades=new List<BaseLevelObject>();
        public List<BaseLevelObject> LKMDEDAPJKG(){return Grenades;}
    }
}
unsafe static partial class MizzeRuntimeTest
{
    static void R1416Tick(){Time.Now+=.016f;Time.Frame++;Run("MzGrenadeTick");Run("MzPullTick");}
    static void NativeR1416Checks(string[] args)
    {
        int before=Checks;Player local,target;R11Setup(out local,out target);
        Check(!Get<bool>("MzGrenadeEsp")&&!Get<bool>("MzGrenadeBoost")&&!Get<bool>("MzPullEnabled"),"new experimental features default off");
        local.Attributes=new PlayerAttributes(local);local.Weapon=new LLKBKJNHFAO {Owner=local,Kind=OfflineWeaponKind.Grenade};
        Set("MzGrenadeBoost",true);R1416Tick();Check(Get<int>("MzGrenadeState")==3&&local.Attributes.GrenadeThrowSpeedScale==1.5f,"VM changes verified local native throw-speed field");
        for(int i=0;i<10;i++)R1416Tick();Check(local.Attributes.GrenadeThrowSpeedScale==1.5f,"repeated updates never compound the multiplier");
        local.Attributes.GrenadeThrowSpeedScale=2;R1416Tick();Check(local.Attributes.GrenadeThrowSpeedScale==3,"game-owned baseline changes become the new baseline");
        local.Weapon.Kind=OfflineWeaponKind.Rifle;R1416Tick();Check(local.Attributes.GrenadeThrowSpeedScale==2&&!Get<bool>("MzGrenadeOwned"),"switching away from grenade restores baseline");
        local.Weapon.Kind=OfflineWeaponKind.Grenade;R1416Tick();Set("MzGrenadeBoost",false);R1416Tick();Check(local.Attributes.GrenadeThrowSpeedScale==2,"toggle OFF restores original force");
        Set("MzGrenadeBoost",true);R1416Tick();local.Attributes.GrenadeThrowSpeedScale=1.1f;Set("MzGrenadeBoost",false);R1416Tick();Check(local.Attributes.GrenadeThrowSpeedScale==1.1f,"restore does not overwrite another native writer");
        var old=local.Attributes;Set("MzGrenadeBoost",true);R1416Tick();local.Attributes=new PlayerAttributes(local);R1416Tick();Check(old.GrenadeThrowSpeedScale==1.1f&&local.Attributes.GrenadeThrowSpeedScale==1.5f,"attribute replacement restores previous owned object before applying to new one");
        local.Attributes.GrenadeThrowSpeedScale=float.NaN;R1416Tick();Check(Get<int>("MzGrenadeState")==5&&!Get<bool>("MzGrenadeOwned"),"nonfinite native force fails closed");
        local.Attributes.GrenadeThrowSpeedScale=1;R1416Tick();Set("MzLeaseDeadline",Time.Now);R1416Tick();Check(local.Attributes.GrenadeThrowSpeedScale==1&&!Get<bool>("MzGrenadeOwned"),"expiration restores force immediately");Set("MzLeaseDeadline",100000f);Set("MzGrenadeBoost",false);
        Set("MzGrenadeEsp",true);var manager=new LPLGGKDIGIF();COW.GameFacade.LevelObjects=manager;
        for(int i=0;i<40;i++)manager.Grenades.Add(new BaseLevelObject {Position=new Vector3(.1f,0,10)});
        BaseLevelObject.Reads=0;Run("MzGrenadeDraw");Check(Get<int>("MzGrenadeCount")==16&&BaseLevelObject.Reads==16,"grenade renderer caps output at sixteen live objects");
        for(int i=0;i<40;i++){manager.Grenades[i].Shown=false;if(i>0)manager.Grenades[i].gameObject.activeInHierarchy=false;}BaseLevelObject.Reads=0;BaseLevelObject.ShownReads=0;Run("MzGrenadeDraw");Check(Get<int>("MzGrenadeCount")==1&&BaseLevelObject.Reads==1&&BaseLevelObject.ShownReads==0,"model culling does not hide live grenades from ESP");
        manager.Grenades[0].Shown=true;manager.Grenades[0].Position=new Vector3(float.NaN,0,10);Run("MzGrenadeDraw");Check(Get<int>("MzGrenadeCount")==0,"invalid grenade positions are rejected");
        manager.Grenades[0].Position=new Vector3(.1f,0,10);manager.Grenades[0].Fail=true;Run("MzGrenadeDraw");Check(Get<int>("MzGrenadeCount")==0,"native getter failure cannot replay an old grenade position");manager.Grenades[0].Fail=false;
        manager.Grenades.Clear();Run("MzGrenadeDraw");Check(Get<int>("MzGrenadeCount")==0,"empty current registry clears all grenade markers");
        manager.Grenades.Add(new BaseLevelObject {Position=new Vector3(.1f,0,10)});Run("MzGrenadeDraw");int textures=Texture2D.Created,meshes=Mesh.Created;var labels=Get<string[]>("MzGrenadeLabels");
        for(int i=0;i<100;i++){Time.Frame++;Run("MzGrenadeDraw");}Check(Texture2D.Created==textures&&Mesh.Created==meshes&&System.Object.ReferenceEquals(labels,Get<string[]>("MzGrenadeLabels")),"steady grenade drawing reuses arrays and native render resources");
        Run("MzSetLanguage",1);Run("MzGrenadeDraw");Check(Get<string[]>("MzGrenadeLabels")[0].StartsWith("Grenade"),"language switching invalidates old grenade labels");Run("MzSetLanguage",0);
        Set("MzLeaseDeadline",Time.Now);Run("MzGrenadeDraw");Check(Get<int>("MzGrenadeCount")==0,"grenade ESP cannot outlive signed authorization");Set("MzLeaseDeadline",100000f);
        Set("MzGrenadeEsp",false);Set("MzPullEnabled",true);local.Firing=true;target.Visual.Parent=target.Root;target.Visual.localPosition=new Vector3(0,.2f,0);var rig=target.Visual;var physical=target.Root.position;var pose=rig.localPosition;var scale=rig.localScale;
        Physics.TestHits=null;Physics.Blocked=true;Physics.First=new Collider {gameObject=new GameObject("cover-wall")};local.Origin=new Vector3(0,0,1);local.Root.position=new Vector3(0,0,1);
        for(int i=0;i<12;i++)R1416Tick();Check(Get<int>("MzPullState")==3&&Get<float>("MzPullDistance")>0,"covered FOV target receives gradual local visual offset while firing");
        R11Before(Camera.main);Check(Vector3.Distance(rig.localPosition,pose)>0&&Vector3.Distance(target.Root.position,physical)==0&&Vector3.Distance(rig.localScale,scale)==0,"camera effect shifts visual child only and leaves physical root and scale intact");
        R11After(Camera.main);Check(Vector3.Distance(rig.localPosition,pose)<.00001f&&!Get<bool>("MzPullOwned"),"post-render restores exact original visual pose");
        for(int i=0;i<300;i++)R1416Tick();Check(Get<float>("MzPullDistance")<=1.5f,"visual displacement stays bounded at one and a half metres");
        R11Before(Camera.main);rig.localPosition=new Vector3(3,4,5);R11After(Camera.main);Check(rig.localPosition.x==3,"restore respects an independent writer during camera render");rig.localPosition=pose;
        local.Firing=false;R1416Tick();Check(Get<Player>("MzPullTarget")==null&&!Get<bool>("MzPullBound"),"release fire detaches callbacks and releases target references");
        local.Firing=true;R1416Tick();target.Downed=true;R1416Tick();Check(Get<Player>("MzPullTarget")==null,"downed target is discarded immediately");target.Downed=false;
        R1416Tick();Set("MzAimlagEnabled",true);Set("MzLagMatch",COW.GameFacade.Match);Set("MzLagScopeUntil",Time.Now+1);R1416Tick();Check(Get<int>("MzPullState")==5&&!Get<bool>("MzPullBound"),"Aimlag and visual pull never own the rig concurrently");Set("MzAimlagEnabled",false);
        Physics.Blocked=false;R1416Tick();Check(Get<Player>("MzPullTarget")==null,"clear line of sight does not trigger visual pulling");Physics.Blocked=true;R1416Tick();
        Set("MzLeaseDeadline",Time.Now);R11Before(Camera.main);Check(!Get<bool>("MzPullOwned"),"authorization is rechecked before camera writes");R1416Tick();Check(!Get<bool>("MzPullBound"),"expiration detaches render callbacks");
        Set("MzLeaseDeadline",100000f);Set("MzPullEnabled",false);Set("MzGrenadeEsp",false);Set("MzGrenadeBoost",false);Run("MzReleaseEspResources");Check(Get<string[]>("MzGrenadeLabels")==null&&Get<Player>("MzPullTarget")==null,"resource teardown releases grenade labels and visual identities");Physics.Blocked=false;Physics.First=null;COW.GameFacade.LevelObjects=null;
        File.WriteAllText(Path.Combine(Path.GetDirectoryName(args[0]),"native-r1416-checks.json"),new JavaScriptSerializer().Serialize(new{checks=Checks-before,grenadeInputMultiplier=1.5,grenadeMaxDrawn=16,grenadeMaxScanned=32,visualOnly=true,maxVisualDisplacement=1.5,deviceVerified=false,serverHitAcceptanceVerified=false}));
        Console.WriteLine("PASS: R14.16 "+(Checks-before)+" checks; native force ownership, bounded live grenades and local visual restoration.");
    }
}

