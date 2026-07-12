using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class IntroAudioController : MonoBehaviour
{
    [Header("Intro Sound")]
    [SerializeField] private AudioClip introAudioClip;

    [Range(0f, 1f)]
    [SerializeField] private float introVolume = 1f;

    [Header("Intro Speed")]
    [Range(0.5f, 1.5f)]
    [SerializeField] private float introPitch = 0.95f;

    private AudioSource _audioSource;

    private void Awake()
    {
        _audioSource = GetComponent<AudioSource>();

        _audioSource.playOnAwake = false;
        _audioSource.loop = false;
        _audioSource.spatialBlend = 0f;
    }

    private void Start()
    {
        // Stop the music that was playing before the intro.
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.StopCurrentBGM();
        }

        PlayIntroSound();
    }

    private void PlayIntroSound()
    {
        if (introAudioClip == null)
        {
            Debug.LogWarning("Intro audio clip was not assigned.");
            return;
        }

        _audioSource.clip = introAudioClip;
        _audioSource.volume = introVolume;
        _audioSource.pitch = introPitch;
        _audioSource.Play();
    }

    private void OnDisable()
    {
        // Prevent the intro sound from continuing into the next scene.
        if (_audioSource != null)
        {
            _audioSource.Stop();
        }
    }
}