// Offline doubles only. Never included in production patch.
namespace UnityEngine
{
    public class AudioClip:Object
    {
        public static AudioClip Last;
        public static bool FailCreate,FailData;
        public int Samples,Channels,Frequency;
        public static AudioClip Create(string name,int lengthSamples,int channels,int frequency,bool stream)
        {if(FailCreate)return null;return Last=new AudioClip{name=name,Samples=lengthSamples,Channels=channels,Frequency=frequency};}
        public bool SetData(float[] data,int offsetSamples){return !FailData&&data.Length==Samples&&offsetSamples==0;}
    }
    public class AudioSource:Component
    {
        public static int Plays;
        public static AudioClip LastPlayed;
        public float spatialBlend {get;set;}
        public bool playOnAwake {get;set;}
        public void PlayOneShot(AudioClip clip,float volumeScale){Plays++;LastPlayed=clip;}
    }
}
