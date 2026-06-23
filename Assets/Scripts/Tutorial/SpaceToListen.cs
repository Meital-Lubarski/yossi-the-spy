using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Tutorial
{
    public class SpaceToListen : MonoBehaviour
    {
        [Header("Settings")]
        [Tooltip("Time in seconds the player must press the movement keys continuously before the action triggers.")]
        [SerializeField] private float delayBeforeAction = 2f;

        [SerializeField] private GameObject spacePanel;

        private InputSystem_Actions _inputActions;
        private Coroutine _actionCoroutine;

        private void Awake()
        {
            _inputActions = new InputSystem_Actions();
        }

        private void OnEnable()
        {
            _inputActions.Enable();
            _inputActions.Character.Listen.performed += OnListenPerformed;
            _inputActions.Character.Listen.canceled += OnListenCanceled;

            TutorialEventManager.OnSpaceRecognition += StartDetectingListening;
        }

        private void OnDisable()
        {
            TutorialEventManager.OnSpaceRecognition -= StartDetectingListening;
            
            _inputActions.Character.Listen.performed -= OnListenPerformed;
            _inputActions.Character.Listen.canceled -= OnListenCanceled;
            _inputActions.Disable();
        }

        private void StartDetectingListening()
        {
            spacePanel.SetActive(true);
        }
        private void OnListenPerformed(InputAction.CallbackContext context)
        {
            _actionCoroutine = StartCoroutine(WaitAndPerformAction());
        }

        private void OnListenCanceled(InputAction.CallbackContext context)
        {
            if (_actionCoroutine != null)
            {
                StopCoroutine(_actionCoroutine);
                _actionCoroutine = null;
            }
        }

        private IEnumerator WaitAndPerformAction()
        {
            yield return new WaitForSeconds(delayBeforeAction);
            
            spacePanel.SetActive(false);
            
            TutorialEventManager.OnBarRecognition?.Invoke();
        }
    }
}
