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
        EventManager.OnGameStarted += HandleGameStarted;
        EventManager.OnGamePaused += HandleGamePaused;
        EventManager.OnGameResumed += HandleGameResumed;
        EventManager.OnReturnToMainMenu += HandleReturnToMainMenu;
    }

    private void HandleReturnToMainMenu()
    {
        //This is not best practice and should add this to event
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }

    private void OnDisable()
    {
        EventManager.OnGameStarted -= HandleGameStarted;
        EventManager.OnGamePaused -= HandleGamePaused;
        EventManager.OnGameResumed -= HandleGameResumed;
        EventManager.OnReturnToMainMenu -= HandleReturnToMainMenu;
    }

    private void Start()
    {
        HandleStartPanel();
    }

    private void Update()
    {
        if (!_isGamePlaying) return;
        if (boardOverlay != null && boardOverlay.IsBoardOpen) return;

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

        mainMenuPanel.TogglePanel(true);
        pauseMenuPanel.TogglePanel(false);

        if (gameplayUI != null)
            gameplayUI.SetActive(false);

        SetFocus(mainMenuFirstButton);
    }

    
    private void HandleGameStarted()
    {
        if (_isGamePlaying) return;

        _isGamePlaying = true;
        Time.timeScale = 1f;

        mainMenuPanel.TogglePanel(false);
        pauseMenuPanel.TogglePanel(false);

        if (gameplayUI != null)
            gameplayUI.SetActive(true);

        if (daysHandle != null)
            daysHandle.ResetAndStartGame();
        else
            Debug.LogWarning("UIManager: DaysHandle reference is missing in the Inspector!");
    }

    private void HandleContinueGame()
    {
        _isGamePlaying = true;
        Time.timeScale = 1f;

        mainMenuPanel.TogglePanel(false);
        pauseMenuPanel.TogglePanel(false);

        if (gameplayUI != null)
            gameplayUI.SetActive(true);
    }

    private void HandleGamePaused()
    {
        Time.timeScale = 0f;
        pauseMenuPanel.TogglePanel(true);
        SetFocus(pauseMenuFirstButton);
    }

    private void HandleGameResumed()
    {
        Time.timeScale = 1f;
        pauseMenuPanel.TogglePanel(false);
    }

    private void SetFocus(GameObject buttonToSelect)
    {
        if (EventSystem.current != null && buttonToSelect != null)
        {
            EventSystem.current.SetSelectedGameObject(buttonToSelect);
        }
    }
}