using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    
    [Header("Smooth Depth Settings")]
    [SerializeField] private float scaleSpeed = 1.5f; 
    [SerializeField] private float minScale = 0.5f;    
    [SerializeField] private float maxScale = 1.5f;    

    private InputSystem_Actions _inputActions;
    private Vector2 _moveInput;
    private Vector3 _initialScale;
    private float _currentScaleModifier = 1f;
    
    private Rigidbody2D _rb;
    private SpriteRenderer _spriteRenderer;

    private void Awake()
    {
        _inputActions = new InputSystem_Actions();
        _initialScale = transform.localScale;
        
        _rb = GetComponent<Rigidbody2D>();
        _rb.gravityScale = 0f;
        _rb.freezeRotation = true;
        _spriteRenderer = GetComponent<SpriteRenderer>();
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

    private void FixedUpdate()
    {
        _rb.linearVelocity = _moveInput * moveSpeed;
    }

    private void Update()
    {
        // 1. Smooth Scale Calculation based on ACTUAL physics velocity, not just raw input
        float targetScaleModifier = _currentScaleModifier;
        
        // Use a tiny threshold (0.01f) to prevent minor physics jitter from breaking the scale
        if (_rb.linearVelocity.y > 0.01f) 
        {
            targetScaleModifier = minScale; // Only shrink if successfully moving UP
        }
        else if (_rb.linearVelocity.y < -0.01f) 
        {
            targetScaleModifier = maxScale; // Only grow if successfully moving DOWN
        }

        _currentScaleModifier = Mathf.MoveTowards(
            _currentScaleModifier, 
            targetScaleModifier, 
            scaleSpeed * Time.deltaTime
        );
        
        transform.localScale = _initialScale * _currentScaleModifier;

        // 2. Sorting Depth (Z-axis sorting based on current Y position)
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

    public void TeleportTo(Vector3 targetPosition)
    {
        transform.position = targetPosition;
    }

    public void SetPlayerState(bool isEnabled)
    {
        if (_spriteRenderer != null) _spriteRenderer.enabled = isEnabled;
        if (_rb != null)
        {
            _rb.linearVelocity = Vector2.zero;
            _rb.simulated = isEnabled;
        }
    }
}