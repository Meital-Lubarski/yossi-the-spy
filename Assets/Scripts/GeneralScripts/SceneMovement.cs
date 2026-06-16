using DayManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using System.Collections;

namespace GeneralScripts
{
    public class SceneMovement : MonoBehaviour
    {
        [SerializeField] private string sceneToMove;
        [SerializeField] private InputAction moveToByButton;
        [SerializeField] private bool returningToGame = false;

        private bool _canPress = false; 
        private void OnEnable()
        {
            moveToByButton.Enable();
            moveToByButton.performed += MoveToSceneAction;
            _canPress = false;
            StartCoroutine(EnableInputAfterDelay());
        }

        private void OnDisable()
        {
            moveToByButton.performed -= MoveToSceneAction;
            moveToByButton.Disable();
        }

        private IEnumerator EnableInputAfterDelay()
        {
            yield return new WaitForSecondsRealtime(0.25f);
            _canPress = true;
        }

        private void MoveToSceneAction(InputAction.CallbackContext obj)
        {
            if (!_canPress) return;

            if (returningToGame)
                DayState.isReturningToGame = true;

            Time.timeScale = 1f;
            SceneManager.LoadScene(sceneToMove);
        }
    }
}