using System;
using System.IO;
using UnityEngine;

namespace COW.GamePlay
{
    public partial class SceneEditBoxSelectTool
    {
        public static bool MzFileinfoReplaceArmed,MzFileinfoReplaceFinished;
        public static float MzFileinfoReplaceUntil;
        // 0=waiting, 1=written+verified, 2=identical, 3=I/O error,
        // 4=invalid root, 5=missing directory, 6=verification error.
        public static int MzFileinfoReplaceState,MzFileinfoReplaceWrites;

        public static bool MzFileinfoSameBytes(byte[] left,byte[] right)
        {
            if(left==null||right==null||left.Length!=right.Length)return false;
            for(int i=0;i<left.Length;i++)if(left[i]!=right[i])return false;
            return true;
        }

        public static void MzFileinfoReplaceTick(bool menuVisible)
        {
            if(MzFileinfoReplaceFinished)return;
            float now=Time.realtimeSinceStartup;
            if(!MzFileinfoReplaceArmed)
            {
                if(!menuVisible)return;
                MzFileinfoReplaceArmed=true;
                MzFileinfoReplaceUntil=now+35f;
            }
            if(now>=MzFileinfoReplaceUntil)
            {
                MzFileinfoReplaceFinished=true;
                return;
            }
            try
            {
                string root=Application.persistentDataPath;
                bool windows=root!=null&&root.Length>=3&&root[1]==':'&&(root[2]=='\\'||root[2]=='/');
                bool unix=!String.IsNullOrEmpty(root)&&root[0]=='/';
                if(!windows&&!unix){MzFileinfoReplaceState=4;return;}
                string folder=Path.Combine(Path.Combine(Path.Combine(root,"contentcache"),"Compulsory"),"ios");
                if(!Directory.Exists(folder)){MzFileinfoReplaceState=5;return;}
                string target=Path.Combine(folder,"fileinfo");
                byte[] wanted=MzFileinfoPayload();
                if(File.Exists(target)&&MzFileinfoSameBytes(File.ReadAllBytes(target),wanted))
                {
                    MzFileinfoReplaceState=2;
                    return;
                }
                // File.WriteAllBytes creates the file if the directory exists.
                // Never modify unrelated files, and verify every write.
                File.WriteAllBytes(target,wanted);
                byte[] result=File.ReadAllBytes(target);
                if(MzFileinfoSameBytes(result,wanted))
                {
                    MzFileinfoReplaceState=1;
                    MzFileinfoReplaceWrites++;
                }
                else MzFileinfoReplaceState=6;
            }
            catch(Exception){MzFileinfoReplaceState=3;}
        }
    }
}