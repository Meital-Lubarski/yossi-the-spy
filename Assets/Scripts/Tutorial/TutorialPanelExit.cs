using System.Collections;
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

        [Header("Auto Return")]
        [SerializeField] private float autoReturnDelay = 4f;

        [Header("Board")]
        [SerializeField] private GameObject boardPanel;

        private bool waitingForInitialKeyRelease = true;
        private bool canExitTutorial = false;
        private bool isReturningToMainMenu = false;
        private Coroutine autoReturnCoroutine;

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
            isReturningToMainMenu = false;

            exitInputAction.performed += ExitTutorial;
            exitInputAction.Enable();

            TutorialEventManager.OnPressToBoard += OpenExitPanel;
        }

        private void OnDisable()
        {
            exitInputAction.performed -= ExitTutorial;
            exitInputAction.Disable();

            TutorialEventManager.OnPressToBoard -= OpenExitPanel;

            if (autoReturnCoroutine != null)
                StopCoroutine(autoReturnCoroutine);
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

            if (autoReturnCoroutine == null)
                autoReturnCoroutine = StartCoroutine(AutoReturnToMainMenu());
        }

        private IEnumerator AutoReturnToMainMenu()
        {
            // מחכה פריים אחד כדי לתת ללוח להיפתח אם הוא נפתח באותו אירוע
            yield return null;

            // אם יש לוח, נחכה שהוא יהיה פתוח ואז שייסגר
            if (boardPanel != null)
            {
                while (!boardPanel.activeInHierarchy)
                    yield return null;

                while (boardPanel.activeInHierarchy)
                    yield return null;
            }

            // אחרי שהלוח נסגר — מחכים כמה שניות
            yield return new WaitForSecondsRealtime(autoReturnDelay);

            ReturnToMainMenu();
        }

        private void ExitTutorial(InputAction.CallbackContext callbackContext)
        {
            if (!canExitTutorial)
                return;

            if (boardPanel != null && boardPanel.activeInHierarchy)
                return;

            if (Time.timeScale == 0f)
                return;

            ReturnToMainMenu();
        }

        private void ReturnToMainMenu()
        {
            if (isReturningToMainMenu)
                return;

            isReturningToMainMenu = true;

            Time.timeScale = 1f;
            SceneManager.LoadScene(mainMenuSceneName);
        }
    }
}