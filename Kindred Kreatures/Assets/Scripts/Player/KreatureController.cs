using UnityEngine;
[RequireComponent(typeof(CharacterController))]
public class KreatureController:MonoBehaviour{
 public float moveSpeed=5f, gravity=-9.8f; public KeyCode pulseKey=KeyCode.Space; public float pulseCooldown=1f;
 CharacterController cc; Vector3 vel; float lastPulse=-999f; public System.Action OnPulse;
 void Awake(){ cc=GetComponent<CharacterController>(); }
 void Update(){
  float h=Input.GetAxis("Horizontal"), v=Input.GetAxis("Vertical");
  Vector3 move=new Vector3(h,0,v).normalized*moveSpeed;
  if(cc.isGrounded) vel.y=0; vel.y+=gravity*Time.deltaTime;
  cc.Move((move+vel)*Time.deltaTime);
  if(Input.GetKeyDown(pulseKey)&&Time.time-lastPulse>pulseCooldown){
    lastPulse=Time.time;
    OnPulse?.Invoke();
    GetComponent<PulseEmitter>()?.Emit();
  }
 }
}