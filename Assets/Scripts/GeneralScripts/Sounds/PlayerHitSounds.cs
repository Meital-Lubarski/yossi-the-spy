using GeneralScripts;
using GeneralScripts.Sounds;
using UnityEngine;

public class PlayerHitSounds : MonoBehaviour
{
    [Header("Hit SFX")]
    [SerializeField] private AudioClip defaultHitClip;
    [SerializeField] private AudioClip finalHitClip;

    [Header("Settings")]
    [SerializeField] private float volume = 1f;
    [SerializeField] private bool useFinalHitClip = true;

    private void OnEnable()
    {
        EventManager.OnStrikeAdded += HandleStrikeAdded;
    }

    private void OnDisable()
    {
        EventManager.OnStrikeAdded -= HandleStrikeAdded;
    }

    private void HandleStrikeAdded(int currentStrikes)
    {
        AudioClip clipToPlay = defaultHitClip;

        if (useFinalHitClip && currentStrikes >= 3 && finalHitClip != null)
        {
            clipToPlay = finalHitClip;
        }

        PlayHitSound(clipToPlay);
    }

    private void PlayHitSound(AudioClip clip)
    {
        if (clip == null)
            return;

        if (SoundManager.Instance == null)
            return;

        SoundManager.Instance.PlaySoundFXClip(
            clip,
            transform,
            Mathf.Clamp01(volume));
    }
}