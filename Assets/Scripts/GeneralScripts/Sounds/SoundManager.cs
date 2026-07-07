using System.Collections;
using DayManagement;
using DG.Tweening;
using GeneralScripts;
using GeneralScripts.Sounds;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SoundManager : MonoSingleton<SoundManager>
{
    private static SoundManager _soundManagerInstance;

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

    private void Awake()
    {
        // Prevent duplicate SoundManagers after returning to menu / reloading scenes.
        if (_soundManagerInstance != null && _soundManagerInstance != this)
        {

            enabled = false;
            Destroy(gameObject);
            return;
        }

        _soundManagerInstance = this;

        // Keep the audio system alive between scenes.
        // If SoundManager is inside an AudioSystem root together with AudioPool,
        // this keeps both alive.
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

        EventManager.OnGameOver += TriggerGameOverMusic;
        EventManager.OnCaughtGameOver += TriggerGameOverMusic;
        EventManager.OnReturnToMainMenu += TriggerTitleMusic;

        EventManager.OnListenStateChanged += HandleVacuumVolumeOnListening;
        EventManager.OnCleanerCaught += EnsureVacuumLoop;

        EventManager.OnBoardOpened += HandleBoardOpened;
        EventManager.OnBoardClosed += HandleBoardClosed;

        // Do NOT connect OnListenComplete to StopVacuumLoop.
        // Do NOT connect OnCleanerCaught to StopVacuumLoop.
        // Do NOT connect OnAllCluesCollected to TriggerVictoryMusic.
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= HandleSceneLoaded;

        EventManager.OnGameStarted -= HandleGameStarted;
        EventManager.OnGamePaused -= HandleGamePaused;
        EventManager.OnGameResumed -= HandleGameResumed;

        EventManager.OnGameOver -= TriggerGameOverMusic;
        EventManager.OnCaughtGameOver -= TriggerGameOverMusic;
        EventManager.OnReturnToMainMenu -= TriggerTitleMusic;

        EventManager.OnListenStateChanged -= HandleVacuumVolumeOnListening;
        EventManager.OnCleanerCaught -= EnsureVacuumLoop;

        EventManager.OnBoardOpened -= HandleBoardOpened;
        EventManager.OnBoardClosed -= HandleBoardClosed;
    }

    private void OnDestroy()
    {
        if (_soundManagerInstance == this)
        {
            _soundManagerInstance = null;
        }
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
            StopVacuumLoop();
            PlayBGM(titleBGM);
        }
        else if (sceneName == "GameScene")
        {
            StopVacuumLoop();
            _gameplayStarted = false;
            PlayBGM(titleBGM);
        }
    }

    private void HandleGameStarted(DayConfig config)
    {
        _gameplayStarted = true;
        PlayBGM(playingBGM);
        StartVacuumLoop();
    }

    private void PlayBGM(AudioClip newClip)
    {
        if (!newClip) return;

        if (_audioPool == null)
        {
            _audioPool = AudioPool.Instance;
        }

        if (_audioPool == null) return;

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
        if (!clip) return null;

        if (_audioPool == null)
        {
            _audioPool = AudioPool.Instance;
        }

        if (_audioPool == null) return null;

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

    private void StartVacuumLoop()
    {
        StopVacuumLoop();

        if (vacuumAudioClip != null)
        {
            _vacuumSource = PlayLoopingSoundFX(vacuumAudioClip, vacuumNormalVolume);
        }
    }

    private void EnsureVacuumLoop()
    {
        if (!_gameplayStarted) return;

        if (_vacuumSource == null ||
            _vacuumSource.Source == null ||
            !_vacuumSource.Source.isPlaying)
        {
            StartVacuumLoop();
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
        if (!clip || spawnTransform == null) return;

        if (_audioPool == null)
        {
            _audioPool = AudioPool.Instance;
        }

        if (_audioPool == null) return;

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
        EnsureVacuumLoop();

        if (_vacuumSource == null || _vacuumSource.Source == null) return;

        _vacuumSource.Source.DOKill();

        float targetVolume = isListening ? vacuumListeningVolume : vacuumNormalVolume;
        _vacuumSource.Source.DOFade(targetVolume, vacuumFadeDuration);
    }

    private void TriggerGameOverMusic()
    {
        _gameplayStarted = false;
        StopVacuumLoop();
        PlayBGM(gameOverBGM);
    }

    private void TriggerTitleMusic()
    {
        _gameplayStarted = false;
        StopVacuumLoop();
        PlayBGM(titleBGM);
    }

    private void TriggerVictoryMusic()
    {
        _gameplayStarted = false;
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
        else
        {
            EnsureVacuumLoop();
        }
    }

    private void HandleBoardOpened()
    {
        if (_vacuumSource)
        {
            _vacuumSource.Source.Pause();
        }

        PlayBGM(boardBGM);
    }

    private void HandleBoardClosed()
    {
        PlayBGM(playingBGM);

        if (_vacuumSource)
        {
            _vacuumSource.Source.UnPause();
        }
        else
        {
            EnsureVacuumLoop();
        }
    }

    // Call this from the real victory result panel only.
    public void PlayVictoryMusicFromResultPanel()
    {
        TriggerVictoryMusic();
    }
}