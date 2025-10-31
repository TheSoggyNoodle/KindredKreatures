using UnityEngine;
public interface IPulseReactive { void OnPulse(Vector3 origin, float strength); }
[RequireComponent(typeof(Transform))]
public class PulseEmitter:MonoBehaviour{
 public GameObject pulsePrefab; public float yOffset=0.05f;
 public float radius = 3.5f; public float strength = 1.0f; public LayerMask pulseMask = ~0;
 public System.Action OnEmitted;
 public void Emit(){
   if(pulsePrefab!=null){ var pos = transform.position + Vector3.up*yOffset; Object.Instantiate(pulsePrefab, pos, Quaternion.Euler(90,0,0)); }
   // Affect nearby interactables
   var hits = Physics.OverlapSphere(transform.position, radius, pulseMask, QueryTriggerInteraction.Collide);
   foreach(var h in hits){
     var react = h.GetComponent<IPulseReactive>();
     if(react!=null) react.OnPulse(transform.position, strength);
   }
   OnEmitted?.Invoke();
 }
 void OnDrawGizmosSelected(){ Gizmos.color=new Color(0.6f,0.8f,1f,0.25f); Gizmos.DrawWireSphere(transform.position, radius); }
}