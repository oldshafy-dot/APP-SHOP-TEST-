using System;
using System.IO;
using UnityEngine;
using COW.GamePlay;
using COW;
unsafe static partial class MizzeRuntimeTest
{
    static void ChatFrame(){Time.Frame++;Time.Now+=.2f;Run("MzChatTick");}
    static void ChatMessage(string text,uint sender,bool team=false)
    {
        var message=new ClientInGameChatMessage {MessageContent=text,PlayerID=sender};
        if(team)GCommon.UIModelManager.ChatModel.Team.Add(message);else GCommon.UIModelManager.ChatModel.All.Add(message);
    }
    static void NativeChatEspChecks(string[] args)
    {
        int before=Checks;Player local,target;R11Setup(out local,out target);GCommon.UIModelManager.ChatModel=new UIModelInGameChat();
        var switches=Get<bool[]>("MzSwitch");switches[0]=false;switches[11]=true;switches[13]=true;
        ChatMessage("/mizze on esp",local.HitFlyId);ChatFrame();Check(!switches[0],"old history is seeded without replaying commands on entering match");
        ChatMessage("/mizze on esp",local.HitFlyId);ChatFrame();Check(switches[0],"own in-match on command enables ESP through the actual VM/model path");
        Check(switches[11]&&switches[13],"chat command changes only ESP master and preserves AIM/FOV switches");
        ChatMessage("/mizze off esp",999);ChatFrame();Check(switches[0],"another player cannot control local ESP with chat");
        ChatMessage("/mizze off esp",local.HitFlyId,true);ChatFrame();Check(!switches[0],"own team-chat off command disables ESP");
        int applied=Get<int>("MzChatCommandsApplied");ChatFrame();ChatFrame();Check(Get<int>("MzChatCommandsApplied")==applied,"polling existing records never repeats a command");
        foreach(string bad in new[]{"hello /mizze on esp","/mizze on aimbot","/mizze on esp extra","/mizze on","/mizzes on esp"}){ChatMessage(bad,local.HitFlyId);ChatFrame();Check(!switches[0],"ordinary, malformed and unrelated command has no effect: "+bad);}
        ChatMessage("  /MIZZE ON ESP  ",local.HitFlyId);ChatFrame();Check(switches[0],"command matching accepts letter case and surrounding spaces");
        switches[0]=false;Set("MzOpen",false);Set("MzUiHidden",true);ChatMessage("/mizze on esp",local.HitFlyId);Time.Now+=.2f;Frame(EventType.Repaint);
        Check(switches[0],"chat commands work with both menu and floating logo hidden");Set("MzUiHidden",false);
        var match=GameFacade.Match;GameFacade.Match=null;ChatMessage("/mizze off esp",local.HitFlyId);ChatFrame();Check(switches[0],"lobby/no-match context cannot apply commands");
        GameFacade.Match=match;ChatFrame();Check(switches[0],"old off command is not replayed when match returns");
        ChatMessage("/mizze off esp",local.HitFlyId);Set("MzLeaseDeadline",0f);ChatFrame();Check(switches[0],"expired Mizze lease cannot apply chat commands");
        Set("MzLeaseDeadline",100000f);ChatFrame();Check(switches[0],"restoring authorization does not replay commands from locked history");
        ChatMessage("/mizze off esp",local.HitFlyId);ChatFrame();Check(!switches[0],"a fresh valid command works after authorization returns");
        File.WriteAllText(Path.Combine(Path.GetDirectoryName(args[0]),"native-chat-esp-checks.json"),new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(new{checks=Checks-before,actualVm=true,ownSenderOnly=true,chatAndTeamChat=true,noHistoryReplay=true,onlyEspMasterChanged=true,hiddenMenuWorks=true,deviceVerified=false}));
        Console.WriteLine("PASS: chat ESP "+(Checks-before)+" checks; own/team messages, hidden menu, duplicate/history and authorization gates.");
    }
}
