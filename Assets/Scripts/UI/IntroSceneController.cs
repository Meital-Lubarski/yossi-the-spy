using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class IntroSceneController : MonoBehaviour
{
    [Header("Intro Video")]
    [SerializeField] private VideoPlayer introVideoPlayer;

    [Header("Scene After Intro")]
    [SerializeField] private string tutorialSceneName = "TutorialScene";

    [Header("Skip Intro")]
    [SerializeField] private bool allowSkipIntro = true;

    [Header("Delay After Video Ends")]
    [SerializeField] private float delayAfterVideoEnds = 1f;

    private bool _waitingForInitialKeyRelease = true;
    private bool _isLoadingNextScene = false;
    private bool _videoFinished = false;

    private void Start()
    {
        Time.timeScale = 1f;

        if (introVideoPlayer == null)
        {
            Debug.LogError("Intro Video Player was not assigned.");
            return;
        }

        // Subscribe to the event fired when the video reaches its end.
        introVideoPlayer.loopPointReached += HandleVideoFinished;

        // Start playing the intro video.
        if (!introVideoPlayer.isPlaying)
        {
            introVideoPlayer.Play();
        }
    }

    private void OnDestroy()
    {
        if (introVideoPlayer != null)
        {
            introVideoPlayer.loopPointReached -= HandleVideoFinished;
        }
    }

    private void Update()
    {
        if (_isLoadingNextScene || _videoFinished)
            return;

        if (!allowSkipIntro)
            return;

        if (Keyboard.current == null)
            return;

        // Ignore the Enter key that was used to open the intro scene.
        if (_waitingForInitialKeyRelease)
        {
            if (!Keyboard.current.enterKey.isPressed)
            {
                _waitingForInitialKeyRelease = false;
            }

            return;
        }

        // Allow the player to skip the intro with Enter.
        if (Keyboard.current.enterKey.wasPressedThisFrame)
        {
            LoadTutorialImmediately();
        }
    }

    private void HandleVideoFinished(VideoPlayer videoPlayer)
    {
        if (_videoFinished)
            return;

        _videoFinished = true;
        allowSkipIntro = false;

        // Pause instead of stopping so the final video frame remains visible.
        videoPlayer.Pause();

        StartCoroutine(LoadTutorialAfterDelay());
    }

    private IEnumerator LoadTutorialAfterDelay()
    {
        yield return new WaitForSecondsRealtime(delayAfterVideoEnds);
        LoadTutorialImmediately();
    }

    private void LoadTutorialImmediately()
    {
        if (_isLoadingNextScene)
            return;

        _isLoadingNextScene = true;
        Time.timeScale = 1f;

        SceneManager.LoadScene(tutorialSceneName);
    }
}