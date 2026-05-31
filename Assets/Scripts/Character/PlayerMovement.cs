using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    
    [Header("Smooth Depth Settings")]
    [SerializeField] private float scaleSpeed = 1.5f; // Higher values mean faster scale adjustment
    [SerializeField] private float minScale = 0.5f;    // Smallest size multiplier
    [SerializeField] private float maxScale = 1.5f;    // Largest size multiplier

    private InputSystem_Actions _inputActions;
    private Vector2 _moveInput;
    private Vector3 _initialScale;
    private float _currentScaleModifier = 1f;

    private void Awake()
    {
        _inputActions = new InputSystem_Actions();
        _initialScale = transform.localScale;
    }

    private void OnEnable()
    {
        _inputActions.Enable();
        _inputActions.Player.Move.performed += OnMove;
        _inputActions.Player.Move.canceled += OnMoveCanceled;
    }

    private void OnDisable()
    {
        _inputActions.Player.Move.performed -= OnMove;
        _inputActions.Player.Move.canceled -= OnMoveCanceled;
        _inputActions.Disable();
    }

    private void Update()
    {
        // 1. Calculate standard 2D movement
        Vector3 movement = new Vector3(_moveInput.x, _moveInput.y, 0f);
        transform.position += movement * moveSpeed * Time.deltaTime;

        // 2. Smooth Scale Calculation
        // Determine the target scale modifier based on vertical input
        float targetScaleModifier = _currentScaleModifier;
        if (_moveInput.y > 0)
        {
            targetScaleModifier = minScale; // Moving up towards depth (smaller)
        }
        else if (_moveInput.y < 0)
        {
            targetScaleModifier = maxScale; // Moving down towards camera (larger)
        }

        // Smoothly transition the current scale modifier towards the target value
        _currentScaleModifier = Mathf.MoveTowards(
            _currentScaleModifier, 
            targetScaleModifier, 
            scaleSpeed * Time.deltaTime
        );

        // Apply the smoothed scale to the character
        transform.localScale = _initialScale * _currentScaleModifier;

        // 3. Sorting Depth (Z-axis sorting based on Y position)
        Vector3 currentPosition = transform.position;
        currentPosition.z = currentPosition.y; 
        transform.position = currentPosition;
    }

    private void OnMove(InputAction.CallbackContext context)
    {
        _moveInput = context.ReadValue<Vector2>();
    }

    private void OnMoveCanceled(InputAction.CallbackContext context)
    {
        _moveInput = Vector2.zero;
    }
}