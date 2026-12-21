using System;
using System.IO;
using System.Collections;
using System.Linq;
using System.Web.Script.Serialization;
using UnityEngine;
using COW.GamePlay;
unsafe static partial class MizzeRuntimeTest
{
    static void NativeR1417Checks(string[] args)
    {
        int before=Checks;Player local,target;R11Setup(out local,out target);
        local.Attributes=new PlayerAttributes(local);local.Weapon=new LLKBKJNHFAO {Owner=local,Kind=OfflineWeaponKind.Grenade};
        Set("MzGrenadeBoost",true);Set("MzGrenadeMultiplier",5f);R1416Tick();Check(local.Attributes.GrenadeThrowSpeedScale==5,"five-times slider value reaches the local native grenade attribute");
        for(int i=0;i<100;i++)R1416Tick();Check(local.Attributes.GrenadeThrowSpeedScale==5,"maximum force never compounds over repeated frames");
        Set("MzGrenadeMultiplier",2.3f);R1416Tick();Check(Math.Abs(local.Attributes.GrenadeThrowSpeedScale-2.3f)<.0001,"changing multiplier uses original native baseline");
        Set("MzGrenadeBoost",false);R1416Tick();Check(local.Attributes.GrenadeThrowSpeedScale==1,"five-times multiplier restores to the real original on OFF");
        Set("MzGrenadeMultiplier",100f);Check((float)Run("MzGrenadeForce")==5,"external out-of-range input cannot exceed multiplier five");
        Set("MzGrenadeMultiplier",float.NaN);Check((float)Run("MzGrenadeForce")==1.5f,"nonfinite multiplier falls back to a valid bounded value");
        var manager=new LPLGGKDIGIF();COW.GameFacade.LevelObjects=manager;Set("MzGrenadeEsp",true);
        var grenade=new BaseLevelObject {Shown=false,Position=new Vector3(.1f,0,10)};manager.Grenades.Add(grenade);BaseLevelObject.ShownReads=0;
        Run("MzGrenadeDraw");Check(Get<int>("MzGrenadeCount")==1&&BaseLevelObject.ShownReads==0&&Get<int>("MzGrenadeEspState")==2,"culled model with active native entity still gets a real marker");
        GUI.Calls.Clear();Run("MzGrenadeStatus",0f,0f,false);Check(GUI.Calls.Any(c=>c.Text=="Đã vẽ bom: 1"),"status reports a drawn marker count instead of generic success");
        grenade.gameObject.activeInHierarchy=false;Run("MzGrenadeDraw");Check(Get<int>("MzGrenadeCount")==0&&Get<int>("MzGrenadeEspState")==7,"inactive/recycled entity never reuses last marker");grenade.gameObject.activeInHierarchy=true;
        grenade.Position=new Vector3(100,0,10);Run("MzGrenadeDraw");Check(Get<int>("MzGrenadeCount")==0&&Get<int>("MzGrenadeOutside")==1,"offscreen grenade is diagnosed rather than called drawn");
        grenade.Position=new Vector3(.1f,0,10);grenade.Fail=true;Run("MzGrenadeDraw");Check(Get<int>("MzGrenadeEspState")==5&&Get<int>("MzGrenadeReadFailed")==1,"native read failure is visible in diagnostic state");grenade.Fail=false;
        manager.Grenades.Clear();Run("MzGrenadeDraw");Check(Get<int>("MzGrenadeEspState")==6,"empty native grenade list has an explicit no-grenades state");
        target.Root.Parent=target.gameObject.transform;target.Visual.Parent=target.gameObject.transform;target.Visual.position=new Vector3(.2f,-.5f,10);
        local.Root.position=new Vector3(0,0,1);local.Origin=new Vector3(0,0,1);local.Firing=true;Set("MzPullEnabled",true);
        var skin=new SkinnedMeshRenderer {gameObject=target.gameObject};target.gameObject.ChildComponents.Add(skin);
        var wall=new Collider {gameObject=new GameObject("r1417-wall")};Physics.Query=null;Physics.Blocked=true;Physics.First=wall;Physics.TestHits=null;
        for(int i=0;i<12;i++)R1416Tick();Check(Get<Player>("MzPullTarget")==target&&Get<int>("MzPullState")==3,"sibling visual rig works with all ESP switches OFF and target behind cover");
        var physical=target.Root.position;var original=target.Visual.localPosition;R11Before(Camera.main);Check(Vector3.Distance(target.Visual.localPosition,original)>0&&Vector3.Distance(physical,target.Root.position)==0,"sibling visual effect never moves the physical root");Check(skin.updateWhenOffscreen&&skin.forceMatrixRecalculationPerRender,"native skin consumes moved bone matrices during render");R11After(Camera.main);Check(Vector3.Distance(target.Visual.localPosition,original)<.0001,"sibling visual exact pose is restored after rendering");Check(!skin.updateWhenOffscreen&&!skin.forceMatrixRecalculationPerRender,"temporary native skin flags restore after render");
        var nearer=Enemy(0);nearer.Visual=Bone(0,0,10);COW.GameFacade.Match.Players.Insert(0,nearer);
        Physics.Query=delegate{Physics.TestHits=Physics.LastDirection.x>.01f?new[]{new RaycastHit {collider=wall,distance=1}}:new RaycastHit[0];};
        Run("MzPullClear");R1416Tick();Check(Get<Player>("MzPullTarget")==target,"a clear nearer actor cannot mask a covered target elsewhere in FOV");Physics.Query=null;Physics.TestHits=null;Run("MzPullClear");
        target.Root.Parent=target.Visual;R1416Tick();Check(Get<Player>("MzPullTarget")!=target,"a visual ancestor of the physical root is rejected");target.Root.Parent=target.gameObject.transform;
        COW.GameFacade.Match.Players.Remove(nearer);Run("MzPullClear");local.Firing=false;R1416Tick();Physics.Blocked=false;Physics.First=null;Physics.TestHits=null;Set("MzPullEnabled",false);
        // Exact native full-hit entry, with the same collider and ownership
        // checks as before, now at a maximum of one invocation per 100ms.
        var headObject=new GameObject("r1417-hit");headObject.transform.Parent=target.Root;target.Collider.gameObject=headObject;
        headObject.Components.Add(new HitDetectColliderHelper {gameObject=headObject,Owner=target.gameObject});
        var gun=new LLKBKJNHFAO {Owner=local,Kind=OfflineWeaponKind.Rifle,Interval=1.2f};local.Weapon=gun;Set("MzAimkillEnabled",true);Set("MzHeadChance",100f);Run("MzResetAim");
        AimkillFrame(.2f);int calls=gun.NativeHitCalls;AimkillFrame(.099f);Check(gun.NativeHitCalls==calls,"native damage path cannot run before its 100ms deadline");
        AimkillFrame(.002f);Check(gun.NativeHitCalls==calls+1,"native damage path resumes after 100ms even with a slower weapon animation interval");
        calls=gun.NativeHitCalls;for(int i=0;i<1000;i++)AimkillFrame(.01f);Check(gun.NativeHitCalls-calls>=90&&gun.NativeHitCalls-calls<=101,"ten-second simulation sustains approximately ten validated native calls per second");
        calls=gun.NativeHitCalls;AimkillFrame(8*3600);Check(gun.NativeHitCalls==calls+1,"eight-hour clock advance creates one call, no backlog or catch-up burst");Run("MzRunAim");Check(gun.NativeHitCalls==calls+1,"duplicate callbacks never double-submit after long uptime");
        Set("MzAimkillEnabled",false);Run("MzResetAim");
        // Exercise the actual scrollable native menu and captured pointer path.
        Set("MzChooseLanguage",false);Set("MzOpen",true);Set("MzOpenAnim",1f);Set("MzPanelX",120f);Set("MzPanelY",16f);Set("MzTab",1);Set("MzTabAnim",1f);Set("MzRequest",null);Set("MzNextRefresh",100000f);Set("MzLeaseDeadline",100000f);Frame(EventType.Repaint);
        Get<float[]>("MzScroll")[1]=698;Get<float[]>("MzScrollTarget")[1]=698;Frame(EventType.Repaint);
        // panel controls start at panelX+14,panelY+116. Slider at content914.
        float x=134,y=16+112+914-698+39;
        Frame(EventType.MouseDown,x,y);Frame(EventType.MouseUp,x,y);Check(Get<float>("MzGrenadeMultiplier")==1,"native pointer reaches multiplier one at left endpoint");
        Frame(EventType.MouseDown,x+354,y);Frame(EventType.MouseUp,x+354,y);Check(Get<float>("MzGrenadeMultiplier")==5,"native pointer reaches multiplier five at right endpoint");
        Frame(EventType.Repaint);NativePng(Path.Combine(Path.GetDirectoryName(args[0]),"native-r1417-force.png"));
        Set("MzLanguage",1);Frame(EventType.Repaint);Check(GUI.Calls.Any(c=>c.Text!=null&&c.Text.StartsWith("Throw multiplier:")),"new native slider label translates into English");Set("MzLanguage",0);
        Set("MzGrenadeEsp",false);Set("MzGrenadeBoost",false);Set("MzPullEnabled",false);Run("MzReleaseEspResources");COW.GameFacade.LevelObjects=null;COW.GameFacade.Match=null;
        File.WriteAllText(Path.Combine(Path.GetDirectoryName(args[0]),"native-r1417-checks.json"),new JavaScriptSerializer().Serialize(new{checks=Checks-before,aimkillMinimumIntervalSeconds=.1,grenadeMultiplierMaximum=5,grenadeModelVisibilityGateRemoved=true,siblingVisualSupported=true,simulatedClockAdvanceHours=8,actualIPhoneVerified=false,serverDamageAcknowledged=false}));
        Console.WriteLine("PASS: R14.17 "+(Checks-before)+" checks; grenade culling diagnostics,1-5 native slider,sibling local rig,and100ms native cadence.");
    }
}
