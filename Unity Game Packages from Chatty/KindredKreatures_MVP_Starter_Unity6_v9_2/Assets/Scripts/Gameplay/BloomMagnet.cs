using UnityEngine; using System.Collections;
public class BloomMagnet : PulseReactive{
 public float bloomTime = 1.2f;
 public float magnetRadius = 4.5f;
 public float pullStrength = 1.5f;
 public Transform flower;
 bool active=false; float until=0f;
 public override void OnPulseHit(Vector3 pulsePos, float radius){
   active = true; until = Time.time + bloomTime;
   StopAllCoroutines(); StartCoroutine(CoBloom());
 }
 IEnumerator CoBloom(){
   if(flower==null) yield break;
   Vector3 start = flower.localScale; Vector3 big = start * 1.2f;
   float t=0f;
   while(t<0.2f){ t+=Time.deltaTime; flower.localScale = Vector3.Lerp(start, big, t/0.2f); yield return null; }
   yield return new WaitForSeconds(bloomTime-0.4f);
   t=0f; while(t<0.2f){ t+=Time.deltaTime; flower.localScale = Vector3.Lerp(big, start, t/0.2f); yield return null; }
   active=false;
 }
 void Update(){
   if(!active) return;
   if(Time.time>until){ active=false; return; }
   var hits = Physics.OverlapSphere(transform.position, magnetRadius);
   foreach(var h in hits){
     var log = h.GetComponent<MoveableLog>();
     if(log!=null){
       Vector3 dir = (transform.position - log.transform.position); dir.y=0;
       log.transform.position += dir.normalized * pullStrength * Time.deltaTime;
     }
   }
 }
}