using UnityEngine;

[DisallowMultipleComponent]
public class HookPulseSFX : MonoBehaviour
{
    [Header("Optional overrides (leave blank to auto-find)")]
    public KreatureController player;
    public AIKindred ai;

    void Awake()
    {
        // Auto-find if not wired in the Inspector
        if (player == null) player = FindObjectOfType<KreatureController>();
        if (ai == null)     ai     = FindObjectOfType<AIKindred>();
    }

    void OnEnable()
    {
        if (player != null) player.OnPulse   += OnPlayerPulse;
        if (ai     != null) ai.OnAIPulse     += OnAIPulse;
    }

    void OnDisable()
    {
        if (player != null) player.OnPulse   -= OnPlayerPulse;
        if (ai     != null) ai.OnAIPulse     -= OnAIPulse;
    }

    void OnPlayerPulse()  => SfxBank.I?.PlayPulse(player.transform.position);
    void OnAIPulse()      => SfxBank.I?.PlayPulse(ai.transform.position);
}
