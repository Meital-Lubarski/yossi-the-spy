using System.Collections;
using Character;
using DayManagement;
using GeneralScripts;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace UI.Board
{
    public class BoardOverlayController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private GameObject boardPanel;
        [SerializeField] private GameObject gameplayUI;
        [SerializeField] private CharacterListening characterListening;

        [Header("Input")]
        [SerializeField] private InputAction toggleBoardAction;

        [Header("Keyboard Navigation")]
        [SerializeField] private GameObject firstSelected;

        private bool _isBoardOpen = false;
        private bool _canPress = false;
        private bool _isGamePlaying = false;
        private bool _boardDisabled = false;

        public bool IsBoardOpen => _isBoardOpen;

        private void OnEnable()
        {
            toggleBoardAction.Enable();
            toggleBoardAction.performed += OnToggleBoard;

            EventManager.OnGameStarted += HandleGameStarted;
            EventManager.OnGameOver += DisableBoard;
            //EventManager.OnAllCluesCollected += DisableBoard;

            _canPress = false;
            StartCoroutine(EnableInputAfterDelay());
        }

        private void OnDisable()
        {
            toggleBoardAction.performed -= OnToggleBoard;
            toggleBoardAction.Disable();

            EventManager.OnGameStarted -= HandleGameStarted;
            EventManager.OnGameOver -= DisableBoard;
            //EventManager.OnAllCluesCollected -= DisableBoard;
        }

        private void Start()
        {
            if (boardPanel != null)
                boardPanel.SetActive(false);

            _isBoardOpen = false;
        }

        private void HandleGameStarted(DayConfig config)
        {
            _isGamePlaying = true;
            _boardDisabled = false;
        }

        private void OnToggleBoard(InputAction.CallbackContext context)
        {
            Debug.Log("The board is pressed!!!");
            if (!_canPress) return;
            if (!_isGamePlaying) return;
            if (_boardDisabled) return;

            if (_isBoardOpen)
                CloseBoard();
            else
                OpenBoard();
        }

        private void OpenBoard()
        {
            if (Time.timeScale == 0f) return;

            if (boardPanel != null)
                boardPanel.SetActive(true);

            if (gameplayUI != null)
                gameplayUI.SetActive(false);

            if (characterListening != null)
                characterListening.enabled = false;

            Time.timeScale = 0f;
            _isBoardOpen = true;

            if (EventSystem.current != null && firstSelected != null)
                EventSystem.current.SetSelectedGameObject(firstSelected);

            _canPress = false;
            StartCoroutine(EnableInputAfterDelay());

            EventManager.OnBoardOpened?.Invoke();
        }

        private void CloseBoard()
        {
            if (boardPanel != null)
                boardPanel.SetActive(false);

            if (gameplayUI != null)
                gameplayUI.SetActive(true);

            if (characterListening != null)
                characterListening.enabled = true;

            Time.timeScale = 1f;
            _isBoardOpen = false;

            _canPress = false;
            StartCoroutine(EnableInputAfterDelay());

            EventManager.OnBoardClosed?.Invoke();
        }

        private void DisableBoard()
        {
            _boardDisabled = true;

            if (_isBoardOpen)
                CloseBoard();
        }

        private IEnumerator EnableInputAfterDelay()
        {
            yield return new WaitForSecondsRealtime(0.25f);
            _canPress = true;
        }
    }
}
