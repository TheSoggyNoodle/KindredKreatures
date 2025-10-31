using UnityEngine;

[DisallowMultipleComponent]
public class HookPlankSFX : MonoBehaviour
{
    // Optional local AudioSource if you later want to route clips through it.
    // (SfxBank uses PlayClipAtPoint, so this isn't required for now.)
    private AudioSource src;

    void Awake()
    {
        src = GetComponent<AudioSource>();
        if (src == null) src = gameObject.AddComponent<AudioSource>();
        src.playOnAwake = false;
        src.spatialBlend = 0f;
        src.volume = 0.7f;
    }

    void Start()
    {
        // Look for a BridgePlank on this same GameObject (no namespace).
        var plank = GetComponent<BridgePlank>();
        // Safe if null; this component can live on any object.
        // If you want a startup cue for debugging, uncomment:
        // SfxBank.I?.PlayPulse(transform.position);
    }

    // Public hooks you can call from other scripts (e.g., BridgeController or animation events)
    public void PlayThunk() => SfxBank.I?.PlayThunk(transform.position);
    public void PlayPulse() => SfxBank.I?.PlayPulse(transform.position);
}
