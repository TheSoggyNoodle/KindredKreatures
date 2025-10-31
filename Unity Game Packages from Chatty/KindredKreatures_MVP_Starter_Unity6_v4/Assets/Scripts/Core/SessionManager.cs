using UnityEngine;
public class SessionManager : MonoBehaviour{
 public static SessionManager I{get;private set;}
 public int syncCount{get; private set;} = 0;
 public float sessionStartTime{get; private set;}
 public System.Action<int,int,float> OnSessionEnded; // syncCount, KP, time

 void Awake(){ if(I!=null && I!=this){ Destroy(gameObject); return;} I=this; DontDestroyOnLoad(gameObject); }
 void Start(){ sessionStartTime = Time.time; }
 public void RegisterSync(){ syncCount++; }
 public void EndSession(){
   float elapsed = Time.time - sessionStartTime;
   OnSessionEnded?.Invoke(syncCount, GameManager.I!=null?GameManager.I.KP:0, elapsed);
 }
 public void ResetSession(){
   syncCount = 0;
   sessionStartTime = Time.time;
 }
}