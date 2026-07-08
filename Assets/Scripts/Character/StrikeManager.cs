using System.Collections;
using GeneralScripts;
using UnityEngine;

namespace DayManagement
{
    public class StrikeManager : MonoBehaviour
    {
        [SerializeField] private int maxStrikes = 3;

        [Header("Final Strike Timing")]
        [SerializeField] private float finalStrikeGameOverDelay = 1.5f;

        private int _currentStrikes = 0;
        private bool _isWaitingForGameOver = false;
        private Coroutine _gameOverDelayCoroutine;

        private void OnEnable()
        {
            EventManager.OnCleanerCaught += HandleCleanerCaught;
            EventManager.OnGameStarted += HandleGameStarted;
            EventManager.ResetGame += ResetStrikes;
        }

        private void OnDisable()
        {
            EventManager.OnCleanerCaught -= HandleCleanerCaught;
            EventManager.OnGameStarted -= HandleGameStarted;
            EventManager.ResetGame -= ResetStrikes;

            StopGameOverDelay();
        }

        private void HandleGameStarted(DayConfig config)
        {
            ResetStrikes();
        }

        private void HandleCleanerCaught()
        {
            if (_isWaitingForGameOver)
                return;

            _currentStrikes++;

            Debug.Log("StrikeManager: strike = " + _currentStrikes);

            EventManager.OnStrikeAdded?.Invoke(_currentStrikes);

            if (_currentStrikes >= maxStrikes)
            {
                _isWaitingForGameOver = true;
                _gameOverDelayCoroutine = StartCoroutine(TriggerGameOverAfterFinalHitSound());
            }
        }

        private IEnumerator TriggerGameOverAfterFinalHitSound()
        {
            Debug.Log("StrikeManager: final hit sound started, waiting before game over");

            yield return new WaitForSecondsRealtime(finalStrikeGameOverDelay);

            Debug.Log("StrikeManager: caught game over event");

            EventManager.OnCaughtGameOver?.Invoke();

            _gameOverDelayCoroutine = null;
        }

        private void ResetStrikes()
        {
            _currentStrikes = 0;
            _isWaitingForGameOver = false;
            StopGameOverDelay();
        }

        private void StopGameOverDelay()
        {
            if (_gameOverDelayCoroutine == null)
                return;

            StopCoroutine(_gameOverDelayCoroutine);
            _gameOverDelayCoroutine = null;
        }
    }
}