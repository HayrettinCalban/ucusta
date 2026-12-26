using UnityEngine;

// Each voice owns a separate source so its filter never processes workshop effects.
[RequireComponent(typeof(AudioSource))]
public sealed class KonusmaCikis : MonoBehaviour {
    public readonly KonusmaAlici alici=new KonusmaAlici();
    volatile int rate=48000;
    void OnEnable(){Ayar(false);AudioSettings.OnAudioConfigurationChanged+=Ayar;}
    void OnDisable(){AudioSettings.OnAudioConfigurationChanged-=Ayar;}
    void Ayar(bool changed){rate=Mathf.Max(8000,AudioSettings.outputSampleRate);}
    void OnAudioFilterRead(float[] data,int channels){alici.tampon.Oku(data,channels,rate);}
}
