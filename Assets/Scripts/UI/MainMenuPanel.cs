using GeneralScripts;
using UnityEngine;
using UnityEngine.InputSystem;

namespace UI
{
    public class MainMenuPanel : MonoBehaviour
    {
        [SerializeField] private GameObject panelObject;
        [SerializeField] private InputAction gameStartButton;

        private void OnEnable()
        {
            gameStartButton.Enable();
            gameStartButton.performed += StartGame;
        }

        private void OnDisable()
        {
            gameStartButton.performed -= StartGame;
            gameStartButton.Disable();
        }

        public void TogglePanel(bool active)
        {
            panelObject.SetActive(active);
        }

        private void StartGame(InputAction.CallbackContext callbackContext)
        {
            EventManager.OnGameStarted?.Invoke();
        }
    }
}