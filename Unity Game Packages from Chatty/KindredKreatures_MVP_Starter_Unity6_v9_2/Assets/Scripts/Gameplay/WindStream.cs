using UnityEngine;
public class WindStream : MonoBehaviour{
 public Vector3 worldDirection = new Vector3(1,0,0);
 public float strength = 0.8f;
 public Vector3 boxSize = new Vector3(6,2,4);
 void OnDrawGizmosSelected(){
   Gizmos.color = new Color(0.6f,0.8f,1f,0.35f);
   Gizmos.DrawCube(transform.position, boxSize);
 }
 void Update(){
   Collider[] hits = Physics.OverlapBox(transform.position, boxSize*0.5f, Quaternion.identity);
   foreach(var h in hits){
     var log = h.GetComponent<MoveableLog>();
     if(log!=null) log.ApplyWind(worldDirection.normalized, strength);
   }
 }
}