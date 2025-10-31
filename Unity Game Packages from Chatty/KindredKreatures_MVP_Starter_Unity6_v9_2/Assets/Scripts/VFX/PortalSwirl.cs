using UnityEngine;
public class PortalSwirl:MonoBehaviour{
 public Transform swirlA, swirlB;
 public float rotSpeedA = 45f;
 public float rotSpeedB = -30f;
 public float pulseAmp = 0.06f;
 public float pulseSpeed = 1.6f;
 Vector3 baseScaleA, baseScaleB;
 void Start(){
  if(swirlA) baseScaleA = swirlA.localScale; if(swirlB) baseScaleB = swirlB.localScale;
 }
 void Update(){
  if(swirlA){ swirlA.Rotate(0, rotSpeedA*Time.deltaTime, 0, Space.Self); float s = 1f + Mathf.Sin(Time.time*pulseSpeed)*pulseAmp; swirlA.localScale = baseScaleA * s; }
  if(swirlB){ swirlB.Rotate(0, rotSpeedB*Time.deltaTime, 0, Space.Self); float s = 1f + Mathf.Cos(Time.time*pulseSpeed*0.9f)*pulseAmp; swirlB.localScale = baseScaleB * s; }
 }
}