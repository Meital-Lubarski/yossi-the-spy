using DayManagement;
using GeneralScripts;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace UI
{
    public class TutorialPanel : MonoBehaviour
    {
        [SerializeField] private InputAction tutorialExitKey;

        private void OnEnable()
        {
            tutorialExitKey.Enable();
            tutorialExitKey.performed += DisableTutorialPanel;
        }

        private void OnDisable()
        {
            tutorialExitKey.performed -= DisableTutorialPanel;
            tutorialExitKey.Disable();
        }

        private void DisableTutorialPanel(InputAction.CallbackContext obj)
        {
            this.gameObject.SetActive(false);
        }
    }
}
