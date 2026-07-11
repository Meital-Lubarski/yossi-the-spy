using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace Tutorial
{
    public class TutorialBoardController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private GameObject boardPanel;
        [SerializeField] private GameObject openBoardIndicatorPanel;
        [SerializeField] private GameObject exitBoardIndicatorPanel;
        [SerializeField] private GameObject gameplayUI;

        [Header("Input")]
        [SerializeField] private InputAction toggleBoardAction;

        [Header("Keyboard Navigation")]
        [SerializeField] private GameObject firstSelected;

        private bool _canOpen;
        private bool _isBoardOpen;
        private bool _hasFiredToggleHint;

        private void OnEnable()
        {
            toggleBoardAction.Enable();
            toggleBoardAction.performed += OnToggleBoard;

            TutorialEventManager.OnPressToBoard += EnableBoardAccess;
        }

        private void OnDisable()
        {
            toggleBoardAction.performed -= OnToggleBoard;
            toggleBoardAction.Disable();

            TutorialEventManager.OnPressToBoard -= EnableBoardAccess;
        }

        private void Start()
        {
            if (boardPanel != null)
                boardPanel.SetActive(false);

            if (exitBoardIndicatorPanel != null)
                exitBoardIndicatorPanel.SetActive(false);

            _isBoardOpen = false;
        }

        // The tutorial reached the "press X" step -> allow opening the board.
        private void EnableBoardAccess()
        {
            _canOpen = true;
        }

        private void OnToggleBoard(InputAction.CallbackContext context)
        {
            if (_isBoardOpen)
            {
                CloseBoard();
            }
            else
            {
                // Block opening before we reach the board step, and after we
                // close it once, so the tutorial flow can't be re-triggered.
                if (!_canOpen) return;
                OpenBoard();
            }
        }

        private void OpenBoard()
        {
            if (boardPanel != null)
                boardPanel.SetActive(true);

            if (openBoardIndicatorPanel != null)
                openBoardIndicatorPanel.SetActive(false);

            if (exitBoardIndicatorPanel != null)
                exitBoardIndicatorPanel.SetActive(true);

            if (gameplayUI != null)
                gameplayUI.SetActive(false);

            Time.timeScale = 0f;
            _isBoardOpen = true;

            TutorialEventManager.OnBoardOpened?.Invoke();

            if (EventSystem.current != null && firstSelected != null)
                EventSystem.current.SetSelectedGameObject(firstSelected);

            if (!_hasFiredToggleHint)
            {
                _hasFiredToggleHint = true;
                TutorialEventManager.ToggleOptionsInBar?.Invoke();
            }
        }

        private void CloseBoard()
        {
            if (boardPanel != null)
                boardPanel.SetActive(false);

            if (exitBoardIndicatorPanel != null)
                exitBoardIndicatorPanel.SetActive(false);

            if (gameplayUI != null)
                gameplayUI.SetActive(true);

            Time.timeScale = 1f;
            _isBoardOpen = false;

            // Lock the board for the rest of the tutorial.
            _canOpen = false;

            TutorialEventManager.OnPauseButtonIndicator?.Invoke();
        }
    }
}
