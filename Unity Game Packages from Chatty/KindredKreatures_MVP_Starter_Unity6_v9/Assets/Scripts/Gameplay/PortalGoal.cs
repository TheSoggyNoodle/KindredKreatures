using UnityEngine;
public class PortalGoal : MonoBehaviour{
 public float captureRadius = 1.3f;
 public int kpPerLog = 4;
 public ParticleSystem captureFX;
 public int capturedCount {get; private set;} = 0;
 public Transform visualPulse; // scales with capturedCount
 public void TryCapture(MoveableLog log){
   if(log==null || log.isHome) return;
   Vector3 flatDelta = log.transform.position - transform.position; flatDelta.y=0f;
   if(flatDelta.magnitude <= captureRadius){
     log.isHome = true;
     if(captureFX!=null) captureFX.Play();
     capturedCount++;
     SfxBank.I?.PlayPortal(transform.position);
     GameManager.I.AddKP(kpPerLog, "Log delivered");
     UpdateCrescendo();
     Object.Destroy(log.gameObject, 0.05f);
   }
 }
 void UpdateCrescendo(){
   if(visualPulse!=null){
     float s = 1.6f + capturedCount * 0.12f;
     visualPulse.localScale = new Vector3(s, visualPulse.localScale.y, s);
   }
 }
}