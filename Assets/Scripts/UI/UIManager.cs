using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems; // Required for keyboard UI navigation focus
using GeneralScripts;

public class UIManager : MonoBehaviour
{
    [Header("UI Panels Scripts")]
    [SerializeField] private MainMenuPanel mainMenuPanel;
    [SerializeField] private PauseMenuPanel pauseMenuPanel;
    [SerializeField] private GameOverPanel winPanel;
    [SerializeField] private GameOverPanel losePanel;

    [Header("Gameplay UI Reference")]
    [Tooltip("Drag your Slider / Gameplay UI here to hide it during Main Menu")]
    [SerializeField] private GameObject gameplayUI;

    [Header("Game Loop Reference")]
    [Tooltip("Drag your GameManager object (with DaysHandle script) here")]
    [SerializeField] private DaysHandle daysHandle;

    [Header("Keyboard Navigation First Selected Buttons")]
    [SerializeField] private GameObject mainMenuFirstButton;
    [SerializeField] private GameObject pauseMenuFirstButton;
    [SerializeField] private GameObject winMenuFirstButton;
    [SerializeField] private GameObject loseMenuFirstButton;

    private bool _isGamePlaying = false;

    private void OnEnable()
    {
        EventManager.OnGameStarted += HandleGameStarted;
        EventManager.OnGamePaused += HandleGamePaused;
        EventManager.OnGameResumed += HandleGameResumed;
        EventManager.OnGameWon += HandleGameWon;
        EventManager.OnGameOver += HandleGameOver;
        EventManager.OnReturnToMainMenu += HandleReturnToMainMenu;
    }

    private void OnDisable()
    {
        EventManager.OnGameStarted -= HandleGameStarted;
        EventManager.OnGamePaused -= HandleGamePaused;
        EventManager.OnGameResumed -= HandleGameResumed;
        EventManager.OnGameWon -= HandleGameWon;
        EventManager.OnGameOver -= HandleGameOver;
        EventManager.OnReturnToMainMenu -= HandleReturnToMainMenu;
    }

    private void Start()
    {
        HandleReturnToMainMenu();
    }

    private void Update()
    {
        if (!_isGamePlaying) return;

        if (Keyboard.current != null && (Keyboard.current.escapeKey.wasPressedThisFrame || Keyboard.current.pKey.wasPressedThisFrame))
        {
            if (Time.timeScale == 0f)
                EventManager.OnGameResumed?.Invoke();
            else
                EventManager.OnGamePaused?.Invoke();
        }
    }

    private void HandleReturnToMainMenu()
    {
        _isGamePlaying = false;
        Time.timeScale = 0f; 

        mainMenuPanel.TogglePanel(true);
        pauseMenuPanel.TogglePanel(false);
        winPanel.TogglePanel(false);
        losePanel.TogglePanel(false);

        if (gameplayUI != null) gameplayUI.SetActive(false);

        SetFocus(mainMenuFirstButton);
    }

    private void HandleGameStarted()
    {
        _isGamePlaying = true;
        Time.timeScale = 1f; 

        mainMenuPanel.TogglePanel(false);
        if (gameplayUI != null) gameplayUI.SetActive(true);

        if (daysHandle != null)
        {
            daysHandle.ResetAndStartGame();
        }
        else
        {
            Debug.LogWarning("UIManager: DaysHandle reference is missing in the Inspector!");
        }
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

    private void HandleGameWon()
    {
        _isGamePlaying = false;
        Time.timeScale = 0f;
        winPanel.TogglePanel(true);

        SetFocus(winMenuFirstButton);
    }

    private void HandleGameOver()
    {
        _isGamePlaying = false;
        Time.timeScale = 0f;
        losePanel.TogglePanel(true);

        SetFocus(loseMenuFirstButton);
    }

    private void SetFocus(GameObject buttonToSelect)
    {
        if (EventSystem.current != null && buttonToSelect != null)
        {
            EventSystem.current.SetSelectedGameObject(buttonToSelect);
        }
    }
}