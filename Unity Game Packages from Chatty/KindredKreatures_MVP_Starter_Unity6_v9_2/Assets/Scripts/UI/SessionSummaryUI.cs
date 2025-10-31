using UnityEngine; using TMPro;
public class SessionSummaryUI:MonoBehaviour{
 public GameObject panel;
 public TextMeshProUGUI syncText, kpText, timeText, extraText;
 public KeyCode showKey = KeyCode.Tab;
 void Start(){ if(SessionManager.I!=null) SessionManager.I.OnSessionEnded += Show; Hide(); }
 void OnDestroy(){ if(SessionManager.I!=null) SessionManager.I.OnSessionEnded -= Show; }
 void Update(){ if(Input.GetKeyDown(showKey)){ Show(SessionManager.I!=null?SessionManager.I.syncCount:0, GameManager.I!=null?GameManager.I.KP:0, Time.time-(SessionManager.I!=null?SessionManager.I.sessionStartTime:0)); } }
 public void Show(int syncs,int kp,float seconds){
   if(panel) panel.SetActive(true);
   if(syncText) syncText.text = $"Kindred Syncs: {syncs}";
   if(kpText) kpText.text = $"Kindred Points: {kp}";
   if(timeText) timeText.text = $"Time: {seconds:0.0}s";
   if(extraText) extraText.text = $"Captures: {RoundStats.Captures}   |   Max Combo: {RoundStats.MaxCombo}";
 }
 public void Hide(){ if(panel) panel.SetActive(false); }
 public void OnContinue(){ Hide(); if(SessionManager.I!=null) SessionManager.I.ResetSession(); }
}