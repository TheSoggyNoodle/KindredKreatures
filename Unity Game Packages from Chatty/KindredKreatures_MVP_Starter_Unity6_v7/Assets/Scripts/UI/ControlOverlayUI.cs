using UnityEngine; using UnityEngine.UI; using System.Collections;
public class ControlOverlayUI:MonoBehaviour{
 public CanvasGroup group; public float fadeDuration=0.35f; bool dismissed=false;
 void Start(){ if(group!=null){ group.alpha=0.9f; group.interactable=false; group.blocksRaycasts=false; } }
 void Update(){
   if(dismissed) return;
   if(Input.anyKeyDown) { StartCoroutine(FadeOut()); return; }
   if(Mathf.Abs(Input.GetAxisRaw("Horizontal"))>0.01f || Mathf.Abs(Input.GetAxisRaw("Vertical"))>0.01f) { StartCoroutine(FadeOut()); }
 }
 IEnumerator FadeOut(){
   dismissed = true;
   if(group==null){ gameObject.SetActive(false); yield break; }
   float t=0f; float start=group.alpha;
   while(t<fadeDuration){ t+=Time.unscaledDeltaTime; group.alpha = Mathf.Lerp(start, 0f, t/fadeDuration); yield return null; }
   group.alpha = 0f; gameObject.SetActive(false);
 }
}