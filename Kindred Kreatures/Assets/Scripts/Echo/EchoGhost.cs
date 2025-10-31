using UnityEngine; using System.Collections; using System.Collections.Generic;
public class EchoGhost:MonoBehaviour{
 public ParticleSystem pulseFX;
 public void Playback(System.Collections.Generic.List<EchoRecorder.Frame> frames){ StartCoroutine(Co(frames)); }
 IEnumerator Co(System.Collections.Generic.List<EchoRecorder.Frame> frames){
  float prev=0f;
  foreach(var f in frames){
   float wait=f.t-prev; if(wait>0) yield return new WaitForSeconds(wait);
   transform.position=f.pos; if(f.pulsed && pulseFX!=null) pulseFX.Play(); prev=f.t;
  }
  GameManager.I.AddKP(2,"Echo Complete"); Object.Destroy(gameObject,0.25f);
 }
}