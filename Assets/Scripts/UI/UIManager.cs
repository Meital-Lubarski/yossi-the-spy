using DayManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using GeneralScripts;
using UI;
using UI.Board;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    [Header("UI Panels Scripts")]
    [SerializeField] private MainMenuPanel mainMenuPanel;
    [SerializeField] private PauseMenuPanel pauseMenuPanel;
    [SerializeField] private string mainMenuSceneName = "MainMenuScene";

    [Header("Gameplay UI Reference")]
    [SerializeField] private GameObject gameplayUI;

    [Header("Game Loop Reference")]
    [SerializeField] private DaysHandle daysHandle;

    [Header("Board Overlay")]
    [SerializeField] private BoardOverlayController boardOverlay;

    [Header("Keyboard Navigation First Selected Buttons")]
    [SerializeField] private GameObject mainMenuFirstButton;
    [SerializeField] private GameObject pauseMenuFirstButton;

    private bool _isGamePlaying = false;

    private void OnEnable()
    {
        if (mainMenuPanel != null)
            mainMenuPanel.OnPlayClicked += HandleGameStarted;

        EventManager.OnGamePaused += HandleGamePaused;
        EventManager.OnGameResumed += HandleGameResumed;
        EventManager.OnReturnToMainMenu += HandleReturnToMainMenu;
    }

    private void OnDisable()
    {
        if (mainMenuPanel != null)
            mainMenuPanel.OnPlayClicked -= HandleGameStarted;

        EventManager.OnGamePaused -= HandleGamePaused;
        EventManager.OnGameResumed -= HandleGameResumed;
        EventManager.OnReturnToMainMenu -= HandleReturnToMainMenu;
    }

    private void Start()
    {
        // Start the game immediately when the gameplay scene loads.
        // This skips the old "Press X to start" panel.
        HandleGameStarted();
    }

    private void Update()
    {
        if (!_isGamePlaying)
            return;

        if (boardOverlay != null && boardOverlay.IsBoardOpen)
            return;

        if (Keyboard.current != null &&
            (Keyboard.current.escapeKey.wasPressedThisFrame ||
             Keyboard.current.pKey.wasPressedThisFrame))
        {
            if (Time.timeScale == 0f)
                EventManager.OnGameResumed?.Invoke();
            else
                EventManager.OnGamePaused?.Invoke();
        }
    }

    private void HandleStartPanel()
    {
        _isGamePlaying = false;
        Time.timeScale = 0f;

        if (mainMenuPanel != null)
            mainMenuPanel.TogglePanel(true);

        if (pauseMenuPanel != null)
            pauseMenuPanel.TogglePanel(false);

        if (gameplayUI != null)
            gameplayUI.SetActive(false);

        SetFocus(mainMenuFirstButton);
    }

    private void HandleGameStarted()
    {
        if (_isGamePlaying)
            return;

        _isGamePlaying = true;
        Time.timeScale = 1f;

        // Hide the old start panel completely.
        if (mainMenuPanel != null)
            mainMenuPanel.TogglePanel(false);

        if (pauseMenuPanel != null)
            pauseMenuPanel.TogglePanel(false);

        // Show the real gameplay UI immediately.
        if (gameplayUI != null)
            gameplayUI.SetActive(true);

        // Start the day/game logic immediately.
        if (daysHandle != null)
            daysHandle.ResetAndStartGame();
    }

    private void HandleGamePaused()
    {
        Time.timeScale = 0f;

        if (pauseMenuPanel != null)
            pauseMenuPanel.TogglePanel(true);

        SetFocus(pauseMenuFirstButton);
    }

    private void HandleGameResumed()
    {
        Time.timeScale = 1f;

        if (pauseMenuPanel != null)
            pauseMenuPanel.TogglePanel(false);
    }

    private void HandleReturnToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }

    private void SetFocus(GameObject buttonToSelect)
    {
        if (EventSystem.current != null && buttonToSelect != null)
        {
            EventSystem.current.SetSelectedGameObject(buttonToSelect);
        }
    }
}