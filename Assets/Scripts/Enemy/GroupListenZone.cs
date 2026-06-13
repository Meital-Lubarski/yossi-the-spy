using GeneralScripts;
using UnityEngine;

namespace Enemy
{
    public class GroupListenZone : MonoBehaviour
    {
        [SerializeField] private string playerTag = "Player";
        [SerializeField] private ListeningGroup ownerGroup;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag(playerTag))
            {
                EventManager.OnGroupZoneTriggered?.Invoke(ownerGroup, true);
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.CompareTag(playerTag))
            {
                EventManager.OnGroupZoneTriggered?.Invoke(ownerGroup, false);
            }
        }
    }
}
