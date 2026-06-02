using UnityEngine;
using GeneralScripts;

public class UIManager : MonoBehaviour
{
    [Header("UI Panels Scripts")]
    [SerializeField] private MainMenuPanel mainMenuPanel;
    [SerializeField] private PauseMenuPanel pauseMenuPanel;
    [SerializeField] private GameOverPanel winPanel;
    [SerializeField] private GameOverPanel losePanel;

    [Header("Game Content References")]
    [Tooltip("The parent GameObject containing the actual game world (player, rooms, enemies)")]
    [SerializeField] private GameObject gameContent;
    
    [Tooltip("The parent GameObject containing the core gameplay UI (progress bars, day counters)")]
    [SerializeField] private GameObject gameplayUI;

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
        // Automatically open the main menu when the game launches
        HandleReturnToMainMenu();
    }

    private void Update()
    {
        // Toggle pause menu when pressing Escape or P, only if a game session is currently active
        if (_isGamePlaying && (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P)))
        {
            if (Time.timeScale == 0f)
            {
                EventManager.OnGameResumed?.Invoke();
            }
            else
            {
                EventManager.OnGamePaused?.Invoke();
            }
        }
    }

    private void HandleReturnToMainMenu()
    {
        _isGamePlaying = false;
        Time.timeScale = 0f; // Freeze game time and physics in the background

        // Show main menu and hide all other screen panels
        mainMenuPanel.TogglePanel(true);
        pauseMenuPanel.TogglePanel(false);
        winPanel.TogglePanel(false);
        losePanel.TogglePanel(false);

        // Deactivate the game world and gameplay UI elements
        gameContent.SetActive(false);
        gameplayUI.SetActive(false);
    }

    private void HandleGameStarted()
    {
        _isGamePlaying = true;
        Time.timeScale = 1f; // Resume normal game time passage

        // Hide main menu, activate game world and gameplay UI
        mainMenuPanel.TogglePanel(false);
        gameContent.SetActive(true);
        gameplayUI.SetActive(true);
    }

    private void HandleGamePaused()
    {
        Time.timeScale = 0f; // Freeze game actions while paused
        pauseMenuPanel.TogglePanel(true);
    }

    private void HandleGameResumed()
    {
        Time.timeScale = 1f; // Resume game actions
        pauseMenuPanel.TogglePanel(false);
    }

    private void HandleGameWon()
    {
        _isGamePlaying = false;
        Time.timeScale = 0f; // Freeze gameplay on victory
        winPanel.TogglePanel(true);
    }

    private void HandleGameOver()
    {
        _isGamePlaying = false;
        Time.timeScale = 0f; // Freeze gameplay on defeat
        losePanel.TogglePanel(true);
    }
}