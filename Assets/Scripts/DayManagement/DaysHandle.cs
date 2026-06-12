using GeneralScripts;
using UnityEngine;

namespace DayManagement
{
    public class DaysHandle : MonoBehaviour
    {
        public static int CluesNumber { get; private set; }

        [SerializeField] private DayConfig[] dayConfigs;

        [Header("Day Limits")]
        [SerializeField] private int minDays = 6;
        [SerializeField] private int maxDays = 8;

        [Header("Clues")]
        [SerializeField] private int clueNeeded = 5;

        private int _cluesCollected = 0;
        private int _currentDay = 1;
        private bool _gameEnded = false;

        private void Start()
        {
            _currentDay = DayState.currentDayNumber;
            _cluesCollected = DayState.cluesCollected;
            CluesNumber = _cluesCollected;

            StartNewDay();
        }

        private void OnEnable()
        {
            EventManager.OnListenComplete += HandleClueCollected;
            EventManager.OnCleanerCaught += HandleCaught;
            EventManager.OnDayFailed += HandleDayFailed;
            EventManager.OnNextDayRequested += StartNewDay;
        }

        private void OnDisable()
        {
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
            _gameEnded = false;

            Debug.Log("DaysHandle: Game Reset requested by UI.");
            StartNewDay();
        }

        private void StartNewDay()
        {
            if (_gameEnded) return;

            if (dayConfigs == null || dayConfigs.Length == 0)
            {
                Debug.LogWarning("No day configs assigned.");
                return;
            }

            if (_currentDay > maxDays)
            {
                EndGame();
                return;
            }

            int configIndex = Mathf.Min(_currentDay - 1, dayConfigs.Length - 1);

            Debug.Log("Day " + _currentDay + " started");
            EventManager.OnDayStarted?.Invoke(dayConfigs[configIndex]);
        }

        private void HandleClueCollected()
        {
            if (_gameEnded) return;

            _cluesCollected++;
            _currentDay++;

            DayState.cluesCollected = _cluesCollected;
            DayState.currentDayNumber = _currentDay;
            CluesNumber = _cluesCollected;

            Debug.Log("Clue collected! Total clues: " + _cluesCollected);

            if (_currentDay > maxDays)
            {
                EndGame();
                return;
            }

            if (_cluesCollected >= clueNeeded && _currentDay > minDays)
            {
                Debug.Log("Enough clues collected and minimum days passed! Player can solve the puzzle.");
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
            if (_gameEnded) return;

            _currentDay++;
            DayState.currentDayNumber = _currentDay;

            if (_currentDay > maxDays)
            {
                EndGame();
            }
        }

        private void EndGame()
        {
            if (_gameEnded) return;

            _gameEnded = true;

            Debug.Log("Max days reached. Game over.");
            EventManager.OnPassMaxDays?.Invoke();
            EventManager.OnGameOver?.Invoke();
        }
    }
}