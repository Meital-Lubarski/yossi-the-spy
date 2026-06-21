using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace UI
{
    public class MainMenuPanel : MonoBehaviour
    {
        public event Action OnPlayClicked;

        [SerializeField] private GameObject panelObject;
        [SerializeField] private InputAction gameStartButton;

        private bool _canPress = false;
        private bool _isPanelActive = false;

        private void OnDisable()
        {
            gameStartButton.performed -= StartGame;
            gameStartButton.Disable();
        }

        public void TogglePanel(bool active)
        {
            _isPanelActive = active;

            if (panelObject != null)
                panelObject.SetActive(active);

            if (active)
            {
                gameStartButton.Enable();
                gameStartButton.performed -= StartGame;
                gameStartButton.performed += StartGame;

                _canPress = false;
                StartCoroutine(EnableInputAfterDelay());
            }
            else
            {
                _canPress = false;
                gameStartButton.performed -= StartGame;
                gameStartButton.Disable();
            }
        }

        private IEnumerator EnableInputAfterDelay()
        {
            yield return new WaitForSecondsRealtime(0.25f);
            _canPress = true;
        }

        private void StartGame(InputAction.CallbackContext callbackContext)
        {
            if (!_isPanelActive) return;
            if (!_canPress) return;

            OnPlayClicked?.Invoke();
        }
    }
}