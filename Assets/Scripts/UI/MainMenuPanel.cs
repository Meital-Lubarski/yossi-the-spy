using System.Collections;
using GeneralScripts;
using UnityEngine;
using UnityEngine.InputSystem;

namespace UI
{
    public class MainMenuPanel : MonoBehaviour
    {
        [SerializeField] private GameObject panelObject;
        [SerializeField] private InputAction gameStartButton;

        private bool _canPress = false;

        private void OnEnable()
        {
            gameStartButton.Enable();
            gameStartButton.performed += StartGame;
            _canPress = false;
            StartCoroutine(EnableInputAfterDelay());
        }

        private void OnDisable()
        {
            gameStartButton.performed -= StartGame;
            gameStartButton.Disable();
        }

        private IEnumerator EnableInputAfterDelay()
        {
            yield return new WaitForSecondsRealtime(0.25f);
            _canPress = true;
        }

        public void TogglePanel(bool active)
        {
            panelObject.SetActive(active);
        }

        private void StartGame(InputAction.CallbackContext callbackContext)
        {
            if (!_canPress) return;
            EventManager.OnGameStarted?.Invoke();
        }
    }
}