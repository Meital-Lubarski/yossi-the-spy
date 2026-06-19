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
        [SerializeField] private int clueNeeded = 5;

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

            StartRound();
        }

        private void OnEnable()
        {
            EventManager.OnListenComplete += HandleClueCollected;
            EventManager.OnCleanerCaught += HandleCaught;
            EventManager.OnDayFailed += HandleTimeOut;
        }

        private void OnDisable()
        {
            EventManager.OnListenComplete -= HandleClueCollected;
            EventManager.OnCleanerCaught -= HandleCaught;
            EventManager.OnDayFailed -= HandleTimeOut;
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
                EventManager.OnDayStarted?.Invoke(dayConfig);
        }

        private void HandleClueCollected()
        {
            if (_gameEnded) return;

            _cluesCollected++;
            DayState.cluesCollected = _cluesCollected;
            CluesNumber = _cluesCollected;

            Debug.Log("Clue collected! Total clues: " + _cluesCollected);

            if (_cluesCollected >= clueNeeded)
            {
                EventManager.OnAllCluesCollected?.Invoke();
                return;
            }

            StartRound();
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
                return;
            }

            StartRound();
        }

        private void HandleTimeOut()
        {
            EndGame();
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
