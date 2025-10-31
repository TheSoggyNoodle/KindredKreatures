using UnityEngine;
[RequireComponent(typeof(Transform))]
public class PulseEmitter:MonoBehaviour{
 public GameObject pulsePrefab; public float yOffset=0.05f; public float radius=2.8f;
 public void Emit(){ if(pulsePrefab==null) return; var pos = transform.position + Vector3.up*yOffset; Object.Instantiate(pulsePrefab, pos, Quaternion.Euler(90,0,0)); PulseUtility.Notify(transform.position, radius); SfxBank.I?.PlayPulse(transform.position); }
}