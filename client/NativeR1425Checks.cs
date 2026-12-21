using System;
using System.IO;
using UnityEngine;
using COW.GamePlay;
unsafe static partial class MizzeRuntimeTest
{
    static void NativeR1425Checks(string[] args)
    {
        int before=Checks;Player local,target;R11Setup(out local,out target);Set("MzOpen",false);Set("MzChooseLanguage",false);
        local.Attributes=new PlayerAttributes(local);local.PhysXOverride=4;local.transform.position=new Vector3(12,1000,19);COW.GameFacade.BattleRoyale=true;
        Set("MzParachuteEnabled",true);Set("MzParachuteScale",2f);ChuteFrame();var controller=local.get_CharacterController();
        Check(controller.Moves==1&&controller.LastMove.y<0&&controller.LastMove.x==0&&controller.LastMove.z==0,"fast descent applies a downward collision-aware native Move, preserving horizontal control");
        Check(Get<int>("MzAirState")==5&&Get<float>("MzAirExtraSpeed")>49&&local.transform.position.y<1000,"success requires observed downward movement, not just an attribute readback");
        int moves=controller.Moves;Run("MzParachuteTick");Check(controller.Moves==moves,"multiple repaint calls in one frame never add duplicate descent");
        float first=-controller.LastMove.y;Set("MzParachuteScale",3f);ChuteFrame();Check(Math.Abs(-controller.LastMove.y-first*2)<.001f,"3x control adds twice the descent supplement of 2x without compounding");
        local.SkySurfing=true;ChuteFrame();Check(Math.Abs(-controller.LastMove.y-40*2*.016f)<.001f,"surfing uses the supplied native vertical cap");
        local.SkySurfing=false;local.PhysXOverride=2;ChuteFrame();Check(Math.Abs(-controller.LastMove.y-5*2*.016f)<.001f,"open parachute uses its own native descent cap");
        Set("MzParachuteScale",1f);moves=controller.Moves;ChuteFrame();Check(controller.Moves==moves&&Get<int>("MzAirState")==0,"1x adds no movement and clears descent status");
        Set("MzParachuteScale",2f);Set("MzParachuteEnabled",false);ChuteFrame();Check(controller.Moves==moves,"OFF never applies a native move");Set("MzParachuteEnabled",true);
        foreach(int raw in new[]{0,1,3,6}){local.PhysXOverride=raw;ChuteFrame();Check(controller.Moves==moves,"normal ground,ordinary falling,aircraft and swimming cannot invoke air acceleration: "+raw);}
        local.PhysXOverride=4;COW.GameFacade.BattleRoyale=false;ChuteFrame();Check(controller.Moves==moves,"non-BR mode never applies descent");COW.GameFacade.BattleRoyale=true;
        local.HP=0;ChuteFrame();Check(controller.Moves==moves,"dead player never moves");local.HP=100;
        controller.Grounded=true;ChuteFrame();Check(controller.Moves==moves&&Get<int>("MzAirState")==3,"native ground contact prevents an extra ground move despite stale sky state");controller.Grounded=false;
        controller.IgnoreMove=true;ChuteFrame();Check(Get<int>("MzAirState")==4&&Get<float>("MzAirMoved")==0,"native Move that has no effect cannot claim successful acceleration");controller.IgnoreMove=false;
        controller.FailMove=true;ChuteFrame();Check(Get<int>("MzAirState")==2,"failed movement is isolated and diagnosed");controller.FailMove=false;
        local.AirControllerUnavailable=true;ChuteFrame();Check(Get<int>("MzAirState")==1,"missing native controller reports waiting instead of fake success");local.AirControllerUnavailable=false;
        float original=COW.GameFacade.DiveVertical;COW.GameFacade.DiveVertical=float.NaN;moves=controller.Moves;ChuteFrame();Check(controller.Moves==moves&&Get<int>("MzAirState")==2,"invalid native vertical cap cannot move the player");COW.GameFacade.DiveVertical=original;
        controller.Floor=0;local.transform.position=new Vector3(12,.02f,19);ChuteFrame();Check(local.transform.position.y==0&&controller.Grounded,"native collision stops at the ground rather than writing a position through it");controller.Grounded=false;controller.Floor=-10000;
        // Integrate native baseline plus the collision-aware supplement for one second.
        float[] travelled=new float[2];for(int mode=0;mode<2;mode++){
            local.transform.position=new Vector3(12,1000,19);Set("MzParachuteScale",mode==0?1f:2f);
            for(int n=0;n<60;n++){var p=local.transform.position;local.transform.position=new Vector3(p.x,p.y-50*.016f,p.z);Time.Frame++;Time.Now+=.016f;Run("MzParachuteTick");}
            travelled[mode]=1000-local.transform.position.y;
        }
        Check(travelled[1]>travelled[0]*1.99f&&travelled[1]<travelled[0]*2.01f,"native-double displacement integration doubles terminal-speed descent with the 2x control");
        Set("MzParachuteEnabled",false);ChuteFrame();Run("MzSelectAim",4);local.PhysXOverride=0;local.Firing=true;local.LastRotation=Quaternion.LookRotation(new Vector3(0,0,1));
        DragAimFrame(new[]{Finger(24,900,300,TouchPhase.Began)});DragAimFrame(new[]{Finger(24,900,310,TouchPhase.Moved)});
        Vector3 desired=Vector3.Normalize(target.Head.position-Camera.main.transform.position);float error=Vector3.Distance(local.LastRotation.Direction,desired);
        Check(Vector3.Distance(Get<Vector3>("MzAimPoint"),target.Head.position)<.00001f,"Drag targets the full head immediately, without a neck-offset ramp");
        Check(error>.001f&&local.AimCalls>0,"head correction remains a partial smooth rotation rather than an instant hard snap");
        float y=310;for(int n=0;n<20;n++){y+=5;DragAimFrame(new[]{Finger(24,900,y,TouchPhase.Moved)});}
        Check(Vector3.Distance(local.LastRotation.Direction,desired)<error*.1f,"continued deliberate drag converges toward the real head");
        moves=local.AimCalls;y-=15;DragAimFrame(new[]{Finger(24,900,y,TouchPhase.Moved)});Check(local.AimCalls==moves,"a deliberate downward swipe away from the head is not pulled back by assistance");
        DragAimFrame(new[]{Finger(24,900,y,TouchPhase.Stationary)});Check(local.AimCalls==moves&&Get<Player>("MzAimTarget")==null&&Get<Player>("MzDragAimSoftTarget")==null,"stationary finger immediately releases all target state");
        DragAimFrame(new[]{Finger(24,900,y,TouchPhase.Ended)});Check(local.AimCalls==moves,"release cannot retain a head lock");
        Set("MzOpen",true);Frame(EventType.Repaint);Check(BadgeVisible(),"menu remains drawable after native descent and soft head aiming");
        File.WriteAllText(Path.Combine(Path.GetDirectoryName(args[0]),"native-r1425-checks.json"),new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(new{checks=Checks-before,actualVm=true,collisionAwareDescent=true,displacementIntegrationRatio=travelled[1]/travelled[0],headPointFromFirstDrag=true,smoothPartialCorrection=true,manualEscape=true,noHoldAfterRelease=true,deviceVerified=false}));
        Console.WriteLine("PASS: R14.25 "+(Checks-before)+" checks; real downward displacement,phase/ground/failure gating,soft full-head Drag,manual escape,and release.");
    }
}
