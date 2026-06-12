using GeneralScripts;
using UnityEngine;

namespace DayManagement
{
    public class DaysHandle : MonoBehaviour
    {
        public static int CluesNumber { get; private set; }

        [SerializeField] private DayConfig[] dayConfigs;
        [SerializeField] private int clueNeeded = 5;
        
        private int _cluesCollected = 0;
        private int _currentDay = 1;
    
        private void Start()
        {
            _currentDay = DayState.currentDayNumber;
            _cluesCollected = DayState.cluesCollected;
            CluesNumber = _cluesCollected;
            
            StartNewDay();
        }

        private void OnEnable()
        {
            // Core Game Events
            EventManager.OnListenComplete += HandleClueCollected;
            EventManager.OnCleanerCaught += HandleCaught;
            EventManager.OnDayFailed += HandleDayFailed;
            EventManager.OnNextDayRequested += StartNewDay;
        }

        private void OnDisable()
        {
            // Core Game Events
            EventManager.OnListenComplete -= HandleClueCollected;
            EventManager.OnCleanerCaught -= HandleCaught;
            EventManager.OnDayFailed -= HandleDayFailed;
            EventManager.OnNextDayRequested -= StartNewDay;
        }
    
        public void ResetAndStartGame()
        {
            DayState.ResetState();
            
            _cluesCollected = DayState.cluesCollected;
            _currentDay = DayState.currentDayNumber;
            CluesNumber = _cluesCollected;
            
            Debug.Log("DaysHandle: Game Reset requested by UI.");
            StartNewDay();
        }

        private void StartNewDay()
        {
            if (dayConfigs == null || dayConfigs.Length == 0) return;

            if (_currentDay - 1 >= dayConfigs.Length) return;

            Debug.Log("Day " + _currentDay + " started");
            EventManager.OnDayStarted?.Invoke(dayConfigs[_currentDay - 1]);
        }

        private void HandleClueCollected()
        {
            _cluesCollected++;
            _currentDay++;
            
            DayState.cluesCollected = _cluesCollected;
            DayState.currentDayNumber = _currentDay;
            CluesNumber = _cluesCollected;
            Debug.Log("Clue collected! Total clues: " + _cluesCollected);
            
            if (_cluesCollected >= clueNeeded)
            {
                Debug.Log("All clues collected! Player can solve the puzzle.");
                EventManager.OnAllCluesCollected?.Invoke();
            }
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
            DayState.currentDayNumber = _currentDay;
            
            if (_currentDay > dayConfigs.Length)
            {
                EventManager.OnPassMaxDays?.Invoke();
                EventManager.OnGameOver?.Invoke(); 
            }
        }
    }
}