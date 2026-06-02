using GeneralScripts;
using UnityEngine;

namespace Enemy
{
    public class ListenZone : MonoBehaviour
    {
        [Header("Settings")]
        [Tooltip("The tag of the player object to detect.")]
        [SerializeField] private string playerTag = "Player";

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag(playerTag))
            {
                EventManager.OnListenZoneTriggered?.Invoke(true);
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.CompareTag(playerTag))
            {
                EventManager.OnListenZoneTriggered?.Invoke(false);
            }
        }
    }
}
