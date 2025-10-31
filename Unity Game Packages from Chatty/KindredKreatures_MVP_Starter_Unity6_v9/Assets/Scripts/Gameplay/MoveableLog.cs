using UnityEngine; using System.Collections;
public class MoveableLog : PulseReactive{
 public float nudgeDistance = 1.2f;
 public float nudgeDuration = 0.4f;
 public AnimationCurve ease = AnimationCurve.EaseInOut(0,0,1,1);
 public bool isHome = false;
 float stabilizedUntil = 0f;
 EmissionFlash flash;
 void Awake(){ flash = GetComponent<EmissionFlash>(); }
 public override void OnPulseHit(Vector3 pulsePos, float radius){
   if(flash!=null) flash.Blink();
   stabilizedUntil = Time.time + 1.2f; // brief wind immunity
 }
 public void NudgeToward(Vector3 target, float bonus=0f){
   if(isHome) return;
   StopAllCoroutines();
   StartCoroutine(CoNudge(target, Mathf.Clamp(nudgeDistance + bonus, 0.2f, 6f)));
 }
 IEnumerator CoNudge(Vector3 target, float distOverride){
   Vector3 dir = (target - transform.position); dir.y = 0;
   float dist = Mathf.Max(0.001f, dir.magnitude);
   dir.Normalize();
   Vector3 start = transform.position;
   Vector3 end = start + dir * Mathf.Min(distOverride, dist);
   float t=0f;
   while(t<nudgeDuration){
     t+=Time.deltaTime;
     float k = ease.Evaluate(Mathf.Clamp01(t/nudgeDuration));
     transform.position = Vector3.Lerp(start, end, k);
     yield return null;
   }
   transform.position = end;
 }
 public void ApplyWind(Vector3 worldDir, float strength){
   if(isHome) return;
   if(Time.time < stabilizedUntil) return; // ignore while stabilized
   transform.position += new Vector3(worldDir.x, 0f, worldDir.z) * strength * Time.deltaTime;
 }
}