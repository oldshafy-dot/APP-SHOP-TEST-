// Build-time declarations only; native bodies are not included in IFix bytes.
namespace UnityEngine
{
    public class AudioClip:Object
    {
        public static AudioClip Create(string name,int lengthSamples,int channels,int frequency,bool stream){return null;}
        public bool SetData(float[] data,int offsetSamples){return false;}
    }
    public class AudioSource:Component
    {
        public float spatialBlend {set{}}
        public bool playOnAwake {set{}}
        public void PlayOneShot(AudioClip clip,float volumeScale){}
    }
}
