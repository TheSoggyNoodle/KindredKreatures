using UnityEngine;
public class PulseRing:MonoBehaviour{
 public float life=0.6f; public float startScale=0.2f; public float endScale=3.8f;
 public Color color = new Color(0.6f,0.9f,1f,0.9f);
 float t=0f; Material mat; Transform tf;
 void Awake(){ tf=transform; var r = GetComponent<Renderer>(); if(r!=null){ mat = r.sharedMaterial; } tf.localScale = Vector3.one*startScale; UpdateColor(1f); }
 void Update(){ t += Time.deltaTime; float k = Mathf.Clamp01(t/life); float ease = 1f - Mathf.Pow(1f-k, 2f); tf.localScale = Vector3.one*Mathf.Lerp(startScale,endScale,ease); UpdateColor(1f-k); if(t>=life) Object.Destroy(gameObject); }
 void UpdateColor(float aMul){ if(mat!=null){ if(mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", new Color(color.r,color.g,color.b,color.a*aMul)); else if(mat.HasProperty("_Color")) mat.SetColor("_Color", new Color(color.r,color.g,color.b,color.a*aMul)); } }
}