using GeneralScripts;
using UnityEngine;

namespace DayManagement
{
    public class StrikeManager : MonoBehaviour
    {
        [SerializeField] private int maxStrikes = 3;

        private int _currentStrikes = 0;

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
        }

        private void HandleGameStarted(DayConfig config)
        {
            ResetStrikes();
        }

        private void HandleCleanerCaught()
        {
            _currentStrikes++;

            Debug.Log("2. StrikeManager: strike = " + _currentStrikes);

            EventManager.OnStrikeAdded?.Invoke(_currentStrikes);

            if (_currentStrikes >= maxStrikes)
            {
                Debug.Log("3. StrikeManager: CAUGHT GAME OVER EVENT");
                EventManager.OnCaughtGameOver?.Invoke();
            }
        }

        private void ResetStrikes()
        {
            _currentStrikes = 0;
        }
    }
}