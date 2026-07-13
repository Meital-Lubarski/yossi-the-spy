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

        private bool waitingForInitialKeyRelease = true;
        private bool canExitTutorial = false;
        private bool isReturningToMainMenu = false;
        private bool boardWasClosed = false;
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
            boardWasClosed = false;

            exitInputAction.performed += ExitTutorial;
            exitInputAction.Enable();

            TutorialEventManager.OnPressToBoard += OpenExitPanel;
            TutorialEventManager.OnBoardOpened += HideSkipPanel;
            TutorialEventManager.OnPauseButtonIndicator += MarkBoardClosed;
            TutorialEventManager.OnPauseIndicatorShown += ShowSkipPanel;
        }

        private void OnDisable()
        {
            exitInputAction.performed -= ExitTutorial;
            exitInputAction.Disable();

            TutorialEventManager.OnPressToBoard -= OpenExitPanel;
            TutorialEventManager.OnBoardOpened -= HideSkipPanel;
            TutorialEventManager.OnPauseButtonIndicator -= MarkBoardClosed;
            TutorialEventManager.OnPauseIndicatorShown -= ShowSkipPanel;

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
            //if (skipPanel != null)
              //  skipPanel.SetActive(false);

            //if (exitIndicatorPanel != null)
              //  exitIndicatorPanel.SetActive(true);

            if (autoReturnCoroutine == null)
                autoReturnCoroutine = StartCoroutine(AutoReturnToMainMenu());
        }

        // Pressing X to exit the board fires OnPauseButtonIndicator -> the board has closed.
        private void MarkBoardClosed()
        {
            boardWasClosed = true;
        }

        // The board itself opened -> hide the skip panel while the player is inside the board.
        private void HideSkipPanel()
        {
            if (skipPanel != null)
                skipPanel.SetActive(false);
        }

        // The pause indicator becomes visible -> bring the skip panel back alongside it.
        private void ShowSkipPanel()
        {
            if (skipPanel != null)
                skipPanel.SetActive(true);
        }

        private IEnumerator AutoReturnToMainMenu()
        {
            // מחכה פריים אחד כדי לתת ללוח להיפתח אם הוא נפתח באותו אירוע
            yield return null;

            // נחכה שהלוח ייסגר (OnPauseButtonIndicator נורה בסגירת הלוח)
            while (!boardWasClosed)
                yield return null;

            // אחרי שהלוח נסגר — מחכים כמה שניות
            // Scaled wait (not realtime) so a pause freezes this timer too and the
            // tutorial can't auto-return to the main menu while the pause menu is open.
            yield return new WaitForSeconds(autoReturnDelay);

            ReturnToMainMenu();
        }

        private void ExitTutorial(InputAction.CallbackContext callbackContext)
        {
            if (!canExitTutorial)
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