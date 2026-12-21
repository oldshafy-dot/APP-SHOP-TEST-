// Exact native declarations from unknown_package_name_1.132.1.cs.
// Only COWGameEntry.Update is translated as a new redirect; declaration bodies
// below are compile-time stubs and never replace native IFix utilities.
// Resolve the existing wrapper table by reflection in MizzeStartup.cs.
// Declaring ILFixDynamicMethodWrapper here would make the translator mistake
// this assembly for an already-injected assembly and skip translation.
namespace GCommon
{
    public static class IL2CPPOptimize
    {
        public static int GetPositionIndex(System.Reflection.MethodBase methodBase){return -1;}
    }
}
namespace COW
{
    public class COWGameEntry:UnityEngine.Component
    {
        private void Update(){GamePlay.SceneEditBoxSelectTool.MzStartupUpdate(this);}
    }
}
