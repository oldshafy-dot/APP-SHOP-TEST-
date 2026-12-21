using System;
using System.Collections;
using System.Reflection;
using UnityEngine;
namespace COW.GamePlay { public partial class SceneEditBoxSelectTool {
    public static object MzInvokeOptional(object owner,string name,object[] args) {
        return owner==null?null:MzNativeCall(owner,owner.GetType(),name,args,false);
    }
}}
