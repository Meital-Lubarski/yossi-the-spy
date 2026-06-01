using UnityEngine;
using GeneralScripts;

public class RoomTransitionManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private Transform leftDoorSpawnPoint;

    private bool _canExitDay = false;

    private void OnEnable()
    {
        // Hook into the central game events
        EventManager.OnDayStarted += HandleNewDayStarted;
        EventManager.OnListenComplete += EnableExit;
        EventManager.OnDayFailed += EnableExit;
    }

    private void OnDisable()
    {
        EventManager.OnDayStarted -= HandleNewDayStarted;
        EventManager.OnListenComplete -= EnableExit;
        EventManager.OnDayFailed -= EnableExit;
    }

    private void HandleNewDayStarted(DayConfig config)
    {
        _canExitDay = false;
        
        if (playerMovement != null && leftDoorSpawnPoint != null)
        {
            playerMovement.TeleportTo(leftDoorSpawnPoint.position);
            playerMovement.SetPlayerState(true); // Make player visible and active
            Debug.Log("Player spawned at left door for the new day.");
        }
    }

    private void EnableExit()
    {
        _canExitDay = true;
        Debug.Log("Day goals processed. Exit door is now unlocked!");
    }

    // Place this script on the Right Door GameObject (with Is Trigger checked)
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (_canExitDay && collision.CompareTag("Player"))
        {
            if (playerMovement != null)
            {
                playerMovement.SetPlayerState(false); // Hide and freeze player
            }

            Debug.Log("Player passed through the right door. Transitioning...");
            
            // This is the perfect place to trigger a UI fade out, 
            // and then call whatever handles starting the next day!
        }
    }
}