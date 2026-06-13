using System.Collections;
using DayManagement;
using DG.Tweening;
using GeneralScripts;
using GeneralScripts.Sounds;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SoundManager : MonoSingleton<SoundManager>
{
    [Header("Background Music Tracks")]
    [SerializeField] private AudioClip titleBGM;
    [SerializeField] private AudioClip playingBGM;
    [SerializeField] private AudioClip boardBGM;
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

    private bool _gameplayStarted;
    private bool _vacuumRequestedBeforeGameplayStarted;

    private void Awake()
    {
        DontDestroyOnLoad(transform.root.gameObject);
        _audioPool = AudioPool.Instance;
    }

    private void Start()
    {
        PlayMusicForCurrentScene();
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += HandleSceneLoaded;

        EventManager.OnGameStarted += HandleGameStarted;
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
        SceneManager.sceneLoaded -= HandleSceneLoaded;

        EventManager.OnGameStarted -= HandleGameStarted;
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

    private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        PlayMusicForCurrentScene();
    }

    private void PlayMusicForCurrentScene()
    {
        string sceneName = SceneManager.GetActiveScene().name;

        if (sceneName == "MainMenuScene")
        {
            _gameplayStarted = false;
            _vacuumRequestedBeforeGameplayStarted = false;
            StopVacuumLoop();
            PlayBGM(titleBGM);
        }
        else if (sceneName == "GameScene")
        {
            StopVacuumLoop();

            if (DayState.currentDayNumber > 1 || DayState.isReturningToGame)
            {
                _gameplayStarted = true;
                _vacuumRequestedBeforeGameplayStarted = false;
                PlayBGM(playingBGM);
            }
            else
            {
                _gameplayStarted = false;
                _vacuumRequestedBeforeGameplayStarted = false;
                PlayBGM(titleBGM);
            }
        }
        else if (sceneName == "SpyBoardScene")
        {
            _gameplayStarted = false;
            _vacuumRequestedBeforeGameplayStarted = false;
            StopVacuumLoop();
            PlayBGM(boardBGM);
        }
    }

    private void HandleGameStarted()
    {
        _gameplayStarted = true;
        PlayBGM(playingBGM);

        if (_vacuumRequestedBeforeGameplayStarted)
        {
            StartVacuumLoop();
            _vacuumRequestedBeforeGameplayStarted = false;
        }
    }

    private void PlayBGM(AudioClip newClip)
    {
        if (!newClip || _audioPool == null) return;

        if (_currentBgmSource &&
            _currentBgmSource.Source.clip == newClip &&
            _currentBgmSource.Source.isPlaying)
        {
            return;
        }

        AudioSourcePoolable oldBGM = _currentBgmSource;

        _currentBgmSource = _audioPool.Get();
        _currentBgmSource.transform.SetParent(transform);
        _currentBgmSource.transform.localPosition = Vector3.zero;

        AudioSource newSource = _currentBgmSource.Source;
        newSource.DOKill();
        newSource.clip = newClip;
        newSource.loop = true;
        newSource.spatialBlend = 0f;
        newSource.volume = 0f;
        newSource.pitch = 1f;
        newSource.Play();

        newSource.DOFade(defaultBgmVolume, fadeDuration);

        if (oldBGM)
        {
            oldBGM.Source.DOKill();
            oldBGM.Source.Stop();

            if (_audioPool != null)
            {
                _audioPool.Return(oldBGM);
            }
        }
    }

    private AudioSourcePoolable PlayLoopingSoundFX(AudioClip clip, float volume)
    {
        if (!clip || _audioPool == null) return null;

        AudioSourcePoolable audioSourcePoolable = _audioPool.Get();
        audioSourcePoolable.transform.SetParent(transform);
        audioSourcePoolable.transform.localPosition = Vector3.zero;

        AudioSource source = audioSourcePoolable.Source;
        source.DOKill();
        source.clip = clip;
        source.volume = volume;
        source.loop = true;
        source.spatialBlend = 0f;
        source.pitch = 1f;
        source.Play();

        return audioSourcePoolable;
    }

    private void HandleVacuumOnDayStarted(DayConfig config)
    {
        if (!_gameplayStarted)
        {
            _vacuumRequestedBeforeGameplayStarted = true;
            return;
        }

        StartVacuumLoop();
    }

    private void StartVacuumLoop()
    {
        StopVacuumLoop();

        if (vacuumAudioClip != null)
        {
            _vacuumSource = PlayLoopingSoundFX(vacuumAudioClip, vacuumNormalVolume);
        }
    }

    private void StopVacuumLoop()
    {
        if (_vacuumSource == null) return;

        _vacuumSource.Source.DOKill();
        _vacuumSource.Source.Stop();

        if (_audioPool != null)
        {
            _audioPool.Return(_vacuumSource);
        }

        _vacuumSource = null;
    }

    public void PlaySoundFXClip(AudioClip clip, Transform spawnTransform, float volume, float customLength = -1)
    {
        if (!clip || _audioPool == null || spawnTransform == null) return;

        AudioSourcePoolable audioSourcePoolable = _audioPool.Get();
        audioSourcePoolable.transform.SetParent(transform);
        audioSourcePoolable.transform.position = spawnTransform.position;

        AudioSource source = audioSourcePoolable.Source;
        source.DOKill();
        source.clip = clip;
        source.volume = volume;
        source.pitch = 1f;
        source.loop = false;
        source.spatialBlend = 0f;
        source.Play();

        float clipLength = customLength > 0f ? customLength : source.clip.length;
        StartCoroutine(ReturnToPoolDelayed(audioSourcePoolable, clipLength));
    }

    private IEnumerator ReturnToPoolDelayed(AudioSourcePoolable audioSourcePoolable, float delay)
    {
        yield return new WaitForSeconds(delay);

        if (audioSourcePoolable == null || audioSourcePoolable.Source == null) yield break;

        audioSourcePoolable.Source.DOKill();
        audioSourcePoolable.Source.Stop();

        if (_audioPool != null)
        {
            _audioPool.Return(audioSourcePoolable);
        }
    }

    private void HandleVacuumVolumeOnListening(bool isListening)
    {
        if (_vacuumSource == null || _vacuumSource.Source == null) return;

        _vacuumSource.Source.DOKill();

        float targetVolume = isListening ? vacuumListeningVolume : vacuumNormalVolume;
        _vacuumSource.Source.DOFade(targetVolume, vacuumFadeDuration);
    }

    private void TriggerGameOverMusic()
    {
        StopVacuumLoop();
        PlayBGM(gameOverBGM);
    }

    private void TriggerTitleMusic()
    {
        _gameplayStarted = false;
        _vacuumRequestedBeforeGameplayStarted = false;
        StopVacuumLoop();
        PlayBGM(titleBGM);
    }

    private void TriggerVictoryMusic()
    {
        StopVacuumLoop();
        PlayBGM(victoryBGM);
    }

    private void HandleGamePaused()
    {
        if (_currentBgmSource)
        {
            _prePauseVolume = _currentBgmSource.Source.volume;
            _currentBgmSource.Source.DOKill();
            _currentBgmSource.Source.DOFade(_prePauseVolume * 0.3f, 0.2f);
        }

        if (_vacuumSource)
        {
            _vacuumSource.Source.Pause();
        }
    }

    private void HandleGameResumed()
    {
        if (_currentBgmSource)
        {
            _currentBgmSource.Source.DOKill();
            _currentBgmSource.Source.DOFade(_prePauseVolume, 0.2f);
        }

        if (_vacuumSource)
        {
            _vacuumSource.Source.UnPause();
        }
    }
}