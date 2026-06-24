using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace Tutorial
{
    public class TutorialPanelExit : MonoBehaviour
    {
        [SerializeField] private GameObject exitIndicatorPanel;
        [SerializeField] private GameObject skipPanel;

        [SerializeField] private InputAction exitInputAction;
        
        [SerializeField] private string mainMenuSceneName = "MainMenuScene";

        private void Awake()
        {
            //exitIndicatorPanel.SetActive(false);
            skipPanel.SetActive(true);
        }

        private void OnEnable()
        {
            exitInputAction.Enable();
            exitInputAction.performed += ExitTutorial;

            TutorialEventManager.OnPressToBoard += OpenExitPanel;
        }

        private void OnDisable()
        {
            exitInputAction.performed -= ExitTutorial;
            exitInputAction.Disable();

            TutorialEventManager.OnTutorialEnd -= OpenExitPanel;
        }

        private void OpenExitPanel()
        {
            //skipPanel.SetActive(false);
            //exitIndicatorPanel.SetActive(true);
        }

        private void ExitTutorial(InputAction.CallbackContext callbackContext)
        {
            SceneManager.LoadScene(mainMenuSceneName);
        }
    }
}