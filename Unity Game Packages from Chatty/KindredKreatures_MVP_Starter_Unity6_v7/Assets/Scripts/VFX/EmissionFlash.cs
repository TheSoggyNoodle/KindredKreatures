using UnityEngine; using System.Collections;
public class EmissionFlash:MonoBehaviour{
 public Color flashColor = new Color(1f,0.95f,0.7f,1f);
 public float strongIntensity = 2.2f;
 public float softIntensity = 1.2f;
 public float duration = 0.25f;
 Material mat;
 void Awake(){ var r = GetComponent<Renderer>(); if(r) mat=r.sharedMaterial; EnableKeyword(); }
 void EnableKeyword(){ if(mat==null) return; if(mat.HasProperty("_EmissionColor")){ mat.EnableKeyword("_EMISSION"); mat.SetColor("_EmissionColor", Color.black); } }
 public void Blink(){ StartCoroutine(FlashTo(softIntensity)); }
 public void BlinkStrong(){ StartCoroutine(FlashTo(strongIntensity)); }
 IEnumerator FlashTo(float intensity){
  if(mat==null) yield break;
  Color baseCol = flashColor * Mathf.LinearToGammaSpace(intensity);
  float t=0f;
  while(t<duration){ t+=Time.deltaTime; float k=1f - Mathf.Pow(1f - Mathf.Clamp01(t/duration), 2f); if(mat.HasProperty("_EmissionColor")) mat.SetColor("_EmissionColor", Color.Lerp(Color.black, baseCol, k)); yield return null; }
  // fade back
  t=0f;
  while(t<duration*0.7f){ t+=Time.deltaTime; float k=1f - Mathf.Pow(1f - Mathf.Clamp01(t/(duration*0.7f)), 2f); if(mat.HasProperty("_EmissionColor")) mat.SetColor("_EmissionColor", Color.Lerp(baseCol, Color.black, k)); yield return null; }
  if(mat.HasProperty("_EmissionColor")) mat.SetColor("_EmissionColor", Color.black);
 }
}