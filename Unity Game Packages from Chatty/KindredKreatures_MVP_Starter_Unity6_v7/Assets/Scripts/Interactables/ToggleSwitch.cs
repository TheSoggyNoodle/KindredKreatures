using UnityEngine;
public class ToggleSwitch : MonoBehaviour, IPulseReactive{
 public Renderer knob;
 public Color offColor = new Color(0.7f,0.7f,0.75f,1f);
 public Color onColor  = new Color(0.6f,0.9f,0.75f,1f);
 public bool isOn=false;
 public void OnPulse(Vector3 origin, float strength){
   isOn = !isOn;
   if(knob==null) knob = GetComponent<Renderer>();
   if(knob!=null){
     var m = knob.sharedMaterial;
     if(m!=null){
       var c = isOn?onColor:offColor;
       if(m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
       else if(m.HasProperty("_Color")) m.color=c;
     }
   }
   KPEvents.OnKindredMoment?.Invoke(isOn? "Switch On":"Switch Off");
 }
}