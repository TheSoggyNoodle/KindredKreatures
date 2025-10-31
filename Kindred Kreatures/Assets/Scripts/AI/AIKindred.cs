using UnityEngine;
public class AIKindred:MonoBehaviour{
 public Transform target; public float followDistance=2f, moveSpeed=4f;
 KreatureController player; public System.Action OnAIPulse;
 void Start(){ if(target) player=target.GetComponent<KreatureController>(); if(player!=null) player.OnPulse+=Assist; }
 void OnDestroy(){ if(player!=null) player.OnPulse-=Assist; }
 void Update(){ if(!target) return; float d=Vector3.Distance(transform.position,target.position); if(d>followDistance){ Vector3 dir=(target.position-transform.position).normalized; transform.position+=dir*moveSpeed*Time.deltaTime; } }
 void Assist(){ Invoke(nameof(Pulse),0.15f); }
 void Pulse(){
   OnAIPulse?.Invoke();
   GetComponent<PulseEmitter>()?.Emit();
   GameManager.I.AddKP(1,"AI Assist Pulse"); KPEvents.OnKindredMoment?.Invoke("Player+AI Sync");
 }
}