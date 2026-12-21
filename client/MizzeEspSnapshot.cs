using System;
using UnityEngine;
namespace COW.GamePlay
{
    public partial class SceneEditBoxSelectTool
    {
        // At most sixty-four live identities, released on every sample/teardown.
        // Fixed roster slots validate membership without a full per-frame scan.
        public static Vector3[] MzEspWorld;
        public static Player[] MzEspActors;
        public static GameObject[] MzEspObjects;
        public static int[] MzEspRosterSlots;
        public static bool[] MzEspAlive;
        public static bool[] MzEspWorldValid;
        public static int[] MzEspHp,MzEspMaxHp;
        public static bool[] MzEspBots;
        public static string[] MzEspNames,MzEspDistances,MzEspHpText;
        public static int MzEspCacheCount,MzEspScanCursor;
        public static bool MzEspGeometryValid;
        public static Vector3 MzEspViewPosition;
        public static Quaternion MzEspViewRotation;
        public static float MzEspViewFov;
        public static bool MzEspRotationSame(Quaternion a,Quaternion b){return a.x==b.x&&a.y==b.y&&a.z==b.z&&a.w==b.w;}
        public static void MzEspCacheInit()
        {
            if(MzEspWorld!=null)return;MzEspWorld=new Vector3[704];MzEspWorldValid=new bool[704];MzEspHp=new int[64];MzEspHpText=new string[64];MzEspMaxHp=new int[64];MzEspNames=new string[64];MzEspDistances=new string[64];MzEspBots=new bool[64];
            MzEspActors=new Player[64];MzEspObjects=new GameObject[64];MzEspRosterSlots=new int[64];MzEspAlive=new bool[64];
        }
        public static void MzEspCacheClear()
        {
            MzEspCacheCount=0;MzEspScanCursor=0;MzEspGeometryValid=false;MzCountValid=false;if(MzEspNames!=null)for(int i=0;i<64;i++){MzEspNames[i]=null;MzEspDistances[i]=null;MzEspActors[i]=null;MzEspObjects[i]=null;MzEspAlive[i]=false;}
        }
        public static int MzEspReclaim(Camera camera) {
            for(int actor=0;actor<MzEspCacheCount;actor++){
                if(!MzEspAlive[actor])return actor;int k=actor*11;Vector2 feet,top;
                if(!MzProject(camera,MzEspWorld[k+1],out feet)||!MzProject(camera,MzEspWorld[k],out top)){MzEspDropSlot(actor);return actor;}
                float h=feet.y-top.y,w=h*.58f,x=(feet.x+top.x)*.5f-w*.5f;
                if(h<=.5f||x+w<0||x>Screen.width||feet.y<0||top.y>Screen.height){MzEspDropSlot(actor);return actor;}
            }return -1;
        }
        public static Transform MzEspBone(Player p,int bone)
        {
            return bone==0?p.GetHeadTF():bone==1?p.RootTransform:bone==2?p.NeckBone:bone==3?p.ArmBoneLeft:bone==4?p.HandBoneLeft:bone==5?p.ArmBoneRight:bone==6?p.HandBoneRight:bone==7?p.LegBoneLeft:bone==8?p.FootBoneLeft:bone==9?p.LegBoneRight:p.FootBoneRight;
        }
        public static void MzEspCaptureBone(Player player,int actor,int bone)
        {
            int index=actor*11+bone;MzEspWorldValid[index]=false;
            try{var transform=MzEspBone(player,bone);if(transform==null)return;MzEspWorld[index]=transform.position;MzEspWorldValid[index]=MzPoint(MzEspWorld[index]);}catch(Exception){MzEspWorldValid[index]=false;}
        }
        public static void MzEspCacheActor(Player player,int actor,Vector3 root,Vector3 head,int hp,float distance,int rosterSlot)
        {
            int start=actor*11;for(int b=0;b<11;b++)MzEspWorldValid[start+b]=false;
            MzEspWorld[start]=head;MzEspWorld[start+1]=root;MzEspWorldValid[start]=true;MzEspWorldValid[start+1]=true;
            if(MzSwitch[7])for(int b=2;b<11;b++)MzEspCaptureBone(player,actor,b);
            MzEspHp[actor]=hp;MzEspHpText[actor]=hp.ToString()+" HP";MzEspMaxHp[actor]=0;if(MzSwitch[5]){try{MzEspMaxHp[actor]=player.MaxHP;}catch(Exception){}}MzEspBots[actor]=player.IsClientBot;
            MzEspNames[actor]=null;if(MzSwitch[4]){try{MzEspNames[actor]=MzCachedName(player.NickName,actor);}catch(Exception){}}MzEspDistances[actor]=MzSwitch[6]?MzDistanceLabel(distance):null;
            MzEspActors[actor]=player;MzEspObjects[actor]=player.gameObject;MzEspRosterSlots[actor]=rosterSlot;MzEspAlive[actor]=true;
        }
        public static void MzEspUpdateLive()
        {
            var players=MzEspMatch.ICECFHAFBJC();float age=Time.realtimeSinceStartup-MzEspSampleStarted;
            if(players==null||age<0||age>.25f){MzEspCacheClear();MzNextEsp=0;return;}
            Vector3 origin=MzEspCamera.transform.position;
            for(int actor=0;actor<MzEspCacheCount;actor++){
                if(!MzEspAlive[actor])continue;
                try{
                    int slot=MzEspRosterSlots[actor];var player=MzEspActors[actor];
                    if(player==null){MzEspDropSlot(actor);continue;}
                    if(slot<0||slot>=players.Count||!System.Object.ReferenceEquals(players[slot],player)){slot=-1;int count=players.Count;if(count>128)count=128;for(int candidate=0;candidate<count;candidate++){if(System.Object.ReferenceEquals(players[candidate],player)){slot=candidate;break;}}if(slot<0){MzEspDropSlot(actor);continue;}MzEspRosterSlots[actor]=slot;}
                    if(!MzEnemy(player)||player.gameObject!=MzEspObjects[actor]){MzEspDropSlot(actor);continue;}
                    Vector3 root=player.RootTransform.position,head=player.GetHeadTF().position;float distance=Vector3.Distance(root,origin);
                    if(!MzPoint(root)||!MzPoint(head)||!MzFinite(distance)||distance>MzRange){MzEspDropSlot(actor);continue;}
                    int k=actor*11,hp=player.CurHP,max=0;if(MzSwitch[5]){try{max=player.MaxHP;}catch(Exception){}}bool bot=player.IsClientBot;
                    string label=MzSwitch[6]?MzDistanceLabel(distance):null;string name=null;if(MzSwitch[4]){try{name=MzCachedName(player.NickName,actor);}catch(Exception){}}if(name!=MzEspNames[actor]){MzEspNames[actor]=name;MzEspGeometryValid=false;}
                    if(!MzSame(root,MzEspWorld[k+1])||!MzSame(head,MzEspWorld[k])||hp!=MzEspHp[actor]||max!=MzEspMaxHp[actor]||bot!=MzEspBots[actor]||label!=MzEspDistances[actor])MzEspGeometryValid=false;
                    if(hp!=MzEspHp[actor])MzEspHpText[actor]=hp.ToString()+" HP";MzEspWorld[k]=head;MzEspWorld[k+1]=root;MzEspHp[actor]=hp;MzEspMaxHp[actor]=max;MzEspBots[actor]=bot;MzEspDistances[actor]=label;
                    if(MzSwitch[7])for(int bone=2;bone<11;bone++){
                        int index=k+bone;Vector3 old=MzEspWorld[index];bool valid=MzEspWorldValid[index];MzEspCaptureBone(player,actor,bone);
                        if(valid!=MzEspWorldValid[index]||!MzSame(old,MzEspWorld[index]))MzEspGeometryValid=false;
                    }
                }catch(Exception){MzEspDropSlot(actor);}
            }
        }
        public static void MzEspDropSlot(int actor)
        {
            MzEspAlive[actor]=false;MzEspActors[actor]=null;MzEspObjects[actor]=null;MzEspNames[actor]=null;MzEspDistances[actor]=null;MzEspGeometryValid=false;MzNextEsp=0;
        }
        public static void MzEspCachedSkeleton(Camera camera,int actor,Vector2 head,Vector2 root)
        {
            MzProjectionScratch();MzProjectedX[0]=head.x;MzProjectedY[0]=head.y;MzProjectedX[1]=root.x;MzProjectedY[1]=root.y;MzProjectedValid[0]=true;MzProjectedValid[1]=true;
            for(int b=2;b<11;b++){int k=actor*11+b;MzProjectedValid[b]=false;if(MzEspWorldValid[k])MzProjectSlot(camera,b,MzEspWorld[k]);}
            MzProjectedEdge(0,2);MzProjectedEdge(2,1);MzProjectedEdge(2,3);MzProjectedEdge(3,4);MzProjectedEdge(2,5);MzProjectedEdge(5,6);MzProjectedEdge(1,7);MzProjectedEdge(7,8);MzProjectedEdge(1,9);MzProjectedEdge(9,10);
        }
        public static void MzEspDrawCache(Camera camera)
        {
            var transform=camera.transform;Vector3 position=transform.position;Quaternion rotation=transform.rotation;float fov=camera.fieldOfView;
            if(MzEspGeometryValid&&MzSame(position,MzEspViewPosition)&&MzEspRotationSame(rotation,MzEspViewRotation)&&fov==MzEspViewFov)return;
            MzClearCommands();MzBuilding=true;MzDrawingEsp=true;MzDrawBudget=2048;int people=0,bots=0;bool failed=false;
            try{
                for(int actor=0;actor<MzEspCacheCount&&MzCommandCount+40<=2048&&MzQuadCount+80<=4096;actor++){
                    if(!MzEspAlive[actor])continue;
                    int before=MzCommandCount,quads=MzQuadCount;
                    try{
                        int start=actor*11;Vector3 head=MzEspWorld[start],root=MzEspWorld[start+1];Vector2 top,feet;
                        if(!MzProject(camera,root,out feet)||!MzProject(camera,head,out top))continue;
                        float h=feet.y-top.y,w=h*.58f,x=(feet.x+top.x)*.5f-w*.5f,y=top.y;
                        if(!MzFinite(h)||h<=.5f||h>Screen.height*2||x+w<0||x>Screen.width||y+h<0||y>Screen.height)continue;
                        MzBatchColor=MzKnocked(MzEspActors[actor])?new Color(1,.25f,.25f,.9f):MzEspColor;if(MzSwitch[1]){if(MzSwitch[3])MzBox3D(camera,root,head);else MzBox(x,y,w,h);}
                        float scale=MzEspPointScale(),cx=x+w*.5f;
                        if(MzSwitch[5]){
                            float ratio=MzEspMaxHp[actor]>0?Mathf.Clamp((float)MzEspHp[actor]/MzEspMaxHp[actor],0,1):0;
                            float barX=x+w+1.5f*scale,barW=2.4f*scale;
                            MzTint(0,0,0,.65f);MzFill(barX-scale,y-scale,barW+2*scale,h+2*scale,0);
                            Color hp=ratio<=.25f?new Color(1,.22f,.28f,1):ratio<=.5f?new Color(1,.75f,.20f,1):MzHealthColor;
                            MzTint(hp.r,hp.g,hp.b,1);MzFill(barX,y+h*(1-ratio),barW,h*ratio,0);
                            MzTint(.18f,1,.24f,1);MzEspLabel(new Rect(cx-60*scale,y-(MzSwitch[4]?27:15)*scale,120*scale,14*scale),MzEspHpText[actor],10.5f);
                        }
                        if(MzEspNames[actor]!=null&&MzSwitch[4]){MzTint(.84f,.91f,.88f,.95f);MzEspLabel(new Rect(cx-85*scale,y-12*scale,170*scale,12*scale),MzEspNames[actor],8.5f);}
                        if(MzEspDistances[actor]!=null&&MzSwitch[6]){MzTint(.80f,.84f,.92f,1);MzEspLabel(new Rect(cx-45*scale,y+h+2*scale,90*scale,10*scale),MzEspDistances[actor],8);}
                        MzBatchColor=MzEspColor;
                        if(MzSwitch[10])MzLine(Screen.width*.5f,MzSnaplineStartY(),cx,y+h*.5f,1.0f);
                        if(MzSwitch[7]){MzBatchColor=new Color(1,1,0,1);MzEspCachedSkeleton(camera,actor,top,feet);}
                        if(MzCommandCount>before||MzQuadCount>quads){if(MzEspBots[actor])bots++;else people++;}
                    }catch(Exception){failed=true;MzTrimCommands(before);MzQuadCount=quads;MzBatchDirty=true;}
                }
                MzCommitCounts(people,bots);MzEspViewPosition=position;MzEspViewRotation=rotation;MzEspViewFov=fov;MzEspGeometryValid=!failed;
            }finally{MzBuilding=false;MzDrawingEsp=false;}
        }
    }
}
