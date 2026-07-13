using GeneralScripts;
using UnityEngine;

namespace Enemy
{
    public class CopAlienStrike : MonoBehaviour
    {
        [SerializeField] private string playerTag = "Player";
        [SerializeField] private float timeToStrike = 1f;

        private float _contactTimer;
        private bool _playerInside;

        private void OnTriggerEnter2D(Collider2D other)
        {
            Debug.Log("Collide " + other.tag);
            if (other.CompareTag(playerTag))
            {
                _playerInside = true;
                _contactTimer = 0f;
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.CompareTag(playerTag))
            {
                _playerInside = false;
                _contactTimer = 0f;
            }
        }

        private void Update()
        {
            if (!_playerInside) return;

            // During the post-respawn grace window, keep resetting the timer so the
            // player must spend a full timeToStrike in contact again once it ends.
            if (Character.CharacterSpawner.IsInvulnerable)
            {
                _contactTimer = 0f;
                return;
            }

            _contactTimer += Time.deltaTime;

            if (_contactTimer >= timeToStrike)
            {
                _playerInside = false;
                _contactTimer = 0f;
                EventManager.OnCleanerCaught?.Invoke();
            }
        }
    }
}
