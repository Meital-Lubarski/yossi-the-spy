/*using UnityEngine;

namespace Tutorial
{
    public class TutorialCopStrike : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private string playerTag = "Player";
        
        [Tooltip("The location the player will be teleported to when caught.")]
        [SerializeField] private Transform respawnPoint;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag(playerTag))
            {
                HandlePlayerCaught(other.transform);
            }
        }

        private void HandlePlayerCaught(Transform playerTransform)
        {
            if (respawnPoint != null)
            {
                playerTransform.position = respawnPoint.position;
            }
            else
            {
                Debug.LogWarning("TutorialCopStrike: Respawn Point is not assigned in the Inspector!");
            }
            TutorialEventManager.OnHeartLost?.Invoke();
        }
    }
}*/