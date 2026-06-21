using DayManagement;
using GeneralScripts;
using UnityEngine;

namespace Character
{
    public class RoomTransitionManager : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private PlayerMovement playerMovement;
        [SerializeField] private Transform leftDoorSpawnPoint;
        [SerializeField] private Transform rightDoorSpawnPoint;
        [SerializeField] private string leftDoorTag;
        [SerializeField] private string rightDoorTag;
    
        private void OnEnable()
        {
            //TODO: Remove this and only keep when losing 
            EventManager.OnGameStarted += HandleNewDayStarted;
        }

        private void OnDisable()
        {
            EventManager.OnGameStarted -= HandleNewDayStarted;
        }

        private void HandleNewDayStarted(DayConfig config)
        {
            if (playerMovement != null && leftDoorSpawnPoint != null)
            {
                EventManager.OnTeleport?.Invoke(leftDoorSpawnPoint);
            }
        }
    
        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag(leftDoorTag))
            {
                EventManager.OnTeleport?.Invoke(rightDoorSpawnPoint);
            }
            if (collision.CompareTag(rightDoorTag))
            {
                EventManager.OnTeleport?.Invoke(leftDoorSpawnPoint);
            }
        }
    }
}