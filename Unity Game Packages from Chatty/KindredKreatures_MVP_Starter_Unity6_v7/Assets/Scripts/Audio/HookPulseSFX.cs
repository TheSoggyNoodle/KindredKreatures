using UnityEngine;
[RequireComponent(typeof(AudioSFXSynth))]
public class HookPulseSFX : MonoBehaviour{
 public PulseEmitter emitter;
 AudioSFXSynth synth;
 void Awake(){ synth = GetComponent<AudioSFXSynth>(); }
 void OnEnable(){ if(emitter!=null) emitter.OnEmitted += OnEmit; }
 void OnDisable(){ if(emitter!=null) emitter.OnEmitted -= OnEmit; }
 void OnEmit(){ synth.PlayPulse(); }
}