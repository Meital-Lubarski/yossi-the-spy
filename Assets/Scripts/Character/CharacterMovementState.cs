using GeneralScripts;
using UnityEngine;

namespace Character
{
    public class CharacterMovementState : MonoBehaviour
    {
        private Rigidbody2D _rb;

        private void Awake()
        { 
            _rb = GetComponent<Rigidbody2D>();
        }

        private void OnEnable()
        {
            EventManager.OnTeleport += TeleportTo;
        }

        private void OnDisable()
        {
            EventManager.OnTeleport -= TeleportTo;
        }
    
        private void TeleportTo(Transform targetPosition)
        {
            transform.position = targetPosition.position;
        }


/*
    private void SetPlayerState(bool isEnabled)
    {
        //if (_spriteRenderer != null) _spriteRenderer.enabled = isEnabled;
        if (_rb != null)
        {
            _rb.linearVelocity = Vector2.zero;
            _rb.simulated = isEnabled;
        }
    }*/
    }
}
