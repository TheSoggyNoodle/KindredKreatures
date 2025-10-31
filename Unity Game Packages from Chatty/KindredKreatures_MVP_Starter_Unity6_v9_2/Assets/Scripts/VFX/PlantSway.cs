using UnityEngine;
public class PlantSway:MonoBehaviour{
 public float amp = 6f;
 public float speed = 1f;
 float seed;
 Vector3 baseEuler;
 void Start(){ seed = Random.value * 1000f; baseEuler = transform.localEulerAngles; }
 void Update(){
  float k = Mathf.Sin((Time.time+seed)*speed)*amp;
  transform.localRotation = Quaternion.Euler(baseEuler + new Vector3(0,0,k));
 }
}