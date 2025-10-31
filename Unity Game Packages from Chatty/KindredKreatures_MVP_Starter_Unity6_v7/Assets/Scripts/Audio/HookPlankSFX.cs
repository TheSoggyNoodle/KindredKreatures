using UnityEngine;
[RequireComponent(typeof(AudioSFXSynth))]
public class HookPlankSFX : MonoBehaviour{
 AudioSFXSynth synth;
 void Awake(){ synth = GetComponent<AudioSFXSynth>(); }
 void Start(){
   var plank = GetComponent<Puzzle.BridgePlank>();
   // fallback: try without namespace if user moves file
   if(plank==null) plank = GetComponent<BridgePlank>();
   var src = gameObject.AddComponent<AudioSource>(); // ensure presence for Play() in plank
   src.playOnAwake=false; src.spatialBlend=0f; src.volume=0.7f;
   if(synth!=null) synth.PlayThunk(); // optional initial cue? keep silent
 }
}