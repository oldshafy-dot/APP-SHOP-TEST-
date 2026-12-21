using System;
using UnityEngine;
namespace COW.GamePlay { public partial class SceneEditBoxSelectTool {
    public static void MzMenuButton(float x,float y,float w,float h,string text,bool active) {
        MzTint(active?.25f:.12f,active?.28f:.14f,active?.33f:.18f,.72f*MzOpenAnim);MzFill(x,y,w,h,9);
        MzTint(active?1:.85f,active?1:.89f,active?1:.95f,MzOpenAnim);MzCenter(x,y,w,h,text);
    }
}}
