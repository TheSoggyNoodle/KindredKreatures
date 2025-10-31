using UnityEngine; using System.Collections;
public class CameraBumpOnMoment : MonoBehaviour{
 public float posAmp = 0.08f; public float rotAmp = 0.35f; public float duration = 0.18f;
 Vector3 basePos; Vector3 baseEuler; bool busy=false;
 void Start(){ basePos = transform.localPosition; baseEuler = transform.localEulerAngles; KPEvents.OnKindredMoment += Kick; }
 void OnDestroy(){ KPEvents.OnKindredMoment -= Kick; }
 void Kick(string reason){ if(!busy) StartCoroutine(Co()); }
 IEnumerator Co(){
  busy=true; float t=0f;
  while(t<duration){ t+=Time.deltaTime; float k = 1f - Mathf.Pow(1f - Mathf.Clamp01(t/duration), 2f);
    transform.localPosition = basePos + new Vector3(0, Mathf.Sin(k*3.1415f)*posAmp, 0);
    transform.localEulerAngles = baseEuler + new Vector3(Mathf.Sin(k*3.1415f)*rotAmp,0,0);
    yield return null;
  }
  transform.localPosition = basePos; transform.localEulerAngles = baseEuler; busy=false;
 }
}