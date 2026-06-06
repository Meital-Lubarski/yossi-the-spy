using UnityEngine;
using GeneralScripts;

public class RoomTransitionManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private Transform leftDoorSpawnPoint;

    private bool _canExitDay = false;
    private bool _hasTransitionedToEndDay = false; // Locks ONLY the final end-of-day sequence

    private void OnEnable()
    {
        EventManager.OnDayStarted += HandleNewDayStarted;
        EventManager.OnListenComplete += EnableExit;
        EventManager.OnDayFailed += EnableExit; // Unlocks the door to let the player leave when time runs out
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
        _hasTransitionedToEndDay = false; // Reset the end-of-day lock for the new day
        
        if (playerMovement != null && leftDoorSpawnPoint != null)
        {
            playerMovement.TeleportTo(leftDoorSpawnPoint.position);
            playerMovement.SetPlayerState(true); 
            Debug.Log("Player safely spawned at left door for the new day.");
        }
    }

    private void EnableExit()
    {
        _canExitDay = true;
    }
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && playerMovement != null)
        {
            // Scenario A: Day is over (Time out or Clue collected) -> Advance to next day safely
            if (_canExitDay)
            {
                if (_hasTransitionedToEndDay) return; // Prevent double-triggering in the same frame
                _hasTransitionedToEndDay = true;

                playerMovement.SetPlayerState(false); // Hide and freeze player
                Debug.Log("Player passed through the unlocked right door. Advancing current day...");
                
                EventManager.OnDayFailed?.Invoke(); 
            }
            // Scenario B: Day is active -> Seamlessly loop the player back to the left door
            else
            {
                if (leftDoorSpawnPoint != null)
                {
                    playerMovement.TeleportTo(leftDoorSpawnPoint.position);
                }
                else
                {
                    Debug.LogError("RoomTransitionManager: Left Door Spawn Point is missing in Inspector!");
                }
            }
        }
    }
}