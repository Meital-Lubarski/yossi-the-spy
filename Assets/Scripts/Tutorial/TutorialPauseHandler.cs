using System;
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
        private bool _allowPause; 

        private void Start()
        {
            pauseMenu.SetActive(false);
            _allowPause = false;
        }

        private void OnEnable()
        {
            EventManager.OnGamePaused += PauseGame;
            EventManager.OnGameResumed += ResumeGame;
            TutorialEventManager.OnPauseButtonIndicator += AllowPause;
            mainMenuButton.onClick.AddListener(HandleReturnToMainMenu);
        }

        private void OnDisable()
        {
            EventManager.OnGamePaused -= PauseGame;
            EventManager.OnGameResumed -= ResumeGame;
            TutorialEventManager.OnPauseButtonIndicator -= AllowPause;
            mainMenuButton.onClick.RemoveListener(HandleReturnToMainMenu);
        }

        private void AllowPause()
        {
            _allowPause = true;
        }

        private void PauseGame()
        {
            EventSystem.current.SetSelectedGameObject(resumeButton.gameObject);
            if (_allowPause)
            {
                Time.timeScale = 0f;
                pauseMenu.SetActive(true);
            }
        }

        private void ResumeGame()
        {
            Time.timeScale = 1f;
            pauseMenu.SetActive(false);
        }
        
        private void HandleReturnToMainMenu()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(mainMenuSceneName);
        }
    }
}
