using GeneralScripts;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Character
{
    public class CharacterListening : MonoBehaviour
    {
        //Managing listening to the input of the player
        private InputSystem_Actions _inputActions;
        
        private bool _isInListenZone = false;
        private bool _isHoldingListenButton = false;

        private void Awake()
        {
            _inputActions = new InputSystem_Actions();
        }
        private void OnEnable()
        {
            _inputActions.Enable();
        
            _inputActions.Character.Listen.started += OnListenStarted;
            _inputActions.Character.Listen.canceled += OnListenCanceled;
            EventManager.OnListenZoneTriggered += HandleZoneChanged;
        }
        private void OnDisable()
        {
            _inputActions.Character.Listen.started -= OnListenStarted;
            _inputActions.Character.Listen.canceled -= OnListenCanceled;
            EventManager.OnListenZoneTriggered -= HandleZoneChanged;
        
            _inputActions.Disable();
        }
        
        private void HandleZoneChanged(bool inZone)
        {
            _isInListenZone = inZone;

            // If the player walks out of the zone while holding the button, cancel the listening state
            if (!_isInListenZone && _isHoldingListenButton)
            {
                EventManager.OnListenStateChanged?.Invoke(false);
            }
            // If we want them to automatically start listening if they walk into the zone 
            // while already holding the button
            //Remove the three line below if it's not necessary
            else if (_isInListenZone && _isHoldingListenButton)
            {
                EventManager.OnListenStateChanged?.Invoke(true);
            }
        }
        private void OnListenStarted(InputAction.CallbackContext context)
        {
            _isHoldingListenButton = true;
            // Only broadcast that we are listening if we are in the zone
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
