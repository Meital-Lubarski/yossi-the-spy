using DayManagement;
using GeneralScripts;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace UI
{
    public class GameOpenerPanel : MonoBehaviour
    {
        [SerializeField] private string sceneToMove;
        [SerializeField] private string tutorialScene;
        [SerializeField] private GameObject TutorialPanel;
        
        public void StartGame()
        {
            //the two lines below are not best practice - should add reset game event and invoke it like this:
            //EventManager.ResetGame?.Invoke();
            BoardAnswerManager.ResetBoard();
            DayState.ResetState();
            SceneManager.LoadScene(sceneToMove);
        }
        
        public void ShowTutorial()
        {
            StopCurrentMusic();
            SceneManager.LoadScene(tutorialScene);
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
            Application.Quit();

#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
        }
    }
}