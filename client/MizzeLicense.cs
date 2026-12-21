using System;using System.Text;using System.Security.Cryptography;using UnityEngine;
namespace COW.GamePlay {public partial class SceneEditBoxSelectTool {
 public static string MzLicenseMessage,MzKeyTimeLabel;public static float MzKeyTimeNextTick;
 public static TouchScreenKeyboard MzFirebaseKeyboard;
 public static string MzHash(string value){return BitConverter.ToString(SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(value))).Replace("-","").ToLowerInvariant();}
 public static void MzKeyTimeClear(){MzKeyTimeLabel=null;MzKeyTimeNextTick=0;}
}}
