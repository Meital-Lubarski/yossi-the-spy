using GeneralScripts;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Tutorial
{
    public class TutorialPauseHandler : MonoBehaviour
    {
        [SerializeField] private GameObject pauseMenu;
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button mainMenuButton;
        [SerializeField] private string mainMenuSceneName = "MainMenuScene";

        private bool _isPaused;
        // Timescale that was active before pausing, restored on resume. This keeps the
        // board step (which sets timeScale = 0 on its own) frozen after a resume.
        private float _previousTimeScale = 1f;

        private void Start()
        {
            pauseMenu.SetActive(false);
            _isPaused = false;
        }

        private void OnEnable()
        {
            EventManager.OnGamePaused += PauseGame;
            EventManager.OnGameResumed += ResumeGame;
            mainMenuButton.onClick.AddListener(HandleReturnToMainMenu);
        }

        private void OnDisable()
        {
            EventManager.OnGamePaused -= PauseGame;
            EventManager.OnGameResumed -= ResumeGame;
            mainMenuButton.onClick.RemoveListener(HandleReturnToMainMenu);
        }

        private void LateUpdate()
        {
            // The tutorial's timed steps use WaitForSeconds, which only stop when
            // Time.timeScale == 0. The scene has several pause buttons and other
            // systems also touch Time.timeScale, so re-assert the freeze every frame
            // while paused to guarantee those coroutines cannot advance behind the menu.
            if (_isPaused && Time.timeScale != 0f)
            {
                // If this ever logs, something un-froze the game while paused; the
                // message tells us who to look at. Safe to remove once verified.
                Debug.LogWarning(
                    $"TutorialPauseHandler: timeScale was set to {Time.timeScale} while paused; re-freezing.");
                Time.timeScale = 0f;
            }
        }

        private void PauseGame()
        {
            // The pause button is duplicated in the scene, so OnGamePaused can fire
            // multiple times per press; only the first one should take effect.
            if (_isPaused)
                return;

            _previousTimeScale = Time.timeScale;
            Time.timeScale = 0f;
            _isPaused = true;

            pauseMenu.SetActive(true);

            if (EventSystem.current != null && resumeButton != null)
                EventSystem.current.SetSelectedGameObject(resumeButton.gameObject);
        }

        private void ResumeGame()
        {
            _isPaused = false;
            Time.timeScale = _previousTimeScale;
            pauseMenu.SetActive(false);
        }

        private void HandleReturnToMainMenu()
        {
            _isPaused = false;
            Time.timeScale = 1f;
            SceneManager.LoadScene(mainMenuSceneName);
        }
    }
}
