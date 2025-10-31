using UnityEngine;
public static class PulseUtility{
 public static void Notify(Vector3 center, float radius){
   var hits = Physics.OverlapSphere(center, radius);
   foreach(var h in hits){
     foreach(var pr in h.GetComponents<PulseReactive>()){
       pr.OnPulseHit(center, radius);
     }
   }
 }
}