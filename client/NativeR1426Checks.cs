using System;
using System.IO;
using UnityEngine;
using COW.GamePlay;
unsafe static partial class MizzeRuntimeTest
{
    static void FlashFrame(){Time.Frame++;Time.Now+=.016f;Run("MzParachuteTick");}
    static void NativeR1426Checks(string[] args)
    {
        int before=Checks;Player local,target;R11Setup(out local,out target);Set("MzOpen",false);Set("MzChooseLanguage",false);
        local.Attributes=new PlayerAttributes(local);local.PhysXOverride=4;local.SkySurfing=true;COW.GameFacade.BattleRoyale=true;
        local.transform.position=new Vector3(12,5000,19);var cc=local.get_CharacterController();
        Set("MzParachuteEnabled",true);Set("MzParachuteScale",20f);FlashFrame();
        Check(local.Attributes.GetSkySurfingMaxHSpeed()==200,"20x surfing native cap applies without compounding");
        Check(Get<float>("MzAirMoved")>15&&Get<float>("MzAirTargetSpeed")==1000,"Flash surfing produces large measured descent, beyond old per-frame ceiling");
        Check(cc.Moves>1&&cc.Moves<=32&&Vector3.Distance(cc.LastMove,new Vector3())<=2.001f,"high speed is split into bounded short collision moves");
        var p=local.transform.position;local.transform.position=new Vector3(p.x+.16f,p.y-.64f,p.z);FlashFrame();
        Check(Math.Abs(Get<float>("MzAirHorizontalMoved")-3.04f)<.002f,"surfing amplifies actual native steering, not just a speed property");
        Check(Math.Abs(local.transform.position.x-p.x-3.2f)<.002f,"baseline plus supplement advances 20x in native-double simulation");
        p=local.transform.position;FlashFrame();Check(Math.Abs(local.transform.position.x-p.x)<.0001f&&Get<float>("MzAirHorizontalMoved")==0,"no native steering means no automatic horizontal drift");
        p=local.transform.position;local.transform.position=new Vector3(p.x,p.y,p.z-.16f);FlashFrame();Check(Get<float>("MzAirHorizontalMoved")>3&&local.transform.position.z<p.z-3.19f,"steering changes follow latest native direction");
        p=local.transform.position;local.transform.position=new Vector3(p.x+100,p.y,p.z);FlashFrame();Check(Get<float>("MzAirHorizontalMoved")==0,"large correction is not amplified as steering");
        cc.Grounded=true;int moves=cc.Moves;FlashFrame();Check(cc.Moves==moves,"stale air state cannot move a grounded controller");cc.Grounded=false;
        local.PhysXOverride=2;FlashFrame();Check(local.Attributes.GetSkySurfingMaxHSpeed()==10&&local.Attributes.GetParachutingMaxVSpeed()==100,"opening canopy releases surf bonus and applies 20x chute cap");
        Check(Get<float>("MzAirTargetSpeed")==1000&&Get<float>("MzAirMoved")>14,"canopy descent keeps Flash dive target rather than reverting to tiny canopy baseline");
        float[] travelled=new float[2];
        for(int mode=0;mode<2;mode++){
            Set("MzParachuteEnabled",false);FlashFrame();local.transform.position=new Vector3(12,5000,19);cc.Grounded=false;
            Set("MzParachuteScale",20f);Set("MzParachuteEnabled",mode==1);
            // Real native cap drives baseline motion; patch supplies remainder.
            for(int n=0;n<60;n++){
                p=local.transform.position;float native=local.Attributes.GetParachutingMaxVSpeed();
                local.transform.position=new Vector3(p.x,p.y-native*.016f,p.z);FlashFrame();
            }
            travelled[mode]=5000-local.transform.position.y;
        }
        Check(travelled[1]>900&&travelled[1]/travelled[0]>180,"one-second canopy simulation measures substantial travel, not only getter readback");
        local.transform.position=new Vector3(12,.2f,19);cc.Floor=0;cc.Grounded=false;moves=cc.Moves;FlashFrame();
        Check(local.transform.position.y==0&&cc.Grounded&&cc.Moves==moves+1,"Flash stops the substep loop immediately at the landing surface");
        cc.Grounded=false;cc.Floor=-10000;local.transform.position=new Vector3(12,5000,19);cc.IgnoreMove=true;FlashFrame();
        Check(Get<int>("MzAirState")==4&&Get<float>("MzAirMoved")==0,"ignored native move cannot show successful Flash acceleration");cc.IgnoreMove=false;
        Set("MzParachuteEnabled",false);moves=cc.Moves;FlashFrame();Check(cc.Moves==moves&&local.Attributes.GetParachutingMaxVSpeed()==5&&!Get<bool>("MzAirSampleValid"),"OFF restores cap and clears motion sample");
        Set("MzParachuteEnabled",true);local.PhysXOverride=3;FlashFrame();Check(cc.Moves==moves,"Flash cannot move a player still on the plane");
        local.PhysXOverride=4;local.SkySurfing=true;FlashFrame();p=local.transform.position;
        Set("MzLeaseDeadline",0f);local.transform.position=new Vector3(p.x+.16f,p.y,p.z);moves=cc.Moves;FlashFrame();
        Check(cc.Moves==moves&&local.Attributes.GetSkySurfingMaxHSpeed()==10,"expired authorization stops both horizontal and vertical acceleration");Set("MzLeaseDeadline",100000f);
        Set("MzParachuteScale",20f);Set("MzParachuteEnabled",true);Run("MzSettingsSave");Set("MzParachuteScale",1f);Run("MzSettingsLoad");
        Check(Get<float>("MzParachuteScale")==20&&Get<bool>("MzParachuteEnabled"),"20x survives preference save and reload");
        Set("MzParachuteScale",1000f);Check((float)Run("MzParachuteFactor")==20,"out-of-range speed remains bounded");
        Set("MzParachuteEnabled",false);FlashFrame();
        File.WriteAllText(Path.Combine(Path.GetDirectoryName(args[0]),"native-r1426-checks.json"),new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(new{checks=Checks-before,actualVm=true,maxFactor=20,canopyBaselineDistance=travelled[0],canopyFlashDistance=travelled[1],canopySimulationRatio=travelled[1]/travelled[0],actualHorizontalMove=true,shortCollisionSteps=true,deviceVerified=false,serverVerified=false}));
        Console.WriteLine("PASS: R14.26 "+(Checks-before)+" checks; Flash surf steering,canopy displacement,collision substeps,ground stop,OFF,lease and saved 20x.");
    }
}
