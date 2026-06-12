using GeneralScripts;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace UI
{
    public class PauseButton : MonoBehaviour
    {
        [SerializeField] private Button pauseButton;
        [SerializeField] private InputAction pauseKey;

        private void OnEnable()
        {
            pauseButton.onClick.AddListener(PauseGame);
            pauseKey.Enable();
            pauseKey.performed += PauseGame;
        }

        private void PauseGame(InputAction.CallbackContext obj)
        {
            PauseGame();
        }

        private void OnDisable()
        {
            pauseButton.onClick.RemoveListener(PauseGame);
            pauseKey.performed += PauseGame;
        }

        private void PauseGame()
        {
            EventManager.OnGamePaused?.Invoke();
        }
    }
}