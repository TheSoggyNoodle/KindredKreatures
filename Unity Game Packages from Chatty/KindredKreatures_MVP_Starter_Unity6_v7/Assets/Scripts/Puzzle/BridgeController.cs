using UnityEngine;
public class BridgeController:MonoBehaviour{
 public KreatureController player; public AIKindred ai; public BridgePlank[] planks; public float syncWindow=0.25f; public int kpPerSync=3;
 float tP=-999f, tAI=-999f; int idx=0;
 void OnEnable(){ if(player) player.OnPulse+=OnP; if(ai) ai.OnAIPulse+=OnAI; }
 void OnDisable(){ if(player) player.OnPulse-=OnP; if(ai) ai.OnAIPulse-=OnAI; }
 void OnP(){ tP=Time.time; TryPlace(); } void OnAI(){ tAI=Time.time; TryPlace(); }
 void TryPlace(){
  if(Mathf.Abs(tP-tAI)<=syncWindow){
    if(idx<planks.Length){
      planks[idx].Place(); idx++; GameManager.I.AddKP(kpPerSync,"Bridge Sync"); if(SessionManager.I!=null) SessionManager.I.RegisterSync();
      if(idx>=planks.Length && SessionManager.I!=null) SessionManager.I.EndSession();
    }
    tP=tAI=-999f;
  }
 }
}