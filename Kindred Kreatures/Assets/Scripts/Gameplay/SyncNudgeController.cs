using UnityEngine;
public class SyncNudgeController : MonoBehaviour{
 public KreatureController player; public AIKindred ai;
 public float syncWindow = 0.3f;
 public MoveableLog[] logs;
 public PortalGoal portal;
 public float comboDecayTime = 2.0f;
 public float comboBonusPerStack = 0.25f;
 int combo = 0; float lastSyncTime = -999f;
 public int maxCombo = 0;
 void OnEnable(){ if(player) player.OnPulse+=OnP; if(ai) ai.OnAIPulse+=OnAI; }
 void OnDisable(){ if(player) player.OnPulse-=OnP; if(ai) ai.OnAIPulse-=OnAI; }
 float tP=-999f, tAI=-999f;
 void OnP(){ tP=Time.time; TrySync(); }
 void OnAI(){ tAI=Time.time; TrySync(); }
 void TrySync(){
  if(Mathf.Abs(tP - tAI) <= syncWindow){
    if(Time.time - lastSyncTime > comboDecayTime) combo = 0;
    combo = Mathf.Min(combo + 1, 10);
    if(combo>maxCombo) maxCombo = combo;
    lastSyncTime = Time.time;
    float bonus = combo * comboBonusPerStack;
    var log = PickNearestActiveLog();
    if(log!=null && portal!=null){
      log.NudgeToward(portal.transform.position, bonus);
      portal.TryCapture(log);
      SessionManager.I?.RegisterSync();
      CameraKick.I?.Kick(0.05f + 0.005f*combo, 0.1f);
      GameManager.I.AddKP(2 + combo/3, "Kindred Nudge");
    }
    tP = tAI = -999f;
  }
 }
 MoveableLog PickNearestActiveLog(){
   MoveableLog best=null; float bestD=99999f;
   foreach(var log in logs){
     if(log==null || log.isHome) continue;
     float d = (log.transform.position - portal.transform.position).sqrMagnitude;
     if(d < bestD){ bestD = d; best = log; }
   }
   return best;
 }
}