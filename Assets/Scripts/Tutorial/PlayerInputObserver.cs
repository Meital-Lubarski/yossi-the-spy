using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using Tutorial;

namespace Character
{
    public class PlayerInputObserver : MonoBehaviour
    {
        [Header("Settings")]
        [Tooltip("Time in seconds the player must press the movement keys continuously before the action triggers.")]
        [SerializeField] private float delayBeforeAction = 2f;

        [SerializeField] private GameObject movementPanel;

        private InputSystem_Actions _inputActions;
        private Coroutine _actionCoroutine;

        private void Awake()
        {
            _inputActions = new InputSystem_Actions();
        }

        private void OnEnable()
        {
            _inputActions.Enable();
            _inputActions.Player.Move.performed += OnMovePerformed;
            _inputActions.Player.Move.canceled += OnMoveCanceled;

            TutorialEventManager.OnPlayerMoved += StartDetectingMovement;
        }

        private void OnDisable()
        {
            TutorialEventManager.OnPlayerMoved -= StartDetectingMovement;
            
            _inputActions.Player.Move.performed -= OnMovePerformed;
            _inputActions.Player.Move.canceled -= OnMoveCanceled;
            _inputActions.Disable();
        }

        private void StartDetectingMovement()
        {
            movementPanel.SetActive(true);
        }
        private void OnMovePerformed(InputAction.CallbackContext context)
        {
            Vector2 moveInput = context.ReadValue<Vector2>();

            if (moveInput.sqrMagnitude > 0f && _actionCoroutine == null)
            {
                _actionCoroutine = StartCoroutine(WaitAndPerformAction());
            }
        }

        private void OnMoveCanceled(InputAction.CallbackContext context)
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
            
            movementPanel.SetActive(false);
            
            TutorialEventManager.OnInsertAliens?.Invoke();
        }
    }
}