using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
namespace COW.GamePlay {public partial class SceneEditBoxSelectTool {
    public static Hashtable MzMetaMethods;
    public static Hashtable MzMetaTypes;
    public static int MzMetaMethodMisses;
    public static Type MzNativeType(string name) {
        if(MzMetaTypes==null)MzMetaTypes=new Hashtable();Type t=MzMetaTypes[name] as Type;
        if(t!=null)return t;t=typeof(Player).Assembly.GetType(name);if(t!=null)MzMetaTypes[name]=t;return t;
    }
    public static MethodInfo MzNativeFind(Type type,string name,object[] args,bool stat) {
        if(type==null)return null;if(MzMetaMethods==null)MzMetaMethods=new Hashtable();MethodInfo[] ms=MzMetaMethods[type] as MethodInfo[];
        if(ms==null){MzMetaMethodMisses++;ms=type.GetMethods(BindingFlags.Public|BindingFlags.Instance|BindingFlags.Static);MzMetaMethods[type]=ms;}
        int count=args==null?0:args.Length,bestScore=-1;MethodInfo best=null;
        for(int i=0;i<ms.Length;i++){var m=ms[i];if(m.Name!=name||m.IsStatic!=stat||m.IsGenericMethod)continue;var ps=m.GetParameters();if(ps.Length!=count)continue;
            bool ok=true;int score=0;for(int j=0;j<count;j++){
                if(args[j]==null){if(ps[j].ParameterType.IsValueType)ok=false;}
                else if(ps[j].ParameterType==args[j].GetType())score+=4;
                else if(ps[j].ParameterType.IsInstanceOfType(args[j]))score++;else ok=false;
            }
            if(ok&&score>bestScore){best=m;bestScore=score;if(score==count*4)return best;}
        }return best;
    }

    public static object MzNativeCall(object owner,Type type,string name,object[] args,bool stat) {var m=MzNativeFind(type,name,args,stat);return m==null?null:m.Invoke(owner,args);}
}}
