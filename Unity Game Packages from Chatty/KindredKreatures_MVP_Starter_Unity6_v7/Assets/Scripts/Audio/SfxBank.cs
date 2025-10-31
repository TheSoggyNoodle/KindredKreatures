using UnityEngine;
public class SfxBank:MonoBehaviour{
 public static SfxBank I{get;private set;}
 AudioClip pulseClip, thunkClip;
 void Awake(){ if(I!=null && I!=this){ Destroy(gameObject); return;} I=this; DontDestroyOnLoad(gameObject); BuildClips(); }
 void BuildClips(){ pulseClip = BuildSine(440f, 0.06f, 0.02f); thunkClip = BuildSine(180f, 0.08f, 0.01f); }
 AudioClip BuildSine(float freq, float len, float attack){ int rate=44100; int samples=(int)(rate*len); var clip = AudioClip.Create("sine", samples, 1, rate, false); float[] data=new float[samples]; for(int i=0;i<samples;i++){ float t=i/(float)rate; float env = Mathf.Min(1f, t/attack) * Mathf.Clamp01((len - t)/attack); data[i] = Mathf.Sin(2*Mathf.PI*freq*t) * env * 0.25f; } clip.SetData(data,0); return clip; }
 public void PlayPulse(Vector3 p){ if(pulseClip!=null) AudioSource.PlayClipAtPoint(pulseClip, p, 0.7f); }
 public void PlayThunk(Vector3 p){ if(thunkClip!=null) AudioSource.PlayClipAtPoint(thunkClip, p, 0.9f); }
}