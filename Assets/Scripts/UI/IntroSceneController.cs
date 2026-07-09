using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class IntroSceneController : MonoBehaviour
{
    [Header("Intro Screens")]
    [SerializeField] private GameObject introScreen1;
    [SerializeField] private GameObject introScreen2;

    [Header("Scene After Intro")]
    [SerializeField] private string tutorialSceneName = "TutorialScene";

    [Header("Skip Intro")]
    [SerializeField] private bool allowSkipIntro = true;

    private int _currentScreen = 0;
    private bool _waitingForInitialKeyRelease = true;
    private bool _isLoadingNextScene = false;

    private void Start()
    {
        Time.timeScale = 1f;

        if (introScreen1 != null)
            introScreen1.SetActive(true);

        if (introScreen2 != null)
            introScreen2.SetActive(false);

        _currentScreen = 0;
    }

    private void Update()
    {
        if (_isLoadingNextScene)
            return;

        if (Keyboard.current == null)
            return;

        // Prevent the Enter press from the Tutorial button from affecting the intro scene.
        if (_waitingForInitialKeyRelease)
        {
            if (!Keyboard.current.enterKey.isPressed &&
                !Keyboard.current.xKey.isPressed &&
                !Keyboard.current.escapeKey.isPressed)
            {
                _waitingForInitialKeyRelease = false;
            }

            return;
        }

        // Enter moves between intro screens.
        if (Keyboard.current.enterKey.wasPressedThisFrame)
        {
            Advance();
        }

        // X or Esc skips the intro and goes directly to the tutorial scene.
        if (allowSkipIntro &&
            (Keyboard.current.xKey.wasPressedThisFrame ||
             Keyboard.current.escapeKey.wasPressedThisFrame))
        {
            FinishIntro();
        }
    }

    private void Advance()
    {
        if (_currentScreen == 0)
        {
            _currentScreen = 1;

            if (introScreen1 != null)
                introScreen1.SetActive(false);

            if (introScreen2 != null)
                introScreen2.SetActive(true);

            return;
        }

        FinishIntro();
    }

    private void FinishIntro()
    {
        if (_isLoadingNextScene)
            return;

        _isLoadingNextScene = true;
        Time.timeScale = 1f;

        SceneManager.LoadScene(tutorialSceneName);
    }
}