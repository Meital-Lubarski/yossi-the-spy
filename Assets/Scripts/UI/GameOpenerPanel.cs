using DayManagement;
using GeneralScripts;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace UI
{
    public class GameOpenerPanel : MonoBehaviour
    {
        [SerializeField] private string sceneToMove;
        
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
            //TODO: Might add a tutorial panel to show up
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
