using System;
using UnityEngine;
namespace COW.GamePlay
{
    public partial class SceneEditBoxSelectTool
    {
        public static Texture2D MzRing,MzHeadRing;
        public static Texture2D MzWhite;
        public static Rect[] MzRects;
        public static Color[] MzColors;
        public static Matrix4x4[] MzMatrices;
        public static string[] MzTexts;
        public static int[] MzTextSizes;
        public static Texture[] MzTextures;
        public static bool[] MzRotated;
        public static bool[] MzSolids;
        public static int MzCommandCount,MzEspWidth,MzEspHeight,MzSampledPlayers;
        public static bool MzBuilding,MzRendering;
        public static float MzNextEsp,MzEspSampleStarted;
        public static float MzTextureRetry;
        public static HGLGCJPLLHH MzEspMatch;
        public static Camera MzEspCamera;
        // FovPixels.h: slider [5,500], physical pixel radius = value * 3.
        // Unity Screen/WorldToScreenPoint are already in physical pixels.
        public static float MzFovMaximum(){return 500;}
        public static float MzFovValue(){return MzFinite(MzFov)?Mathf.Clamp(MzFov,5,MzFovMaximum()):150;}
        public static float MzEffectiveFov(){return MzFovValue()*3;}
        public static Texture2D MzCreateRing(int size,float thickness)
        {
            return MzPng(MzRingData(size<=32),FilterMode.Bilinear);
        }
        public static void MzRendererInit()
        {
            if(Time.realtimeSinceStartup<MzTextureRetry)return;
            MzBatchInit();if(MzWhite==null)MzWhite=Texture2D.whiteTexture;if(MzRects==null){MzRects=new Rect[2048];MzColors=new Color[2048];MzMatrices=new Matrix4x4[2048];MzTexts=new string[2048];MzTextSizes=new int[2048];MzTextures=new Texture[2048];MzRotated=new bool[2048];MzSolids=new bool[2048];}
            try{if(MzRing==null){MzRing=MzCreateRing(256,1.5f);MzNextEsp=0;}if(MzHeadRing==null){MzHeadRing=MzCreateRing(32,3);MzNextEsp=0;}MzTextureRetry=0;}catch(Exception){MzTextureRetry=Time.realtimeSinceStartup+5;throw;}
        }
        public static void MzClearCommands()
        {
            MzEspGeometryValid=false;MzTrimCommands(0);MzQuadCount=0;MzBatchDirty=true;
        }
        public static void MzTrimCommands(int count)
        {
            for(int i=count;i<MzCommandCount;i++){MzTexts[i]=null;MzTextures[i]=null;}MzCommandCount=count;MzBatchDirty=true;
        }
        public static void MzCommand(Rect rect,Matrix4x4 matrix,bool rotated,string text,Texture texture)
        {
            if(MzCommandCount>=2048)return;int i=MzCommandCount++;MzRects[i]=rect;MzColors[i]=MzBuilding?MzBatchColor:GUI.color;MzMatrices[i]=matrix;MzRotated[i]=rotated;MzTexts[i]=text;MzTextSizes[i]=0;MzTextures[i]=texture;MzSolids[i]=text==null&&System.Object.ReferenceEquals(texture,MzWhite);
        }
        public static void MzDrawCommands()
        {
            if(!MzAuthorized())return;
            var matrix=GUI.matrix;var tint=GUI.color;bool previous=false;var identity=Matrix4x4.identity;
            var rects=MzRects;var colors=MzColors;var matrices=MzMatrices;var turns=MzRotated;var texts=MzTexts;var textures=MzTextures;var solids=MzSolids;int count=MzCommandCount;bool batched=MzDrawBatch();int fallback=0;
            // A failed mesh cannot replay stale duplicate geometry. Rebuild the bounded
            // GUI fallback on the next sample instead, without allocating twice.
            if(!batched&&MzQuadCount>0){MzNextEsp=0;return;}
            try{MzEspStyles();var style=MzEspStyle;for(int i=0;i<count;i++){
                if(batched&&solids[i])continue;
                bool rotated=turns[i];if(rotated||previous)GUI.matrix=rotated?matrices[i]:identity;previous=rotated;GUI.color=colors[i];
                if(texts[i]!=null){style.fontSize=MzTextSizes[i]>0?MzTextSizes[i]:12;GUI.Label(rects[i],texts[i],style);}else {var texture=textures[i];if(solids[i]&&fallback++>=2048)continue;if(texture!=null)GUI.DrawTexture(rects[i],texture);}
            }}finally{GUI.matrix=matrix;GUI.color=tint;}
        }
        public static void MzRender()
        {
            if(!MzAuthorized())return;
            if(MzRendering||!MzOnMainThread())return;MzRendering=true;
            try{
                if(!MzSwitch[0]&&!MzSwitch[13]){if(MzRects!=null)MzClearCommands();MzEspCacheClear();MzEspMatch=null;MzEspCamera=null;MzNextEsp=0;MzResetCounts();return;}
                var match=COW.GameFacade.CurrentMatch();var camera=Camera.main;
                if(match==null||camera==null){if(MzRects!=null)MzClearCommands();MzEspCacheClear();MzEspMatch=null;MzEspCamera=null;MzNextEsp=0;MzResetCounts();MzResetAim();return;}
                MzRendererInit();if(MzRing==null||MzHeadRing==null)return;float now=Time.realtimeSinceStartup;
                bool changed=!System.Object.ReferenceEquals(match,MzEspMatch)||camera!=MzEspCamera||MzEspWidth!=Screen.width||MzEspHeight!=Screen.height;
                if(changed){MzClearCommands();MzEspCacheClear();MzNextEsp=0;MzResetCounts();MzResetAim();MzEspMatch=match;MzEspCamera=camera;MzEspWidth=Screen.width;MzEspHeight=Screen.height;}
                if(MzSwitch[0]){
                    
                    if(now>=MzNextEsp){MzEspSampleStarted=now;
                        try{MzSampleEsp();}finally{float cost=Time.realtimeSinceStartup-now;bool detailed=MzSwitch[3]||MzSwitch[7]||MzSwitch[9];MzNextEsp=now+(cost>.012f?.08f:cost>.006f||detailed||MzSampledPlayers>6?.045f:.025f);if(MzNextEsp<now+MzMemoryEspDelay)MzNextEsp=now+MzMemoryEspDelay;}
                    }
                    MzEspUpdateLive();
                    // Death/removal/reordering invalidates a slot. Discover the
                    // remaining live actors once now, rather than replay a ghost
                    // or leave the overlay blank until a later frame.
                    if(now>=MzNextEsp){MzEspSampleStarted=now;MzSampleEsp();MzNextEsp=now+Math.Max(.025f,MzMemoryEspDelay);MzEspUpdateLive();}
                    MzEspDrawCache(camera);MzDrawCommands();MzCountHud();
                }else {MzClearCommands();MzEspCacheClear();MzResetCounts();}
                // FOV is one square, unrotated draw. Its outline cannot run out of a
                // per-enemy segment budget and scales equally on both axes.
                if(MzSwitch[13]&&MzAimRangeMode==0){GUI.color=MzFovColor;MzCircle(Screen.width*.5f,Screen.height*.5f,MzEffectiveFov(),1.5f);}
            }catch(Exception){MzBuilding=false;MzDrawingEsp=false;MzEspCacheClear();MzResetCounts();if(MzRects!=null)MzClearCommands();MzNextEsp=Time.realtimeSinceStartup+.25f;}
            finally{MzRendering=false;}
        }
    }
}
