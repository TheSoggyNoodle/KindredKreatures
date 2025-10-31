using UnityEngine; using System.Collections;
public class BridgePlank:MonoBehaviour{
 public bool placed{get;private set;}
 public Vector3 targetLocalPos;
 public float moveDuration = 0.5f;
 public AnimationCurve moveCurve = AnimationCurve.EaseInOut(0,0,1,1);
 Vector3 startLocalPos;
 public Renderer rend;
 public Color flash = new Color(1f,1f,1f,1f);
 public float flashTime = 0.12f;
 void Awake(){
  rend = GetComponent<Renderer>();
  startLocalPos = transform.localPosition;
  if(targetLocalPos==Vector3.zero) targetLocalPos = startLocalPos + new Vector3(0,0.25f,0);
 }
 public void SetStartOffset(Vector3 localOffset){ transform.localPosition += localOffset; startLocalPos = transform.localPosition; }
 public void SetTargetLocalPos(Vector3 localPos){ targetLocalPos = localPos; }
 public void Place(){
  if(placed) return; placed=true; StartCoroutine(MoveToTarget());
 }
 IEnumerator MoveToTarget(){
  float t=0f; Vector3 a = transform.localPosition; Vector3 b = targetLocalPos;
  Vector3 baseScale = transform.localScale;
  while(t<moveDuration){ t+=Time.deltaTime; float k=moveCurve.Evaluate(Mathf.Clamp01(t/moveDuration)); transform.localPosition = Vector3.LerpUnclamped(a,b,k); transform.localScale = baseScale*(1f+0.03f*Mathf.Sin(k*Mathf.PI)); yield return null; }
  transform.localPosition = b; transform.localScale = baseScale;
  StartCoroutine(FlashEmission());
  var sfx = GetComponent<AudioSource>(); if(sfx){ sfx.Play(); }
 }
 IEnumerator FlashEmission(){
  if(rend==null) yield break;
  float t=0f;
  while(t<flashTime){
    t+=Time.deltaTime; float k=t/flashTime;
    if(rend.sharedMaterial.HasProperty("_EmissionColor")) rend.sharedMaterial.SetColor("_EmissionColor", Color.Lerp(Color.black, flash, 1f-k));
    yield return null;
  }
  if(rend.sharedMaterial.HasProperty("_EmissionColor")) rend.sharedMaterial.SetColor("_EmissionColor", Color.black);
 }
}