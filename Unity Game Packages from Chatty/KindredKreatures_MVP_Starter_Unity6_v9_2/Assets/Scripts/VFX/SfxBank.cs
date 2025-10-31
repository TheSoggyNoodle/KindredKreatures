using UnityEngine;
public class SfxBank:MonoBehaviour{
 public static SfxBank I{get;private set;}
 AudioClip pulseClip, thunkClip, portalClip;
 void Awake(){ if(I!=null && I!=this){ Object.Destroy(gameObject); return;} I=this; Object.DontDestroyOnLoad(gameObject); BuildClips(); }
 void BuildClips(){ pulseClip = BuildSine(480f, 0.07f, 0.02f); thunkClip = BuildSine(180f, 0.09f, 0.01f); portalClip = BuildSine(720f, 0.20f, 0.02f); }
 AudioClip BuildSine(float freq, float len, float attack){ int rate=44100; int samples=(int)(rate*len); var clip = AudioClip.Create("sine", samples, 1, rate, false); float[] data=new float[samples]; for(int i=0;i<samples;i++){ float t=i/(float)rate; float envA = Mathf.Clamp01(t/attack); float envR = Mathf.Clamp01((len - t)/attack); float env = Mathf.Min(envA, envR); data[i] = Mathf.Sin(2*Mathf.PI*freq*t) * env * 0.25f; } clip.SetData(data,0); return clip; }
 public void PlayPulse(Vector3 p){ if(pulseClip!=null) AudioSource.PlayClipAtPoint(pulseClip, p, 0.7f); }
 public void PlayThunk(Vector3 p){ if(thunkClip!=null) AudioSource.PlayClipAtPoint(thunkClip, p, 0.9f); }
 public void PlayPortal(Vector3 p){ if(portalClip!=null) AudioSource.PlayClipAtPoint(portalClip, p, 0.6f); }
}