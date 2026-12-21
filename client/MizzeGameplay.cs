using System;
using UnityEngine;
namespace COW.GamePlay
{
    public partial class SceneEditBoxSelectTool
    {
        public static JNHPMNJDKEN MzChangedAim;
        public static Player MzAimOwner;
        public static GameObject MzAppliedObject;
        public static Collider MzAppliedCollider;
        public static GameObject MzOldAimObject;
        public static Collider MzOldAimCollider;
        public static Vector3 MzOldHpc,MzOldDoj,MzOldDirection,MzOldOrigin,MzOldOnm,MzAppliedPoint,MzAppliedDirection,MzAppliedOrigin;
        public static EPKKBKAKNIP MzOldDkp,MzAppliedHitType;
        public static short MzOldClo;
        public static bool MzOldEfm,MzOldCeo;
        public static long MzChanceSeed;
        public static int MzChanceFrame;
        public static bool MzChanceAccepted;
        // One head/body choice per game frame. Repeated getter reads cannot
        // re-roll the same frame; a body outcome is an explicit body hit route.
        public static bool MzSilentHeadAllowed()
        {
            float chance=Mathf.Clamp(MzHeadChance,0,100);if(chance>=100)return true;if(chance<=0)return false;int frame=Time.frameCount;
            if(frame!=MzChanceFrame){MzChanceFrame=frame;if(MzChanceSeed==0)MzChanceSeed=1;MzChanceSeed=(MzChanceSeed*48271)%2147483647;MzChanceAccepted=MzChanceSeed%100<chance;}return MzChanceAccepted;
        }
        public static bool MzEnemy(Player p){return p!=null&&!p.IsLocalPlayer()&&p.CurHP>0&&!p.IsLocalTeammate(false)&&!p.IsLocalTeammate(true)&&p.gameObject!=null&&p.gameObject.activeInHierarchy&&p.RootTransform!=null&&p.GetHeadTF()!=null;}
        public static bool MzProject(Camera cam,Vector3 world,out Vector2 screen){screen=new Vector2();if(!MzPoint(world))return false;Vector3 p=cam.WorldToScreenPoint(world);if(!MzPoint(p)||p.z<=0)return false;screen.x=p.x;screen.y=(MzBuilding?MzEspHeight:Screen.height)-p.y;return true;}
        public static void MzBox(float x,float y,float w,float h)
        {
            if(MzSwitch[2]){float arm=Math.Min(Math.Min(w,h)*.5f,Math.Max(5*MzEspPointScale(),Math.Min(w*.22f,h*.22f))),cw=arm,ch=arm;MzLine(x,y,x+cw,y,1.0f);MzLine(x,y,x,y+ch,1.0f);MzLine(x+w-cw,y,x+w,y,1.0f);MzLine(x+w,y,x+w,y+ch,1.0f);MzLine(x,y+h,x+cw,y+h,1.0f);MzLine(x,y+h-ch,x,y+h,1.0f);MzLine(x+w-cw,y+h,x+w,y+h,1.0f);MzLine(x+w,y+h-ch,x+w,y+h,1.0f);}
            else {MzLine(x,y,x+w,y,1.0f);MzLine(x,y+h,x+w,y+h,1.0f);MzLine(x,y,x,y+h,1.0f);MzLine(x+w,y,x+w,y+h,1.0f);}
        }
        // Fixed screen-coordinate scratch space: no Player/Transform survives a sample.
        public static float[] MzProjectedX,MzProjectedY;
        public static bool[] MzProjectedValid;
        public static string[] MzDistanceLabels;
        public static void MzProjectionScratch()
        {
            if(MzProjectedX!=null)return;MzProjectedX=new float[11];MzProjectedY=new float[11];MzProjectedValid=new bool[11];
        }
        public static void MzProjectSlot(Camera camera,int slot,Vector3 world)
        {
            Vector2 point;bool valid=MzProject(camera,world,out point);MzProjectedValid[slot]=valid;if(valid){MzProjectedX[slot]=point.x;MzProjectedY[slot]=point.y;}
        }
        public static void MzProjectedEdge(int first,int second)
        {
            var valid=MzProjectedValid;if(!valid[first]||!valid[second])return;var x=MzProjectedX;var y=MzProjectedY;MzLine(x[first],y[first],x[second],y[second],1.5f);
        }
        public static string MzDistanceLabel(float distance)
        {
            if(MzDistanceLabels==null)MzDistanceLabels=new string[501];int value=(int)Mathf.Clamp(distance,0,500);var labels=MzDistanceLabels;
            if(labels[value]==null)labels[value]=value.ToString()+" m";return labels[value];
        }
        public static void MzBox3D(Camera cam,Vector3 root,Vector3 head)
        {
            MzProjectionScratch();float half=Mathf.Clamp((head.y-root.y)*.22f,.15f,1);
            MzProjectSlot(cam,0,new Vector3(root.x-half,root.y,root.z-half));MzProjectSlot(cam,1,new Vector3(root.x+half,root.y,root.z-half));
            MzProjectSlot(cam,2,new Vector3(root.x+half,root.y,root.z+half));MzProjectSlot(cam,3,new Vector3(root.x-half,root.y,root.z+half));
            MzProjectSlot(cam,4,new Vector3(root.x-half,head.y,root.z-half));MzProjectSlot(cam,5,new Vector3(root.x+half,head.y,root.z-half));
            MzProjectSlot(cam,6,new Vector3(root.x+half,head.y,root.z+half));MzProjectSlot(cam,7,new Vector3(root.x-half,head.y,root.z+half));
            MzProjectedEdge(0,1);MzProjectedEdge(1,2);MzProjectedEdge(2,3);MzProjectedEdge(3,0);MzProjectedEdge(4,5);MzProjectedEdge(5,6);MzProjectedEdge(6,7);MzProjectedEdge(7,4);MzProjectedEdge(0,4);MzProjectedEdge(1,5);MzProjectedEdge(2,6);MzProjectedEdge(3,7);
        }
        public static void MzSampleEsp()
        {
            MzEspCacheInit();MzEspGeometryValid=false;MzSampledPlayers=0;
            try{
                var camera=MzEspCamera;var match=MzEspMatch;if(camera==null||match==null||!MzSwitch[0])return;
                if(!MzSwitch[1]&&!MzSwitch[4]&&!MzSwitch[5]&&!MzSwitch[6]&&!MzSwitch[7]&&!MzSwitch[8]&&!MzSwitch[9]&&!MzSwitch[10])return;
                Vector3 origin=camera.transform.position;if(!MzPoint(origin))return;var players=match.ICECFHAFBJC();if(players==null)return;
                int count=players.Count;if(count>128)count=128;
                int first=MzEspScanCursor;if(first<0||first>=count)first=0;
                for(int visited=0;visited<count;visited++){
                    if(visited>0&&Time.realtimeSinceStartup-MzEspSampleStarted>.012f)break;int i=first+visited;if(i>=count)i-=count;MzEspScanCursor=i+1;if(MzEspScanCursor>=count)MzEspScanCursor=0;
                    try{
                        if(i>=players.Count)break;var player=players[i] as Player;if(!MzEnemy(player))continue;
                        Vector3 root=player.RootTransform.position,head=player.GetHeadTF().position;if(!MzPoint(root)||!MzPoint(head))continue;float distance=Vector3.Distance(root,origin);if(!MzFinite(distance)||distance>MzRange)continue;
                        Vector2 feet,top;if(!MzProject(camera,root,out feet)||!MzProject(camera,head,out top))continue;
                        float h=feet.y-top.y,w=h*.5f,x=(feet.x+top.x)*.5f-w*.5f;if(!MzFinite(h)||h<=.5f||h>Screen.height*2||x+w<0||x>Screen.width||feet.y<0||top.y>Screen.height)continue;
                        int actor=-1;bool known=false;for(int slot=0;slot<MzEspCacheCount;slot++){if(MzEspAlive[slot]&&System.Object.ReferenceEquals(MzEspActors[slot],player)){actor=slot;known=true;break;}if(!MzEspAlive[slot]&&actor<0)actor=slot;}
                        if(known)continue;if(actor<0){if(MzEspCacheCount>=64){actor=MzEspReclaim(camera);if(actor<0)continue;}else actor=MzEspCacheCount++;}
                        MzEspCacheActor(player,actor,root,head,player.CurHP,distance,i);MzEspGeometryValid=false;MzSampledPlayers++;
                    }catch(Exception){}
                }
            }catch(Exception){}
        }
        public static Player MzPickTarget()
        {
            var previous=MzAimTarget;MzDropTarget();if(!MzOnMainThread())return null;
            var cam=Camera.main;var match=COW.GameFacade.CurrentMatch();if(cam==null||match==null)return null;var cameraTransform=cam.transform;if(cameraTransform==null)return null;
            Vector3 origin=cameraTransform.position;if(!MzPoint(origin))return null;var list=match.ICECFHAFBJC();if(list==null)return null;
            bool directCover=MzSwitch[11]&&!MzSwitch[12]&&!MzAimDragEnabled;var coverLocal=directCover?COW.GameFacade.GetLocalPlayerOrObServer():null;int coverChecks=0;
            Player best=null;float bestScore=Single.MaxValue,bestMeters=Single.MaxValue,rangeSquared=MzRange*MzRange,start=Time.realtimeSinceStartup;int bestBucket=Int32.MaxValue;bool retained=false;
            int count=list.Count;if(count>128)count=128;int first=MzAimCursor;if(first<0||first>=count)first=0;float cx=Screen.width*.5f,cy=Screen.height*.5f;
            for(int visited=0;visited<count;visited++){
                if(visited>0&&Time.realtimeSinceStartup-start>.003f)break;int i=first+visited;if(i>=count)i-=count;MzAimCursor=i+1;if(MzAimCursor>=count)MzAimCursor=0;
                try{
                    if(i>=list.Count)break;var p=list[i] as Player;if(p==null||p.IsLocalPlayer())continue;
                    var obj=p.gameObject;if(obj==null||!obj.activeInHierarchy||p.CurHP<=0||!MzAimTargetAllowed(p)||p.IsLocalTeammate(false)||p.IsLocalTeammate(true))continue;
                    var root=p.RootTransform;var bone=MzSwitch[11]&&MzAimNeck&&!MzSwitch[12]?p.NeckBone:p.GetHeadTF();if(root==null||bone==null)continue;Vector3 position=root.position,point=MzSwitch[11]?MzNormalAimPoint(p):MzSilentBone==1&&p.NeckBone!=null?p.NeckBone.position:MzSilentBone==2?MzChestPoint(p):bone.position;if(!MzPoint(position)||!MzPoint(point))continue;
                    float rx=position.x-origin.x,ry=position.y-origin.y,rz=position.z-origin.z,range=rx*rx+ry*ry+rz*rz;if(!MzFinite(range)||range>rangeSquared)continue;
                    Vector3 projected=cam.WorldToScreenPoint(point);float meters=Mathf.Sqrt(range);float score=MzAimScopeScore(projected.x,Screen.height-projected.y,projected.z,meters);if(score==Single.MaxValue)continue;
                    int bucket=(int)Math.Floor(score*500);bool same=System.Object.ReferenceEquals(p,previous);
                    if(bucket<bestBucket||(bucket==bestBucket&&((same&&!retained)||(same==retained&&(score<bestScore||(score==bestScore&&meters<bestMeters)))))){
                        if(directCover&&!MzAimThroughWalls){if(coverChecks++>=8)continue;if(!MzAimVisible(coverLocal,p,origin,point)||MzAutoCoverState!=3)continue;}
                        bestScore=score;bestMeters=meters;bestBucket=bucket;retained=same;best=p;MzAimPoint=point;MzAimScreen=new Vector2(projected.x,Screen.height-projected.y);MzAimTargetInFront=projected.z>.001f;
                    }
                }catch(Exception){}
            }
            if(best!=null){MzAimTarget=best;MzAimMatch=match;MzAimCamera=cam;MzAimOrigin=origin;MzAimStamp=Time.realtimeSinceStartup;}return best;
        }
        public static void MzRunAim()
        {
            if(!MzOnMainThread()||MzAimRunning||MzSilentRunning)return;MzAimRunning=true;
            try {
                if(!MzAuthorized()){MzResetAim();return;}
                if(!MzInitialized||(!MzSwitch[11]&&!MzSwitch[12]&&!MzAimDragEnabled)){MzResetAim();return;}
                var local=COW.GameFacade.GetLocalPlayerOrObServer();if(local==null||!local.IsLocalPlayer()){MzResetAim();return;}var localObject=local.gameObject;
                if(localObject==null||!localObject.activeInHierarchy||local.RootTransform==null||local.CurHP<=0||local.IsDieing){MzResetAim();return;}
                MzAimBodySample(local,COW.GameFacade.CurrentMatch());
                bool firing=MzAimBodyEnabled?MzAimBodySignal(local):local.IsFiring();bool always=MzSwitch[11]&&!MzAimDragEnabled&&!MzSwitch[12]&&MzAimActivation==1;if(!firing&&!always&&!MzSwitch[12]){MzResetAim();return;}
                if(MzAimDragEnabled&&!MzDragAimActive()){MzResetAim();return;}
                int frame=Time.frameCount;if(MzAimFrame==frame)return;MzAimFrame=frame;MzRestoreSilent();
                // Keep a fresh silent snapshot while idle: the first weapon getter
                // can precede this frame's OnGUI after the trigger is pressed.
                float idleAge=Time.realtimeSinceStartup-MzAimStamp;
                if(!firing&&!always&&MzAimTarget!=null&&idleAge>=0&&idleAge<.04f&&System.Object.ReferenceEquals(COW.GameFacade.CurrentMatch(),MzAimMatch)&&Camera.main==MzAimCamera&&MzAimTargetAllowed(MzAimTarget)&&MzAimTarget.CurHP>0)return;
                if(MzPickTarget()==null)return;
                if(!MzAimActivationAllows(local)){MzResetAim();return;}
                if(MzAimDragEnabled)MzAimPoint=MzDragAimPoint(MzAimTarget);
                if(MzSwitch[14]&&MzAimTargetInFront){MzTint(1,.76f,.3f,1);MzLine(Screen.width*.5f,Screen.height*.5f,MzAimScreen.x,MzAimScreen.y,1.5f);}
                if(MzSwitch[11]||MzAimDragEnabled){Vector3 direction=MzAimPoint-MzAimOrigin;float length=direction.x*direction.x+direction.y*direction.y+direction.z*direction.z;if(MzPoint(direction)&&MzFinite(length)&&length>.0001f&&MzAimTarget!=null){if(MzAimDragEnabled)MzDragAimRotate(local,direction);else {if(MzAimBodyEnabled)MzBodyRotate(local,MzAimPoint);else local.SetAimRotation(Quaternion.LookRotation(direction),true);if(MzAimBodyEnabled||MzAimChest)MzBodySyncShot(local);}}}
            }catch(Exception){MzResetAim();}finally{MzAimRunning=false;}
        }
        public static bool MzSame(Vector3 a,Vector3 b){return a.x==b.x&&a.y==b.y&&a.z==b.z;}
        public static bool MzSilentApplied(JNHPMNJDKEN a)
        {
            return a!=null&&System.Object.ReferenceEquals(a.GNJEAJLMLOD,MzAppliedObject)&&System.Object.ReferenceEquals(a.FDLEJHEJIOO,MzAppliedCollider)&&MzSame(a.IOOEGEGOKKM,MzAppliedPoint)&&MzSame(a.FNGPECCEDNC,MzAppliedPoint)&&MzSame(a.DMHAABEHJFF,MzAppliedDirection)&&MzSame(a.DBLKHBPJNBJ,MzAppliedOrigin)&&MzSame(a.IDLCMKAOCBK,MzAppliedOrigin)&&a.IPHCIFLEPML==MzAppliedHitType&&!a.NHKCHAMMHNI&&!a.LOGJFDGHMJL&&a.LPEFMMIGMNB==0;
        }
        public static void MzRestoreSilent()
        {
            try {
                var a=MzChangedAim;
                // Restore each field only while it is still our value. A native
                // rewrite of one field must not leave all other owned values stuck.
                if(a!=null&&MzAimOwner!=null&&System.Object.ReferenceEquals(MzAimOwner.AHIECPJOJOL,a)){
                    if(System.Object.ReferenceEquals(a.GNJEAJLMLOD,MzAppliedObject))a.GNJEAJLMLOD=MzOldAimObject!=null?MzOldAimObject:null;
                    if(System.Object.ReferenceEquals(a.FDLEJHEJIOO,MzAppliedCollider))a.FDLEJHEJIOO=MzOldAimCollider!=null?MzOldAimCollider:null;
                    if(MzSame(a.IOOEGEGOKKM,MzAppliedPoint))a.IOOEGEGOKKM=MzOldHpc;if(MzSame(a.FNGPECCEDNC,MzAppliedPoint))a.FNGPECCEDNC=MzOldDoj;
                    if(MzSame(a.DMHAABEHJFF,MzAppliedDirection))a.DMHAABEHJFF=MzOldDirection;if(MzSame(a.DBLKHBPJNBJ,MzAppliedOrigin))a.DBLKHBPJNBJ=MzOldOrigin;if(MzSame(a.IDLCMKAOCBK,MzAppliedOrigin))a.IDLCMKAOCBK=MzOldOnm;
                    if(a.IPHCIFLEPML==MzAppliedHitType)a.IPHCIFLEPML=MzOldDkp;if(!a.NHKCHAMMHNI)a.NHKCHAMMHNI=MzOldEfm;if(!a.LOGJFDGHMJL)a.LOGJFDGHMJL=MzOldCeo;if(a.LPEFMMIGMNB==0)a.LPEFMMIGMNB=MzOldClo;
                }
            }catch(Exception){}finally{MzChangedAim=null;MzAimOwner=null;MzOldAimObject=null;MzOldAimCollider=null;MzAppliedObject=null;MzAppliedCollider=null;MzSilentFrame=-1;}
        }
        public static void MzSilent(Player local,JNHPMNJDKEN result)
        {
            // The weapon getter may run many times or from worker threads. Never
            // discover targets or call camera APIs here. Consume one short-lived
            // snapshot prepared by the driver's main-thread repaint instead.
            if(!MzInitialized||!MzOnMainThread()||MzSilentRunning||MzAimRunning||MzRendering)return;
            if((MzAimBodyEnabled||MzAimChest)&&!MzSwitch[12]){MzSilentRunning=true;try{MzBodySyncShot(local);}catch(Exception){MzBodyRestoreShot();}finally{MzSilentRunning=false;}return;}
            if(!MzSwitch[12]&&MzChangedAim==null)return;MzSilentRunning=true;
            try {
                if(local==null||!local.IsLocalPlayer())return;var localObject=local.gameObject;
                if(!MzAuthorized()||(!MzSwitch[12])||result==null||localObject==null||!localObject.activeInHierarchy||local.RootTransform==null||local.CurHP<=0||local.IsDieing){MzRestoreSilent();MzDropTarget();return;}
                if(!local.IsFiring()){MzRestoreSilent();return;}
                bool preferHead=MzSilentBone!=2&&MzSilentHeadAllowed();
                int frame=Time.frameCount;var target=MzAimTarget;float age=Time.realtimeSinceStartup-MzAimStamp;
                if(age<0||age>.1f||frame-MzAimFrame>2||target==null||!System.Object.ReferenceEquals(COW.GameFacade.CurrentMatch(),MzAimMatch)){MzRestoreSilent();MzDropTarget();return;}
                var obj=target.gameObject;var head=target.GetHeadTF();
                if(obj==null||!obj.activeInHierarchy||head==null||target.CurHP<=0||!MzAimTargetAllowed(target)||target.IsLocalTeammate(false)||target.IsLocalTeammate(true)){MzRestoreSilent();MzDropTarget();return;}
                if(MzSilentFrame==frame&&MzSilentWasHead==preferHead&&MzAppliedCollider!=null&&(preferHead?target.HeadCollider==MzAppliedCollider:MzAppliedCollider.enabled)&&System.Object.ReferenceEquals(result,MzChangedAim)&&MzSilentApplied(result))return;MzRestoreSilent();
                Collider collider;Vector3 point;if(preferHead){collider=target.HeadCollider;point=MzSilentBone==1&&target.NeckBone!=null?target.NeckBone.position:head.position;}else {if(!MzBodyHit(target,out collider,out point))return;if(MzSilentBone==2)point=MzChestPoint(target);}
                Vector3 origin=local.AimStartPostion,delta=point-origin;float length=delta.x*delta.x+delta.y*delta.y+delta.z*delta.z;if(collider==null||!MzPoint(point)||!MzPoint(origin)||!MzFinite(length)||length<=.0001f)return;Vector3 direction=Vector3.Normalize(delta);if(!MzPoint(direction))return;MzSilentWasHead=preferHead;
                MzChangedAim=result;MzAimOwner=local;MzAppliedObject=obj;MzAppliedCollider=collider;MzOldAimObject=result.GNJEAJLMLOD;MzOldAimCollider=result.FDLEJHEJIOO;MzOldHpc=result.IOOEGEGOKKM;MzOldDoj=result.FNGPECCEDNC;MzOldDirection=result.DMHAABEHJFF;MzOldOrigin=result.DBLKHBPJNBJ;MzOldOnm=result.IDLCMKAOCBK;MzOldDkp=result.IPHCIFLEPML;MzOldEfm=result.NHKCHAMMHNI;MzOldCeo=result.LOGJFDGHMJL;MzOldClo=result.LPEFMMIGMNB;MzAppliedPoint=point;MzAppliedOrigin=origin;MzAppliedDirection=direction;
                result.GNJEAJLMLOD=obj;result.FDLEJHEJIOO=collider;result.IOOEGEGOKKM=point;result.FNGPECCEDNC=point;result.DMHAABEHJFF=direction;result.DBLKHBPJNBJ=origin;result.IDLCMKAOCBK=origin;MzAppliedHitType=preferHead?EPKKBKAKNIP.Head:EPKKBKAKNIP.Body;result.IPHCIFLEPML=MzAppliedHitType;result.NHKCHAMMHNI=false;result.LOGJFDGHMJL=false;result.LPEFMMIGMNB=0;MzSilentFrame=frame;
            }catch(Exception){MzRestoreSilent();MzDropTarget();}finally{MzSilentRunning=false;}
        }
    }
}
