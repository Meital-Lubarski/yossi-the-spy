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

        [Header("Board")]
        [SerializeField] private GameObject boardPanel;

        private bool waitingForInitialKeyRelease = true;
        private bool canExitTutorial = false;

        private void Awake()
        {
            if (exitIndicatorPanel != null)
                exitIndicatorPanel.SetActive(false);

            if (skipPanel != null)
                skipPanel.SetActive(true);
        }

        private void OnEnable()
        {
            waitingForInitialKeyRelease = true;
            canExitTutorial = false;

            exitInputAction.performed += ExitTutorial;
            exitInputAction.Enable();

            TutorialEventManager.OnPressToBoard += OpenExitPanel;
        }

        private void OnDisable()
        {
            exitInputAction.performed -= ExitTutorial;
            exitInputAction.Disable();

            TutorialEventManager.OnPressToBoard -= OpenExitPanel;
        }

        private void Update()
        {
            if (!waitingForInitialKeyRelease)
                return;

            
            if (!exitInputAction.IsPressed())
            {
                waitingForInitialKeyRelease = false;
                canExitTutorial = true;

                Debug.Log("TutorialPanelExit: Exit is now enabled after key release.");
            }
        }

        private void OpenExitPanel()
        {
            if (skipPanel != null)
                skipPanel.SetActive(false);

            if (exitIndicatorPanel != null)
                exitIndicatorPanel.SetActive(true);
        }

        private void ExitTutorial(InputAction.CallbackContext callbackContext)
        {
            
            if (!canExitTutorial)
                return;

            if (boardPanel != null && boardPanel.activeInHierarchy)
                return;

            Time.timeScale = 1f;
            SceneManager.LoadScene(mainMenuSceneName);
        }
    }
}