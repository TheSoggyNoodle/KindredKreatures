using UnityEngine; using System.Collections.Generic;
public class EchoRecorder:MonoBehaviour{
 public struct Frame{ public float t; public Vector3 pos; public bool pulsed; }
 public KeyCode recordKey=KeyCode.R, playKey=KeyCode.F; public GameObject ghostPrefab; public Transform ghostParent; public float maxRecordSeconds=5f;
 System.Collections.Generic.List<Frame> buf=new System.Collections.Generic.List<Frame>(); bool rec=false; float startT; KreatureController player;
 void Awake(){ player=GetComponent<KreatureController>(); }
 void Update(){
  if(Input.GetKeyDown(recordKey)) StartRec();
  if(rec) Capture();
  if(rec && Time.time-startT>=maxRecordSeconds) StopAndSpawn();
  if(Input.GetKeyDown(playKey) && !rec) SpawnGhost();
 }
 void StartRec(){ buf.Clear(); startT=Time.time; rec=true; player.OnPulse+=MarkPulse; }
 void Capture(){ buf.Add(new Frame{ t=Time.time-startT, pos=transform.position, pulsed=false}); }
 void MarkPulse(){ if(!rec||buf.Count==0) return; var f=buf[buf.Count-1]; f.pulsed=true; buf[buf.Count-1]=f; }
 void StopAndSpawn(){ rec=false; player.OnPulse-=MarkPulse; SpawnGhost(); }
 void SpawnGhost(){
  if(ghostPrefab==null||buf.Count==0) return;
  var go=Object.Instantiate(ghostPrefab, buf[0].pos, UnityEngine.Quaternion.identity, ghostParent);
  var g=go.GetComponent<EchoGhost>(); g.Playback(buf); GameManager.I.AddKP(1,"Echo Playback"); }
}