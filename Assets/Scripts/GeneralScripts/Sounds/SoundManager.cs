using System.Collections;
using Character;
using DayManagement;
using DG.Tweening;
using UnityEngine;
using GeneralScripts;
using GeneralScripts.Sounds;

public class SoundManager : MonoSingleton<SoundManager>
{
    [Header("Background Music Tracks")]
    [SerializeField] private AudioClip titleBGM;
    [SerializeField] private AudioClip playingBGM;
    [SerializeField] private AudioClip gameOverBGM;
    [SerializeField] private AudioClip victoryBGM;
    
    [Header("Settings")]
    [SerializeField] private float fadeDuration = 1f;
    [SerializeField] private float defaultBgmVolume = 0.3f;
    
    [Header("Vacuum Cleaner SFX Settings")]
    [SerializeField] private AudioClip vacuumAudioClip;
    [SerializeField] private float vacuumNormalVolume = 0.5f;
    [SerializeField] private float vacuumListeningVolume = 0.1f;
    [SerializeField] private float vacuumFadeDuration = 0.2f;

    private AudioPool _audioPool;
    private AudioSourcePoolable _currentBgmSource;
    private AudioSourcePoolable _vacuumSource;
    private float _prePauseVolume;
    private Transform _cachedPlayerTransform;

    private void Awake()
    {
        _audioPool = AudioPool.Instance;
    }

    private void Start()
    {
        PlayBGM(titleBGM);
    }
    
    private void PlayBGM(AudioClip newClip)
    {
        if (!newClip || _audioPool == null) return;
        if (_currentBgmSource && _currentBgmSource.Source.clip == newClip && _currentBgmSource.Source.isPlaying) return;

        AudioSourcePoolable oldBGM = _currentBgmSource;
        _currentBgmSource = _audioPool.Get();
        _currentBgmSource.transform.SetParent(transform);
        
        _currentBgmSource.Source.clip = newClip;
        _currentBgmSource.Source.loop = true;
        _currentBgmSource.Source.spatialBlend = 0f; 
        _currentBgmSource.Source.volume = 0f;
        _currentBgmSource.Source.Play();
        
        _currentBgmSource.Source.DOFade(defaultBgmVolume, fadeDuration);
        
        if (oldBGM)
        {
            oldBGM.Source.DOFade(0f, fadeDuration / 2f).OnComplete(() =>
            {
                oldBGM.Source.Stop();
                _audioPool.Return(oldBGM);
            }); 
        }
    }
    
    public AudioSourcePoolable PlayLoopingSoundFX(AudioClip clip, Transform targetTransform, float volume)
    {
        if (!clip || _audioPool == null) return null;

        AudioSourcePoolable audioSourcePoolable = _audioPool.Get();
        AudioSource source = audioSourcePoolable.Source;
        
        audioSourcePoolable.transform.SetParent(targetTransform);
        audioSourcePoolable.transform.localPosition = Vector3.zero;
        
        source.clip = clip;
        source.volume = volume;
        source.loop = true;
        source.spatialBlend = 1f; 
        source.pitch = Random.Range(0.9f, 1.1f); 
        
        source.Play();
        return audioSourcePoolable;
    }

    // Automatically handles starting the vacuum by finding the player dynamically
    private void HandleVacuumOnDayStarted(DayConfig config)
    {
        if (_vacuumSource != null) StopVacuumLoop();

        // Find the player dynamically using their component to keep it decoupled
        if (_cachedPlayerTransform == null)
        {
            PlayerMovement player = FindFirstObjectByType<PlayerMovement>();
            if (player != null) _cachedPlayerTransform = player.transform;
        }

        if (vacuumAudioClip != null && _cachedPlayerTransform != null)
        {
            _vacuumSource = PlayLoopingSoundFX(vacuumAudioClip, _cachedPlayerTransform, vacuumNormalVolume);
        }
    }

    private void StopVacuumLoop()
    {
        if (_vacuumSource != null)
        {
            _vacuumSource.Source.Stop();
            _audioPool.Return(_vacuumSource);
            _vacuumSource = null;
        }
    }
    
    public void PlaySoundFXClip(AudioClip clip, Transform spawnTransform, float volume, float customLength = -1)
    {
        if (!clip || _audioPool == null) return;

        AudioSourcePoolable audioSourcePoolable = _audioPool.Get();
        AudioSource source = audioSourcePoolable.Source;
        audioSourcePoolable.transform.position = spawnTransform.position;
        
        source.clip = clip;
        source.volume = volume;
        source.pitch = 1f;
        source.spatialBlend = 0f; 
        source.Play();
        
        float clipLength = (customLength > 0f) ? customLength : source.clip.length;
        StartCoroutine(ReturnToPoolDelayed(audioSourcePoolable, clipLength));
    }

    private IEnumerator ReturnToPoolDelayed(AudioSourcePoolable audioSourcePoolable, float delay)
    {
        yield return new WaitForSeconds(delay);
        if (_audioPool != null) _audioPool.Return(audioSourcePoolable);
    }

    public void StopAllSounds()
    {
        StopVacuumLoop();
        AudioSource[] allAudioSources = FindObjectsByType<AudioSource>(FindObjectsSortMode.None);
        foreach (AudioSource source in allAudioSources) source.Stop();
    }
    
    private void OnEnable()
    {
        EventManager.OnGameStarted += TriggerGameplayMusic;
        EventManager.OnGamePaused += HandleGamePaused;
        EventManager.OnGameResumed += HandleGameResumed;
        EventManager.OnAllCluesCollected += TriggerVictoryMusic;
        EventManager.OnGameOver += TriggerGameOverMusic;
        EventManager.OnReturnToMainMenu += TriggerTitleMusic;
        EventManager.OnListenStateChanged += HandleVacuumVolumeOnListening;
        EventManager.OnDayStarted += HandleVacuumOnDayStarted;
        EventManager.OnListenComplete += StopVacuumLoop;
        EventManager.OnCleanerCaught += StopVacuumLoop;
        EventManager.OnDayFailed += StopVacuumLoop;
    }

    private void OnDisable()
    {
        EventManager.OnGameStarted -= TriggerGameplayMusic;
        EventManager.OnGamePaused -= HandleGamePaused;
        EventManager.OnGameResumed -= HandleGameResumed;
        EventManager.OnAllCluesCollected -= TriggerVictoryMusic;
        EventManager.OnGameOver -= TriggerGameOverMusic;
        EventManager.OnReturnToMainMenu -= TriggerTitleMusic;
        EventManager.OnListenStateChanged -= HandleVacuumVolumeOnListening;
        EventManager.OnDayStarted -= HandleVacuumOnDayStarted;
        EventManager.OnListenComplete -= StopVacuumLoop;
        EventManager.OnCleanerCaught -= StopVacuumLoop;
        EventManager.OnDayFailed -= StopVacuumLoop;
    }
    
    private void HandleVacuumVolumeOnListening(bool isListening)
    {
        if (_vacuumSource == null || _vacuumSource.Source == null) return;
        _vacuumSource.Source.DOKill();
        if (isListening)
            _vacuumSource.Source.DOFade(vacuumListeningVolume, vacuumFadeDuration);
        else
            _vacuumSource.Source.DOFade(vacuumNormalVolume, vacuumFadeDuration);
    }

    private void TriggerGameplayMusic() => PlayBGM(playingBGM);
    private void TriggerGameOverMusic() => PlayBGM(gameOverBGM);
    private void TriggerTitleMusic() => PlayBGM(titleBGM);
    private void TriggerVictoryMusic() => PlayBGM(victoryBGM);

    private void HandleGamePaused()
    {
        if (_currentBgmSource)
        {
            _prePauseVolume = _currentBgmSource.Source.volume;
            _currentBgmSource.Source.DOFade(_prePauseVolume * 0.3f, 0.2f);
        }
        if (_vacuumSource) _vacuumSource.Source.Pause();
    }

    private void HandleGameResumed()
    {
        if (_currentBgmSource) _currentBgmSource.Source.DOFade(_prePauseVolume, 0.2f);
        if (_vacuumSource) _vacuumSource.Source.UnPause();
    }
}