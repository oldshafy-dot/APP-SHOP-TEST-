using System;
using System.IO;
using System.Linq;
using UnityEngine;
using COW.GamePlay;
unsafe static partial class MizzeRuntimeTest
{
    static void ChuteFrame(){Time.Now+=.1f;Time.Frame++;Run("MzParachuteTick");}
    static void NativeR1423Checks(string[] args)
    {
        int before=Checks;Player local,target;R11Setup(out local,out target);Set("MzOpen",false);Set("MzChooseLanguage",false);COW.GameFacade.BattleRoyale=true;
        var a=new PlayerAttributes(local);local.Attributes=a;a.ExtraSkySurfingMaxHSpeed=1;a.ExtraSkyDivingMaxHSpeed=2;a.ExtraParachutingMaxVSpeed=.5f;
        Set("MzParachuteEnabled",true);Set("MzParachuteScale",2f);ChuteFrame();Check(a.GetSkySurfingMaxHSpeed()==11&&a.GetParachutingMaxVSpeed()==5.5f,"grounded BR player remains unchanged");
        local.OnBoard=true;local.SkySurfing=true;ChuteFrame();Check(a.GetSkySurfingMaxHSpeed()==11,"aircraft state cannot boost before jumping");local.OnBoard=false;
        COW.GameFacade.BattleRoyale=false;ChuteFrame();Check(a.GetSkySurfingMaxHSpeed()==11,"non-BR modes never receive parachute settings");COW.GameFacade.BattleRoyale=true;
        ChuteFrame();Check(a.GetSkySurfingMaxHSpeed()==22&&a.ExtraSkyDivingMaxHSpeed==2&&a.ExtraParachutingMaxVSpeed==.5f,"surfing changes only own horizontal speed cap, including native bonus");
        int writes=a.ChuteWrites;Run("MzParachuteTick");Check(a.ChuteWrites==writes,"duplicate repaint cannot write twice in same frame");
        for(int i=0;i<60;i++)ChuteFrame();Check(a.GetSkySurfingMaxHSpeed()==22,"repeated ticks do not compound the multiplier");
        Set("MzParachuteScale",3f);ChuteFrame();Check(a.GetSkySurfingMaxHSpeed()==33,"slider adjustment uses original baseline, not previous boosted value");
        local.SkySurfing=false;local.SkyDiving=true;ChuteFrame();Check(a.ExtraSkySurfingMaxHSpeed==1&&a.GetSkyDivingMaxHSpeed()==66,"phase switch restores surf bonus and applies diving glide cap");
        local.SkyDiving=false;local.Parachuting=true;ChuteFrame();Check(a.ExtraSkyDivingMaxHSpeed==2&&a.GetParachutingMaxVSpeed()==16.5f,"opened parachute applies descent cap and releases diving bonus");
        a.ExtraParachutingMaxVSpeed=3;ChuteFrame();Check(a.GetParachutingMaxVSpeed()==24,"native pet/buff change becomes the new baseline without compounding");
        Set("MzParachuteEnabled",false);ChuteFrame();Check(a.ExtraParachutingMaxVSpeed==3&&Get<PlayerAttributes>("MzParachuteAttributes")==null,"OFF restores latest native bonus and releases owner refs");
        Set("MzParachuteEnabled",true);Set("MzParachuteScale",2f);ChuteFrame();a.ExtraParachutingMaxVSpeed=4;Set("MzParachuteEnabled",false);ChuteFrame();Check(a.ExtraParachutingMaxVSpeed==4,"OFF never overwrites a later native update");
        Set("MzParachuteEnabled",true);ChuteFrame();local.Parachuting=false;ChuteFrame();Check(a.ExtraParachutingMaxVSpeed==4,"landing immediately restores speed bonus");
        local.Parachuting=true;ChuteFrame();local.Downed=true;ChuteFrame();Check(a.ExtraParachutingMaxVSpeed==4,"downed player restores previous native state");local.Downed=false;
        ChuteFrame();Set("MzLeaseDeadline",0f);ChuteFrame();Check(a.ExtraParachutingMaxVSpeed==4,"authorization expiry restores owned values");Set("MzLeaseDeadline",100000f);
        ChuteFrame();local.Local=false;ChuteFrame();Check(a.ExtraParachutingMaxVSpeed==4,"observer or nonlocal identity never remains boosted");local.Local=true;
        ChuteFrame();var foreign=new PlayerAttributes(target);local.Attributes=foreign;int foreignWrites=foreign.ChuteWrites;ChuteFrame();Check(a.ExtraParachutingMaxVSpeed==4&&foreign.ChuteWrites==foreignWrites,"foreign attribute owner rejected without touching foreign values");local.Attributes=a;
        ChuteFrame();var replacement=new PlayerAttributes(local);replacement.ExtraParachutingMaxVSpeed=1;local.Attributes=replacement;ChuteFrame();Check(a.ExtraParachutingMaxVSpeed==4&&replacement.GetParachutingMaxVSpeed()==12,"attribute replacement restores old instance then acquires new baseline");
        var match=COW.GameFacade.Match;COW.GameFacade.Match=null;ChuteFrame();Check(replacement.ExtraParachutingMaxVSpeed==1,"scene teardown restores retained owned instance");COW.GameFacade.Match=match;
        local.Attributes=a;Set("MzParachuteScale",1f);ChuteFrame();Check(a.ExtraParachutingMaxVSpeed==4,"1x is exact native speed with no changes");
        Set("MzParachuteScale",float.PositiveInfinity);ChuteFrame();Check(a.ExtraParachutingMaxVSpeed==4,"nonfinite multiplier cannot write native speed");
        Set("MzParachuteScale",2f);float baseSpeed=a.ChuteBase;a.ChuteBase=float.NaN;ChuteFrame();Check(a.ExtraParachutingMaxVSpeed==4&&Get<int>("MzParachuteState")==6,"nonfinite native cap fails closed");a.ChuteBase=baseSpeed;
        a.IgnoreChuteBonus=true;ChuteFrame();Check(a.ExtraParachutingMaxVSpeed==4&&Get<int>("MzParachuteState")==6,"native getter ignoring the bonus restores original and cannot report success");a.IgnoreChuteBonus=false;
        ChuteFrame();Set("MzParachuteScale",3f);a.FailChuteSet=true;ChuteFrame();Check(Get<int>("MzParachuteState")==7,"setter failure retains restoration ownership for retry");a.FailChuteSet=false;Set("MzParachuteEnabled",false);ChuteFrame();Check(a.ExtraParachutingMaxVSpeed==4,"retry restores earlier applied value after failed slider setter");
        Set("MzParachuteEnabled",true);a.FailChuteSetAfterWrite=true;ChuteFrame();a.FailChuteSetAfterWrite=false;Set("MzParachuteEnabled",false);ChuteFrame();Check(a.ExtraParachutingMaxVSpeed==4,"post-assignment native exception cannot lose restoration baseline");
        Set("MzParachuteEnabled",true);Set("MzParachuteScale",2f);ChuteFrame();a.FailChuteGet=true;ChuteFrame();a.FailChuteGet=false;Set("MzParachuteEnabled",false);ChuteFrame();Check(a.ExtraParachutingMaxVSpeed==4,"read failure recovers without replacing original bonus");
        Set("MzParachuteEnabled",true);a.ChuteTotalRead=delegate{local.Attributes=new PlayerAttributes(target);};writes=a.ChuteWrites;ChuteFrame();a.ChuteTotalRead=null;Check(a.ChuteWrites==writes,"attributes swapped during native getter cannot receive a stale write");local.Attributes=a;
        Set("MzParachuteScale",2.3f);Run("MzSettingsSave");Set("MzParachuteEnabled",false);Set("MzParachuteScale",1f);Run("MzSettingsLoad");Check(Get<bool>("MzParachuteEnabled")&&Math.Abs(Get<float>("MzParachuteScale")-2.3f)<.001f,"parachute toggle and slider persist with other settings");
        string key=(string)Run("MzSettingsKey"),saved=PlayerPrefs.GetString(key,"");string[] parts=saved.Split('|');PlayerPrefs.SetString(key,String.Join("|",parts.Take(12).ToArray()));Run("MzSettingsLoad");Check(!Get<bool>("MzParachuteEnabled")&&Get<float>("MzParachuteScale")==2,"old preference schema stays compatible and defaults feature OFF");
        PlayerPrefs.SetString(key,saved.Substring(0,saved.LastIndexOf('|')+1)+"999");string prior=(string)Run("MzSettingsSnapshot");Run("MzSettingsLoad");Check((string)Run("MzSettingsSnapshot")==prior,"malformed appended speed is rejected atomically");
        Set("MzOpen",true);Set("MzOpenAnim",1f);Set("MzTab",1);Set("MzTabAnim",1f);Set("MzPanelX",120f);Set("MzPanelY",16f);Set("MzScale",1f);Frame(EventType.Repaint);Get<float[]>("MzScroll")[1]=466;Get<float[]>("MzScrollTarget")[1]=466;Frame(EventType.Repaint);
        Check(GUI.Calls.Any(d=>d.Text=="Nhảy dù nhanh")&&GUI.Calls.Any(d=>d.Text!=null&&d.Text.StartsWith("Tốc độ nhảy dù")),"toggle and slider are reachable in same scrolling list");NativePng(Path.Combine(Path.GetDirectoryName(args[0]),"native-r1423-parachute.png"));
        Frame(EventType.MouseDown,134,329);Check(Get<float>("MzParachuteScale")==1,"slider begins at exact native 1x speed");
        Frame(EventType.MouseDrag,488,329);Check(Get<float>("MzParachuteScale")==20,"slider clamps at 20x Flash speed");
        Frame(EventType.MouseUp,311,329);Check(Get<float>("MzParachuteScale")==10.5f&&Get<int>("MzDragMode")==0&&GUIUtility.hotControl==0,"slider midpoint is 10.5x and releases menu input ownership");
        Set("MzLanguage",1);Check(((string)Run("MzUiText","Tốc độ nhảy dù · 2.3x")).StartsWith("Parachute speed"),"English speed label is translated");
        Set("MzParachuteEnabled",false);ChuteFrame();Check(!Methods.Keys.Any(n=>n.StartsWith("MzGuest")),"guest reset stays absent");
        File.WriteAllText(Path.Combine(Path.GetDirectoryName(args[0]),"native-r1423-checks.json"),new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(new{checks=Checks-before,actualVm=true,nativeCaps=true,brOnly=true,ownershipRestored=true,deviceVerified=false}));
        Console.WriteLine("PASS: R14.23 "+(Checks-before)+" checks; BR parachute caps,phase gating,baseline math,native updates,teardown,setter failures,and persistent slider.");
    }
}
