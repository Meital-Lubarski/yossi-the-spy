using DayManagement;
using GeneralScripts;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace UI
{
    public class GameOpenerPanel : MonoBehaviour
    {
        [Header("Game Scene")]
        [SerializeField] private string sceneToMove;

        [Header("Tutorial Flow")]
        [SerializeField] private string introScene;

        [SerializeField] private GameObject TutorialPanel;
        
        public void StartGame()
        {
            // Reset the board and day state before starting the real game.
            BoardAnswerManager.ResetBoard();
            DayState.ResetState();

            // Keep the existing Start flow exactly as it was.
            SceneManager.LoadScene(sceneToMove);
        }
        
        public void ShowTutorial()
        {
            // Stop menu music before moving into the intro/tutorial flow.
            StopCurrentMusic();

            // Tutorial button now opens the intro scene first.
            SceneManager.LoadScene(introScene);
        }

        private void StopCurrentMusic()
        {
            global::SoundManager soundManager = FindFirstObjectByType<global::SoundManager>();

            if (soundManager == null)
                return;

            AudioSource[] audioSources = soundManager.GetComponentsInChildren<AudioSource>();

            foreach (AudioSource audioSource in audioSources)
            {
                audioSource.Stop();
            }
        }
        
        public void ExitGame()
        {
            // Keep the existing Exit flow exactly as it was.
            Application.Quit();

#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
        }
    }
}