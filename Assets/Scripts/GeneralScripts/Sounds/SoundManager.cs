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

    [Header("BGM Settings")]
    [SerializeField] private float fadeDuration = 1f;
    [SerializeField] private float titleBgmVolume = 0.5f;
    [SerializeField] private float playingBgmVolume = 0.5f;
    [SerializeField] private float boardBgmVolume = 1f;
    [SerializeField] private float gameOverBgmVolume = 0.5f;
    [SerializeField] private float victoryBgmVolume = 0.5f;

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
    private bool _isBoardOpen;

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

        //EventManager.OnGameOver += TriggerGameOverMusic;
        EventManager.OnReturnToMainMenu += TriggerTitleMusic;

        EventManager.OnListenStateChanged += HandleVacuumVolumeOnListening;
        EventManager.OnCleanerCaught += EnsureVacuumLoop;

        EventManager.OnBoardOpened += HandleBoardOpened;
        EventManager.OnBoardClosed += HandleBoardClosed;

        // Do not connect OnCaughtGameOver here.
        // The result panel should start game over music when it actually opens.
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= HandleSceneLoaded;

        EventManager.OnGameStarted -= HandleGameStarted;
        EventManager.OnGamePaused -= HandleGamePaused;
        EventManager.OnGameResumed -= HandleGameResumed;

        //EventManager.OnGameOver -= TriggerGameOverMusic;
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
        _isBoardOpen = false;
        PlayMusicForCurrentScene();
    }

    private void PlayMusicForCurrentScene()
    {
        string sceneName = SceneManager.GetActiveScene().name;

        if (sceneName == "MainMenuScene")
        {
            _gameplayStarted = false;
            _isBoardOpen = false;
            StopVacuumLoop();
            PlayBGM(titleBGM, titleBgmVolume);
        }
        else if (sceneName == "GameScene")
        {
            StopVacuumLoop();
            _gameplayStarted = false;
            _isBoardOpen = false;
            PlayBGM(titleBGM, titleBgmVolume);
        }
    }

    private void HandleGameStarted(DayConfig config)
    {
        _gameplayStarted = true;
        _isBoardOpen = false;
        PlayBGM(playingBGM, playingBgmVolume);
        StartVacuumLoop();
    }

    private void PlayBGM(AudioClip newClip, float targetVolume)
    {
        if (!newClip) return;

        if (_audioPool == null)
        {
            _audioPool = AudioPool.Instance;
        }

        if (_audioPool == null) return;

        targetVolume = Mathf.Clamp01(targetVolume);

        if (_currentBgmSource &&
            _currentBgmSource.Source.clip == newClip &&
            _currentBgmSource.Source.isPlaying)
        {
            _currentBgmSource.Source.DOKill();
            _currentBgmSource.Source.DOFade(targetVolume, fadeDuration).SetUpdate(true);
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

        newSource.DOFade(targetVolume, fadeDuration).SetUpdate(true);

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
        source.volume = Mathf.Clamp01(volume);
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
        if (_isBoardOpen) return;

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
        source.volume = Mathf.Clamp01(volume);
        source.pitch = 1f;
        source.loop = false;
        source.spatialBlend = 0f;
        source.Play();

        float clipLength = customLength > 0f ? customLength : source.clip.length;
        StartCoroutine(ReturnToPoolDelayed(audioSourcePoolable, clipLength));
    }

    private IEnumerator ReturnToPoolDelayed(AudioSourcePoolable audioSourcePoolable, float delay)
    {
        yield return new WaitForSecondsRealtime(delay);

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
        if (_isBoardOpen) return;

        EnsureVacuumLoop();

        if (_vacuumSource == null || _vacuumSource.Source == null) return;

        _vacuumSource.Source.DOKill();

        float targetVolume = isListening ? vacuumListeningVolume : vacuumNormalVolume;
        _vacuumSource.Source.DOFade(targetVolume, vacuumFadeDuration).SetUpdate(true);
    }

    private void TriggerGameOverMusic()
    {
        _gameplayStarted = false;
        _isBoardOpen = false;
        StopVacuumLoop();
        PlayBGM(gameOverBGM, gameOverBgmVolume);
    }

    private void TriggerTitleMusic()
    {
        _gameplayStarted = false;
        _isBoardOpen = false;
        StopVacuumLoop();
        PlayBGM(titleBGM, titleBgmVolume);
    }

    private void TriggerVictoryMusic()
    {
        _gameplayStarted = false;
        _isBoardOpen = false;
        StopVacuumLoop();
        PlayBGM(victoryBGM, victoryBgmVolume);
    }

    private void HandleGamePaused()
    {
        if (_isBoardOpen)
        {
            PauseVacuumOnly();
            return;
        }

        if (_currentBgmSource)
        {
            _prePauseVolume = _currentBgmSource.Source.volume;
            _currentBgmSource.Source.DOKill();
            _currentBgmSource.Source.DOFade(_prePauseVolume * 0.3f, 0.2f).SetUpdate(true);
        }

        PauseVacuumOnly();
    }

    private void HandleGameResumed()
    {
        if (_isBoardOpen)
        {
            return;
        }

        if (_currentBgmSource)
        {
            _currentBgmSource.Source.DOKill();
            _currentBgmSource.Source.DOFade(_prePauseVolume, 0.2f).SetUpdate(true);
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

    private void PauseVacuumOnly()
    {
        if (_vacuumSource)
        {
            _vacuumSource.Source.Pause();
        }
    }

    private void HandleBoardOpened()
    {
        _isBoardOpen = true;

        if (_vacuumSource)
        {
            _vacuumSource.Source.Pause();
        }

        PlayBGM(boardBGM, boardBgmVolume);
    }

    private void HandleBoardClosed()
    {
        _isBoardOpen = false;

        if (_gameplayStarted)
        {
            PlayBGM(playingBGM, playingBgmVolume);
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

    public void StopCurrentBGM()
    {
        if (_currentBgmSource == null || _currentBgmSource.Source == null)
            return;

        _currentBgmSource.Source.DOKill();
        _currentBgmSource.Source.Stop();

        if (_audioPool != null)
        {
            _audioPool.Return(_currentBgmSource);
        }

        _currentBgmSource = null;
    }

    public void PlayVictoryMusicFromResultPanel()
    {
        TriggerVictoryMusic();
    }

    public void PlayGameOverMusicFromResultPanel()
    {
        TriggerGameOverMusic();
    }
}