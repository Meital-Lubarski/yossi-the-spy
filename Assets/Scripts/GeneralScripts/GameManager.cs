using GeneralScripts;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private CharacterTimeManagement timeManagement;
    [SerializeField] private DayConfig firstDayConfig;

    private int cluesCollected = 0;
    private int currentDay = 1;

    private void Start()
    {
        StartNewDay();
    }

    private void OnEnable()
    {
        EventManager.OnListenComplete += HandleClueCollected;
        EventManager.OnCleanerCaught += HandleCaught;
        EventManager.OnDayFailed += HandleDayFailed;
    }

    private void OnDisable()
    {
        EventManager.OnListenComplete -= HandleClueCollected;
        EventManager.OnCleanerCaught -= HandleCaught;
        EventManager.OnDayFailed -= HandleDayFailed;
    }

    private void StartNewDay()
    {
        Debug.Log("Day " + currentDay + " started");
        timeManagement.StartDay(firstDayConfig);
    }

    private void HandleClueCollected()
    {
        cluesCollected++;
        Debug.Log("Clue collected! Total clues: " + cluesCollected);

        currentDay++;

        if (cluesCollected >= 5)
        {
            Debug.Log("All clues collected! Player can solve the puzzle.");
            return;
        }

        StartNewDay();
    }

    private void HandleCaught()
    {
        Debug.Log("Yossi got caught! Moving to next cleaning day.");
        currentDay++;
        StartNewDay();
    }

    private void HandleDayFailed()
    {
        Debug.Log("Day ended without clue.");
        currentDay++;
        StartNewDay();
    }
}