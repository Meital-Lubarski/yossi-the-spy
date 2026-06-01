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
        // 1. Smooth Scale Calculation
        float targetScaleModifier = _currentScaleModifier;
        if (_moveInput.y > 0) targetScaleModifier = minScale; 
        else if (_moveInput.y < 0) targetScaleModifier = maxScale; 

        _currentScaleModifier = Mathf.MoveTowards(_currentScaleModifier, targetScaleModifier, scaleSpeed * Time.deltaTime);
        transform.localScale = _initialScale * _currentScaleModifier;

        // 2. Sorting Depth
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

    // PUBLIC HELPERS: Anyone can now tell the player to teleport or vanish safely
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