using System;
using System.IO;
using System.Collections;
using System.Linq;
using System.Web.Script.Serialization;
using UnityEngine;
using UnityEngine.Networking;
using COW.GamePlay;
unsafe static partial class MizzeRuntimeTest
{
    static void R1415Render(){Time.Frame++;Time.Now+=.016f;Run("MzRender");}
    static void NativeR1415Checks(string[] args)
    {
        int before=Checks;Player local,human;R11Setup(out local,out human);
        var sw=Get<bool[]>("MzSwitch");Array.Clear(sw,0,sw.Length);sw[0]=true;sw[1]=true;sw[5]=true;sw[10]=true;
        var bot=Enemy(-.3f);bot.IsClientBot=true;var roster=new CountedRoster();roster.Add(human);roster.Add(bot);
        COW.GameFacade.Match=new HGLGCJPLLHH {Players=roster};Render();Set("MzNextEsp",Time.Now+.2f);
        var actors=Get<Player[]>("MzEspActors");Check(actors.Length==16&&actors[0]==human&&actors[1]==bot,"live identities have a hard sixteen-actor bound");
        var old=Get<Vector3[]>("MzVertices")[0];human.Root.position=human.Root.position+new Vector3(.2f,0,0);human.Head.position=human.Head.position+new Vector3(.2f,0,0);int reads=roster.Reads;
        R1415Render();Check(Get<Vector3[]>("MzEspWorld")[1].x==human.Root.position.x&&Get<Vector3[]>("MzVertices")[0].x>old.x,"actor motion updates exact native position between discovery samples with a stationary camera");
        Check(roster.Reads==reads+2,"live update checks only cached roster slots, not a full discovery pass");
        human.HP=70;R1415Render();Check(Get<int[]>("MzEspHp")[0]==70,"health updates alongside geometry between discovery samples");
        human.Downed=true;R1415Render();Check(Get<int>("MzPeople")==0&&Get<int>("MzBots")==1&&!Get<Player[]>("MzEspActors").Contains(human),"downed actor disappears on the next frame and releases references");
        bot.HP=0;R1415Render();Check(Get<int>("MzPeople")==0&&Get<int>("MzBots")==0&&Get<string>("MzCountText")=="Clear","death clears geometry and visible counters without waiting for snapshot cadence");
        human.Downed=false;bot.HP=100;Render();Set("MzNextEsp",Time.Now+.2f);roster.RemoveAt(0);R1415Render();
        Check(Get<int>("MzPeople")==0&&Get<int>("MzBots")==1&&!Get<Player[]>("MzEspActors").Contains(human),"roster removal/reordering rebuilds once in the same frame without old ghosts");
        var replacement=Enemy(.8f);roster[0]=replacement;R1415Render();Check(Get<int>("MzPeople")==1&&Get<int>("MzBots")==0&&Get<Player[]>("MzEspActors")[0]==replacement&&!Get<Player[]>("MzEspActors").Contains(bot),"a reused roster slot cannot masquerade as its previous actor");
        replacement.FailHP=true;R1415Render();Check(Get<int>("MzPeople")==0&&Get<int>("MzQuadCount")==0,"native getter failure drops geometry instead of replaying the previous mesh");replacement.FailHP=false;
        sw[7]=true;Render();Set("MzNextEsp",Time.Now+.2f);replacement.Neck.position=replacement.Neck.position+new Vector3(.1f,0,0);R1415Render();
        Check(Get<Vector3[]>("MzEspWorld")[2].x==replacement.Neck.position.x,"enabled skeleton follows live native bone positions between samples");
        int meshes=Mesh.Created,textures=Texture2D.Created;var buffer=Get<Player[]>("MzEspActors");for(int i=0;i<20;i++)R1415Render();
        Check(Mesh.Created==meshes&&Texture2D.Created==textures&&System.Object.ReferenceEquals(buffer,Get<Player[]>("MzEspActors")),"steady live updates reuse fixed arrays, meshes and textures");
        COW.GameFacade.Match=null;R1415Render();Check(Get<Player[]>("MzEspActors").All(x=>x==null)&&Get<GameObject[]>("MzEspObjects").All(x=>x==null),"match teardown releases every retained identity");Run("MzReleaseEspResources");Check(Get<Player[]>("MzEspActors")==null,"idle release frees live cache buffers");
        Set("MzRequest",null);Set("MzKeyHash",new string('a',64));Time.Now=5000;PendingSignature();
        var proof=SignaturePayload();SubmitSigned(SignedEnvelope(proof,args[0]));float deadline=Get<float>("MzLeaseDeadline");
        Check((bool)Run("MzAuthorized")&&deadline==Time.Now+30&&Get<float>("MzNextRefresh")==Time.Now+10,"direct V9 short lease renews after ten seconds");
        Time.Now+=10;Run("MzBeginRead");var request=Get<UnityWebRequest>("MzRequest");Check(!request.Body.Contains("sessionSeconds")&&!request.Body.Contains("\"v\":")&&request.Body.Contains("\"claim\":false")&&request.Url=="https://144.79.172.172/v9/lease","direct V9 refresh retains a short lease and never reclaims an authenticated device");
        request.responseCode=503;request.isDone=true;Run("MzLicensePoll");Check((bool)Run("MzAuthorized")&&Get<float>("MzLeaseDeadline")==deadline,"temporary outage preserves only the original signed deadline");
        Time.Now=deadline;Check(!(bool)Run("MzAuthorized"),"short session expires exactly with no offline extension");
        PendingSignature();proof=SignaturePayload();proof["expiresAt"]=1791633630001L;SubmitSigned(SignedEnvelope(proof,args[0]));Check(!(bool)Run("MzAuthorized"),"even a signed proof cannot exceed the thirty-second cap");
        Run("MzBeginRead");request=Get<UnityWebRequest>("MzRequest");request.responseCode=400;request.isDone=true;Run("MzLicensePoll");Check(!Fields.ContainsKey("MzSessionLegacy")&&!(bool)Run("MzAuthorized"),"HTTP400 never downgrades the protocol");
        Check(Get<float>("MzNextRefresh")>Time.Now,"bad requests back off without a compatibility loop");
        PendingSignature();proof=SignaturePayload();SubmitSigned(SignedEnvelope(proof,args[0]));Check((bool)Run("MzAuthorized"),"fresh valid direct V9 proof resumes normally");
        Run("MzBeginRead");request=Get<UnityWebRequest>("MzRequest");request.responseCode=403;request.isDone=true;Run("MzLicensePoll");Check(!(bool)Run("MzAuthorized"),"explicit revocation invalidates an existing session immediately");
        File.WriteAllText(Path.Combine(Path.GetDirectoryName(args[0]),"native-r1415-checks.json"),new JavaScriptSerializer().Serialize(new{checks=Checks-before,liveActorsBounded=16,sessionSeconds=30,refreshSeconds=10,offlineGrace=false,oldApiFallback=false,deviceVerified=false}));
        Console.WriteLine("PASS: R14.15 "+(Checks-before)+" checks; live ESP, stale identity/death cleanup, short signed sessions and no protocol downgrade.");
    }
}
