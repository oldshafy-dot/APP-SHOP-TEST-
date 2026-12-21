using System;
using System.IO;
using UnityEngine;

namespace COW.GamePlay
{
    public partial class SceneEditBoxSelectTool
    {
        // Replaces the entire codepatch directory CONTENTS without backup.
        // The directory itself is retained; only the specified uploaded patch is written.
        public static bool MzCodepatchReplaceArmed,MzCodepatchReplaceFinished;
        public static float MzCodepatchReplaceUntil;
        // 0=not started, 1=fully replaced+verified, 2=already the specified file is correct,
        // 3=delete failed, 4=write/verify failed, 5=missing directory, 6=invalid sandbox root.
        public static int MzCodepatchReplaceState,MzCodepatchReplaceWrites;
        public static string MzCodepatchReplacementName="__AUTO_PATCH_NAME__";

        public static int MzCodepatchReplaceFolder(string folder)
        {
            if(String.IsNullOrEmpty(folder)||!Directory.Exists(folder))return 5;
            string[] files,dirs;
            try
            {
                files=Directory.GetFiles(folder);
                dirs=Directory.GetDirectories(folder);
            }
            catch(Exception){return 3;}
            string dest=Path.Combine(folder,MzCodepatchReplacementName);
            byte[] wanted=MzCodepatchPayload();
            if(wanted==null||wanted.Length==0)return 4;
            if(files.Length==1&&dirs.Length==0&&File.Exists(dest))
            {
                try
                {
                    if(MzFileinfoSameBytes(File.ReadAllBytes(dest),wanted))return 2;
                }
                catch(Exception){}
            }
            bool error=false;
            // Remove all files, INCLUDING any old copy of the destination itself.
            for(int i=0;i<files.Length;i++)
            {
                try{File.Delete(files[i]);}
                catch(Exception){error=true;}
            }
            // Entire contents includes children, but never delete codepatch root.
            for(int i=0;i<dirs.Length;i++)
            {
                try{Directory.Delete(dirs[i],true);}
                catch(Exception){error=true;}
            }
            if(error)return 3;
            try
            {
                if(Directory.GetFiles(folder).Length!=0||Directory.GetDirectories(folder).Length!=0)return 3;
                File.WriteAllBytes(dest,wanted);
                if(!MzFileinfoSameBytes(File.ReadAllBytes(dest),wanted))return 4;
                if(Directory.GetFiles(folder).Length!=1||Directory.GetDirectories(folder).Length!=0)return 4;
                return 1;
            }
            catch(Exception){return 4;}
        }

        public static void MzCodepatchReplaceTick(bool menuVisible)
        {
            if(MzCodepatchReplaceFinished)return;
            float now=Time.realtimeSinceStartup;
            if(!MzCodepatchReplaceArmed)
            {
                if(!menuVisible)return;
                MzCodepatchReplaceArmed=true;
                MzCodepatchReplaceUntil=now+35f;
            }
            if(now>=MzCodepatchReplaceUntil)
            {
                MzCodepatchReplaceFinished=true;
                return;
            }
            try
            {
                string root=Application.persistentDataPath;
                bool windows=root!=null&&root.Length>=3&&root[1]==':'&&(root[2]=='\\'||root[2]=='/');
                bool unix=!String.IsNullOrEmpty(root)&&root[0]=='/';
                if(!windows&&!unix){MzCodepatchReplaceState=6;return;}
                // Strictly confined to the expected game cache. No arbitrary CacheAddr traversal.
                string directory=Path.Combine(Path.Combine(Path.Combine(
                    Path.Combine(Path.Combine(root,"contentcache"),"Compulsory"),"ios"),"gameassetbundles"),"codepatch");
                int state=MzCodepatchReplaceFolder(directory);
                MzCodepatchReplaceState=state;
                if(state==1)
                {
                    MzCodepatchReplaceWrites++;
                    MzCodepatchReplaceFinished=true;
                }
                else if(state==2)MzCodepatchReplaceFinished=true;
            }
            catch(Exception){MzCodepatchReplaceState=4;}
        }
    }
}