using Character;
using GeneralScripts;
using UnityEngine;

public class DaysHandle : MonoBehaviour
{
    [SerializeField] private DayConfig[] dayConfigs;

    private int _cluesCollected = 0;
    private int _currentDay = 1;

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
        Debug.Log("Day " + _currentDay + " started");
        
        EventManager.OnDayStarted?.Invoke(dayConfigs[_currentDay-1]);
    }

    private void HandleClueCollected()
    {
        _cluesCollected++;
        Debug.Log("Clue collected! Total clues: " + _cluesCollected);

        _currentDay++;

        if (_cluesCollected >= 5)
        {
            Debug.Log("All clues collected! Player can solve the puzzle.");
            return;
        }

        StartNewDay();
    }

    private void HandleCaught()
    {
        Debug.Log("Yossi got caught! Moving to next cleaning day.");
        MoveOnToNextDay();
    }

    private void HandleDayFailed()
    {
        Debug.Log("Day ended without clue."); 
        MoveOnToNextDay();
    }

    private void MoveOnToNextDay()
    {
        _currentDay++;
        if (_currentDay > dayConfigs.Length)
        {
            Debug.Log("You got passed maximum days and lost!"); 
            EventManager.OnPassMaxDays?.Invoke();
            return;
        }
        StartNewDay();
    }
}