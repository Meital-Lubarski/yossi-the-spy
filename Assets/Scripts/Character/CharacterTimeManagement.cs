using System.Collections;
using DayManagement;
using Enemy;
using GeneralScripts;
using UnityEngine;

namespace Character
{
    public class CharacterTimeManagement : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private CharacterListening characterListening;

        private DayConfig _currentDayConfig;

        private bool _isListening = false;
        private bool _isGameActive = false;

        private float _currentRiskTime = 0f;

        private ListeningGroup _activeListeningGroup;

        private void OnEnable()
        {
            EventManager.OnListenStateChanged += HandleStateChange;
            EventManager.OnGameStarted += StartDay;
            EventManager.OnGroupZoneTriggered += HandleGroupZoneChanged;
            EventManager.OnCleanerCaught += HandleCaught;
        }

        private void OnDisable()
        {
            EventManager.OnListenStateChanged -= HandleStateChange;
            EventManager.OnGameStarted -= StartDay;
            EventManager.OnGroupZoneTriggered -= HandleGroupZoneChanged;
            EventManager.OnCleanerCaught -= HandleCaught;
        }

        private void StartDay(DayConfig newConfig)
        {
            _currentDayConfig = newConfig;
            _currentRiskTime = 0f;
            _activeListeningGroup = null;

            _isGameActive = true;
        }

        private void HandleGroupZoneChanged(ListeningGroup group, bool entered)
        {
            if (!_isGameActive) return;

            if (entered)
            {
                _activeListeningGroup = group;
            }
            else
            {
                if (group == _activeListeningGroup)
                {
                    _activeListeningGroup = null;
                }
            }
        }

        private void HandleStateChange(bool isListening)
        {
            _isListening = isListening;
        }

        private void Update()
        {
            if (!_isGameActive) return;
            HandleListeningAndRisk();
        }

        private void HandleListeningAndRisk()
        {
            if (_isListening)
            {
                if (_activeListeningGroup != null &&
                    _activeListeningGroup.Conversation != null &&
                    _activeListeningGroup.Conversation.IsFinished)
                {
                    HandleListeningCompleted();
                    return;
                }

                _currentRiskTime += Time.deltaTime;
                EventManager.OnContinuousRiskUpdated?.Invoke(_currentRiskTime / _currentDayConfig.maxContinuousListenTime);

                if (_currentRiskTime >= _currentDayConfig.maxContinuousListenTime)
                {
                    TriggerCaught();
                }
            }
            else
            {
                if (_currentRiskTime > 0)
                {
                    _currentRiskTime -= Time.deltaTime * _currentDayConfig.cooldownRate;
                    _currentRiskTime = Mathf.Max(_currentRiskTime, 0f);
                    EventManager.OnContinuousRiskUpdated?.Invoke(_currentRiskTime / _currentDayConfig.maxContinuousListenTime);
                }
            }
        }

        private void HandleListeningCompleted()
        {
            bool isReal = _activeListeningGroup != null && _activeListeningGroup.IsRealHint;

            if (!isReal && _activeListeningGroup != null)
            {
                _activeListeningGroup.HasBeenCompleted = true;
            }

            _currentRiskTime = 0f;
            _isListening = false;
            _activeListeningGroup = null;
            EventManager.OnContinuousRiskUpdated?.Invoke(0f);

            if (isReal)
            {
                EventManager.OnListenComplete?.Invoke();
            }
            else
            {
                EventManager.OnConfusingHintCompleted?.Invoke();
            }
        }

        private void HandleCaught()
        {
            _currentRiskTime = 0f;
            _isListening = false;
            _activeListeningGroup = null;
            EventManager.OnContinuousRiskUpdated?.Invoke(0f);
        }

        private void TriggerCaught()
        {
            // Respect the post-respawn grace window: listening cannot cost a strike
            // while Yossi is still invulnerable.
            if (CharacterSpawner.IsInvulnerable)
            {
                _currentRiskTime = 0f;
                EventManager.OnContinuousRiskUpdated?.Invoke(0f);
                return;
            }

            Debug.Log("1. CharacterTimeManagement: CLEANER CAUGHT");
            _currentRiskTime = 0f;
            _isListening = false;

            EventManager.OnContinuousRiskUpdated?.Invoke(0f);
            EventManager.OnCleanerCaught?.Invoke();
        }
    }
}
