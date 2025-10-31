using UnityEngine;
public class BloomFlower : MonoBehaviour, IPulseReactive{
 public Transform petal;
 public Color baseColor = new Color(0.9f,0.8f,1f,1f);
 public Color bloomColor = new Color(1f,0.7f,0.85f,1f);
 public float bloomScale = 1.3f; public float speed = 6f;
 Vector3 startScale; Renderer rend; float k=0f; // 0 idle, 1 bloom
 void Awake(){ if(petal==null) petal=transform; startScale=petal.localScale; rend = GetComponentInChildren<Renderer>(); }
 public void OnPulse(Vector3 origin, float strength){
   k = 1f;
   if(rend!=null){
     var m = rend.sharedMaterial;
     if(m!=null){
       if(m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", bloomColor);
       else if(m.HasProperty("_Color")) m.color = bloomColor;
     }
   }
 }
 void Update(){
   k = Mathf.MoveTowards(k, 0f, Time.deltaTime*0.25f);
   petal.localScale = Vector3.Lerp(startScale, startScale*bloomScale, Mathf.SmoothStep(0,1,k));
   if(rend!=null){
     var m=rend.sharedMaterial;
     if(m!=null){
       Color c = Color.Lerp(baseColor,bloomColor,k);
       if(m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
       else if(m.HasProperty("_Color")) m.color=c;
     }
   }
 }
}