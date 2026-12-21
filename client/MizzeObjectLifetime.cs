using System;
using System.Collections;
using System.Reflection;
using UnityEngine;
namespace COW.GamePlay { public partial class SceneEditBoxSelectTool {
    public static bool MzObjectAlive(object mesh) {var native=mesh as UnityEngine.Object;return !System.Object.ReferenceEquals(native,null)?native!=null:mesh!=null;}
}}
