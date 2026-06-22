using System.Collections;
using GeneralScripts;
using UnityEngine;

namespace DayManagement
{
    public class DaysHandle : MonoBehaviour
    {
        public static int CluesNumber { get; private set; }

        [SerializeField] private DayConfig dayConfig;

        [Header("Clues")]
        [SerializeField] private int clueNeeded = 6;

        [Header("Strikes")]
        [SerializeField] private int maxStrikes = 3;

        private int _cluesCollected = 0;
        private int _strikes = 0;
        private bool _gameEnded = false;

        private void Start()
        {
            _cluesCollected = DayState.cluesCollected;
            _strikes = DayState.strikes;
            CluesNumber = _cluesCollected;
        }

        private void OnEnable()
        {
            EventManager.OnListenComplete += HandleClueCollected;
            EventManager.OnCleanerCaught += HandleCaught;
        }

        private void OnDisable()
        {
            EventManager.OnListenComplete -= HandleClueCollected;
            EventManager.OnCleanerCaught -= HandleCaught;
        }

        public void ResetAndStartGame()
        {
            DayState.ResetState();

            _cluesCollected = DayState.cluesCollected;
            _strikes = DayState.strikes;
            CluesNumber = _cluesCollected;
            _gameEnded = false;

            StartRound();
        }

        private void StartRound()
        {
            if (_gameEnded) return;
            StartCoroutine(StartRoundNextFrame());
        }

        private IEnumerator StartRoundNextFrame()
        {
            yield return null;
            if (!_gameEnded)
                EventManager.OnGameStarted?.Invoke(dayConfig);
        }

        private void HandleClueCollected()
        {
            if (_gameEnded) return;

            if (_cluesCollected >= clueNeeded)
            {
                Debug.Log("Clue ignored. Already collected all clues.");
                return;
            }

            _cluesCollected++;
            DayState.cluesCollected = _cluesCollected;
            CluesNumber = _cluesCollected;

            Debug.Log("Clue collected! Total clues: " + _cluesCollected);

            if (_cluesCollected >= clueNeeded)
            {
                EventManager.OnAllCluesCollected?.Invoke();
            }
        }

        private void HandleCaught()
        {
            if (_gameEnded) return;

            _strikes++;
            DayState.strikes = _strikes;
            EventManager.OnStrikeAdded?.Invoke(_strikes);

            Debug.Log("Strike " + _strikes + "/" + maxStrikes);

            if (_strikes >= maxStrikes)
            {
                EndGame();
            }
        }

        private void EndGame()
        {
            if (_gameEnded) return;

            _gameEnded = true;
            Debug.Log("Game over.");
            EventManager.OnGameOver?.Invoke();
        }
    }
}
