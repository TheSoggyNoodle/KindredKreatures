using UnityEngine; using System.Collections;
public class CameraKick:MonoBehaviour{
 public static CameraKick I{get;private set;}
 Vector3 basePos; bool initted=false; Transform tf;
 void Awake(){ tf=transform; I=this; basePos=tf.localPosition; initted=true; }
 public void Kick(float amplitude=0.05f, float duration=0.1f){ if(!initted) return; StopAllCoroutines(); StartCoroutine(CoKick(amplitude,duration)); }
 IEnumerator CoKick(float a, float d){
  Vector3 start = tf.localPosition; float t=0f;
  while(t<d){ t+=Time.unscaledDeltaTime; float k = 1f - Mathf.Pow(1f - Mathf.Clamp01(t/d), 2f); tf.localPosition = start + new Vector3(0, a*(1f-k), 0); yield return null; }
  tf.localPosition = basePos;
 }
}