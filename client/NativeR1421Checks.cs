using System;
using System.IO;
using UnityEngine;
using COW;
using COW.GamePlay;
unsafe static partial class MizzeRuntimeTest
{
    static void NativeR1421Checks(string[] args)
    {
        int before=Checks;Run("get_UIModelRole");Driver=GameObject.Find("__mizze_driver").Added;Time.Now=10;Set("MzChooseLanguage",false);Set("MzLeaseDeadline",1000f);Set("MzLanguage",args[2]=="--intro-en"?1:0);
        GameFacade.Match=null;GameFacade.Local=null;Run("MzIntroTick");Check(!Get<bool>("MzIntroPlayed")&&AudioSource.Plays==0,"lobby never decodes or plays intro");
        GameFacade.Match=new HGLGCJPLLHH();GameFacade.Local=new Player{Local=false};Run("MzIntroTick");Check(!Get<bool>("MzIntroPlayed")&&AudioSource.Plays==0,"observer/nonlocal player never starts intro");
        GameFacade.Local.Local=true;Set("MzChooseLanguage",true);Run("MzIntroTick");Check(!Get<bool>("MzIntroPlayed"),"wait until language selected");Set("MzChooseLanguage",false);
        Set("MzLeaseDeadline",0f);Run("MzIntroTick");Check(!Get<bool>("MzIntroPlayed"),"unlicensed intro cannot allocate audio");Set("MzLeaseDeadline",1000f);
        Run("MzIntroTick");Check(Get<bool>("MzIntroPlayed")&&AudioSource.Plays==1,"first local match plays exactly once");
        var clip=AudioSource.LastPlayed;Check(clip!=null&&clip.Channels==1&&clip.Frequency==16000,"embedded audio converted into mono PCM clip");
        bool english=args[2]=="--intro-en";Check(clip.name==(english?"Mizze-intro-en":"Mizze-intro-vi")&&clip.Samples==(english?81024:101376),"selected language uses matching supplied recording");
        Check(Get<AudioSource>("MzIntroSource").spatialBlend==0&&!Get<AudioSource>("MzIntroSource").playOnAwake,"2D playback uses own source without extra autoplay");
        Set("MzLanguage",english?0:1);GameFacade.Match=null;Run("MzIntroTick");GameFacade.Match=new HGLGCJPLLHH();for(int n=0;n<20;n++)Run("MzIntroTick");Check(AudioSource.Plays==1,"language change,render events and next match cannot replay intro");
        var source=Get<AudioSource>("MzIntroSource");Time.Now=Get<float>("MzIntroCleanupAt")+1;Run("MzIntroTick");Check(clip.Destroyed&&source.Destroyed&&Get<AudioClip>("MzIntroClip")==null&&Get<AudioSource>("MzIntroSource")==null,"owned clip/source released after playback");
        Check(!Driver.Destroyed&&Get<bool>("MzIntroPlayed"),"cleanup leaves menu driver and session-only played flag intact");
        File.WriteAllText(Path.Combine(Path.GetDirectoryName(args[0]),english?"intro-en-checks.json":"intro-vi-checks.json"),new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(new{checks=Checks-before,language=english?"en":"vi",actualVm=true,onePlaybackPerProcess=true,deviceVerified=false}));
        Console.WriteLine("PASS: intro "+(english?"EN":"VI")+" "+(Checks-before)+" checks; first-match-only,language mapping,2D playback and owned resource cleanup.");
    }
}
