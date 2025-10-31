using UnityEngine;
public class AudioSFXSynth : MonoBehaviour{
 AudioSource src;
 void Awake(){ src = gameObject.AddComponent<AudioSource>(); src.playOnAwake=false; src.spatialBlend=0f; src.volume=0.6f; }
 public void PlayPulse(){ src.clip = MakeBeep(880f, 0.06f, 0.001f); src.Play(); }
 public void PlayThunk(){ src.clip = MakeBeep(220f, 0.08f, 0.003f, decay:0.08f); src.Play(); }
 AudioClip MakeBeep(float freq, float length, float attack=0.002f, float decay=0.02f){
   int rate = 44100; int samples = Mathf.CeilToInt(length*rate);
   var clip = AudioClip.Create("sfx", samples, 1, rate, false);
   float phase=0f; float inc = 2f*Mathf.PI*freq/rate;
   float a=0f;
   var data = new float[samples];
   for(int i=0;i<samples;i++){
     float t = i/(float)rate;
     // simple envelope
     if(t<attack) a = t/attack;
     else if(t>length-decay) a = Mathf.Clamp01((length-t)/decay);
     else a = 1f;
     // sine + light noise
     float v = Mathf.Sin(phase)*0.85f + (Random.value*2f-1f)*0.05f;
     data[i] = v*a*0.35f;
     phase += inc;
   }
   clip.SetData(data,0); return clip;
 }
}