using GeneralScripts;
using UnityEngine;

namespace DayManagement
{
    public class DaysHandle : MonoBehaviour
    {
        public static int CluesNumber { get; private set; }

        [SerializeField] private DayConfig[] dayConfigs;

        private int _cluesCollected = 0;
        private int _currentDay = 1;
    
        private void Start()
        {
            StartNewDay();
        }

        private void OnEnable()
        {
            // Core Game Events
            EventManager.OnListenComplete += HandleClueCollected;
            EventManager.OnCleanerCaught += HandleCaught;
            EventManager.OnDayFailed += HandleDayFailed;
        }

        private void OnDisable()
        {
            // Core Game Events
            EventManager.OnListenComplete -= HandleClueCollected;
            EventManager.OnCleanerCaught -= HandleCaught;
            EventManager.OnDayFailed -= HandleDayFailed;
        }
    
        public void ResetAndStartGame()
        {
            _cluesCollected = 0;
            _currentDay = 1;
            CluesNumber = _cluesCollected;
            Debug.Log("DaysHandle: Game Reset requested by UI.");
            StartNewDay();
        }

        private void StartNewDay()
        {
            if (dayConfigs == null || dayConfigs.Length == 0)
            {
                Debug.LogError("DaysHandle: Day Configs array is empty! Please assign configs in the Inspector.");
                return;
            }

            if (_currentDay - 1 >= dayConfigs.Length)
            {
                Debug.LogError($"DaysHandle: Trying to access day index {_currentDay - 1} but max config length is {dayConfigs.Length}!");
                return;
            }

            Debug.Log("Day " + _currentDay + " started");
            EventManager.OnDayStarted?.Invoke(dayConfigs[_currentDay - 1]);
        }

        private void HandleClueCollected()
        {
            _cluesCollected++;
            CluesNumber = _cluesCollected;
            Debug.Log("Clue collected! Total clues: " + _cluesCollected);

            _currentDay++;

            if (_cluesCollected >= 5)
            {
                Debug.Log("All clues collected! Player can solve the puzzle.");
                EventManager.OnAllCluesCollected?.Invoke(); // Open the Victory screen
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
                EventManager.OnGameOver?.Invoke(); // Open the Game Over/Loss screen
                return;
            }
            StartNewDay();
        }
    }
}