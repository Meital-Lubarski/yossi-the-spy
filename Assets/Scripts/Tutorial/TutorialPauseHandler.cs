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
        [SerializeField] GameObject pauseMenu;
        [SerializeField] Button resumeButton;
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
        }

        private void OnDisable()
        {
            EventManager.OnGamePaused -= PauseGame;
            EventManager.OnGameResumed -= ResumeGame;
            TutorialEventManager.OnPauseButtonIndicator -= AllowPause;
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
    }
}
