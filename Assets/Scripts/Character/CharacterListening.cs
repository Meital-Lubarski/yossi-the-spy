using Enemy;
using GeneralScripts;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Character
{
    public class CharacterListening : MonoBehaviour
    {
        private InputSystem_Actions _inputActions;

        private bool _isInListenZone = false;
        private bool _isHoldingListenButton = false;

        public ListeningGroup CurrentGroup { get; private set; }

        private void Awake()
        {
            _inputActions = new InputSystem_Actions();
        }

        private void OnEnable()
        {
            _inputActions.Enable();

            _inputActions.Character.Listen.started += OnListenStarted;
            _inputActions.Character.Listen.canceled += OnListenCanceled;
            EventManager.OnGroupZoneTriggered += HandleGroupZoneChanged;
        }

        private void OnDisable()
        {
            _inputActions.Character.Listen.started -= OnListenStarted;
            _inputActions.Character.Listen.canceled -= OnListenCanceled;
            EventManager.OnGroupZoneTriggered -= HandleGroupZoneChanged;

            _inputActions.Disable();
        }

        private void HandleGroupZoneChanged(ListeningGroup group, bool entered)
        {
            if (entered)
            {
                CurrentGroup = group;
                _isInListenZone = true;

                if (_isHoldingListenButton)
                {
                    EventManager.OnListenStateChanged?.Invoke(true);
                }
            }
            else
            {
                if (group == CurrentGroup)
                {
                    _isInListenZone = false;

                    if (_isHoldingListenButton)
                    {
                        EventManager.OnListenStateChanged?.Invoke(false);
                    }
                }
            }
        }

        private void OnListenStarted(InputAction.CallbackContext context)
        {
            _isHoldingListenButton = true;

            if (_isInListenZone)
            {
                EventManager.OnListenStateChanged?.Invoke(true);
            }
        }

        private void OnListenCanceled(InputAction.CallbackContext context)
        {
            _isHoldingListenButton = false;
            EventManager.OnListenStateChanged?.Invoke(false);
        }
    }
}
