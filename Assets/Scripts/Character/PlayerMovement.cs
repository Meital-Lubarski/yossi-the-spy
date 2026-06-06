using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;

    private InputSystem_Actions _inputActions;
    private Vector2 _moveInput;
    private Rigidbody2D _rb;
    private SpriteRenderer _spriteRenderer;

    private void Awake()
    {
        _inputActions = new InputSystem_Actions();
        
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
        // Smooth physics movement on X and Y axes
        _rb.linearVelocity = _moveInput * moveSpeed;
    }

    private void OnMove(InputAction.CallbackContext context)
    {
        _moveInput = context.ReadValue<Vector2>();
    }

    private void OnMoveCanceled(InputAction.CallbackContext context)
    {
        _moveInput = Vector2.zero;
    }

    // PUBLIC HELPERS: Allows RoomTransitionManager to safely control the player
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