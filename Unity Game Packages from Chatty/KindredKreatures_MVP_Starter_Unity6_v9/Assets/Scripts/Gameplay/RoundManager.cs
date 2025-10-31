using UnityEngine;
public class RoundManager : MonoBehaviour{
 public PortalGoal portal;
 public RoundHUD hud;
 public int logsPerRound = 5;
 public float timeLimitSec = 60f;
 public int roundIdx = 1;
 float timeLeft; int deliveredLast = 0;
 bool running=false;
 void Start(){ StartRound(); }
 public void StartRound(){
   if(portal==null||hud==null) return;
   deliveredLast = portal.capturedCount;
   timeLeft = timeLimitSec;
   running = true;
   UpdateHUD();
 }
 void Update(){
   if(!running) return;
   timeLeft -= Time.deltaTime;
   if(timeLeft < 0){ // time up
     running=false; UpdateHUD(true);
     return;
   }
   int delivered = portal.capturedCount - deliveredLast;
   if(delivered >= logsPerRound){
     running=false;
     GameManager.I.AddKP(10+roundIdx*2, "Round Complete");
     // simple "badge": bump cosmetic index via KP thresholds
     KPEvents.OnKindredMoment?.Invoke($"Badge unlocked: Round {roundIdx}"); 
     roundIdx++;
     UpdateHUD(false, true);
   }else{
     UpdateHUD();
   }
 }
 void UpdateHUD(bool failed=false, bool success=false){
   string s;
   int delivered = portal.capturedCount - deliveredLast;
   if(failed) s = $"Round {roundIdx}: Failed — {delivered}/{logsPerRound}   |   Press Play again";
   else if(success) s = $"Round {roundIdx-1}: Complete!   (+KP)";
   else s = $"Round {roundIdx}: {delivered}/{logsPerRound}   |   Time: {timeLeft:0}s";
   hud.Set(s);
 }
}