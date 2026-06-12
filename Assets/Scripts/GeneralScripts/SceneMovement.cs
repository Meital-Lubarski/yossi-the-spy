using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace GeneralScripts
{
    public class SceneMovement : MonoBehaviour
    {
        [SerializeField] private string sceneToMove;
        [SerializeField] private InputAction moveToByButton;
        private void OnEnable()
        {
            moveToByButton.Enable();
            moveToByButton.performed += MoveToSceneAction;
        }

        private void OnDisable()
        {
            moveToByButton.performed -= MoveToSceneAction;
            moveToByButton.Disable();
        }
        private void MoveToSceneAction(InputAction.CallbackContext obj)
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(sceneToMove);
        }

    }
}
