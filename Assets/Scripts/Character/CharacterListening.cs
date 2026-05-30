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

        private void Awake()
        {
            _inputActions = new InputSystem_Actions();
        }
        private void OnEnable()
        {
            _inputActions.Enable();
        
            _inputActions.Character.Listen.started += OnListenStarted;
            _inputActions.Character.Listen.canceled += OnListenCanceled;
        }
        private void OnDisable()
        {
            _inputActions.Character.Listen.started -= OnListenStarted;
            _inputActions.Character.Listen.canceled -= OnListenCanceled;
        
            _inputActions.Disable();
        }
        private void OnListenStarted(InputAction.CallbackContext context)
        {
            EventManager.OnListenStateChanged?.Invoke(true);
        }

        private void OnListenCanceled(InputAction.CallbackContext context)
        {
            EventManager.OnListenStateChanged?.Invoke(false);
        }
    }
}
