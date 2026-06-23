using System.Collections;
using Enemy;
using GeneralScripts;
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
        
        private bool _isInListenZone = false;
        private bool _isTutorialStepActive = false;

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
            EventManager.OnGroupZoneTriggered += HandleGroupZoneChanged;
        }

        private void OnDisable()
        {
            TutorialEventManager.OnSpaceRecognition -= StartDetectingListening;
            EventManager.OnGroupZoneTriggered -= HandleGroupZoneChanged;
            
            _inputActions.Character.Listen.performed -= OnListenPerformed;
            _inputActions.Character.Listen.canceled -= OnListenCanceled;
            _inputActions.Disable();
        }

        private void StartDetectingListening()
        {
            _isTutorialStepActive = true;
            spacePanel.SetActive(true);
        }

        private void HandleGroupZoneChanged(ListeningGroup group, bool entered)
        {
            _isInListenZone = entered;

            if (!entered && _actionCoroutine != null)
            {
                StopCoroutine(_actionCoroutine);
                _actionCoroutine = null;
            }
        }

        private void OnListenPerformed(InputAction.CallbackContext context)
        {
            if (_isTutorialStepActive && _isInListenZone)
            {
                _actionCoroutine = StartCoroutine(WaitAndPerformAction());
            }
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
            _isTutorialStepActive = false;
            
            TutorialEventManager.OnTranscriptRecognition?.Invoke();
        }
    }
}