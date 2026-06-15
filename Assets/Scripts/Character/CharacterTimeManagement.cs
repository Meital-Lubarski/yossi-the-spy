using System.Collections;
using DayManagement;
using Enemy;
using GeneralScripts;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Character
{
    public class CharacterTimeManagement : MonoBehaviour
    {
        private enum SuspicionState
        {
            Idle,
            Warning,
            Looking
        }

        [Header("References")]
        [SerializeField] private CharacterListening characterListening;

        [Header("Hint Collected Delay")]
        [Tooltip("Seconds to pause after collecting a real hint before ending the day")]
        [SerializeField] private float hintCollectedDelay = 2f;

        private DayConfig _currentDayConfig;

        private bool _isListening = false;
        private bool _isGameActive = false;

        private float _currentProgressTime = 0f;
        private float _currentRiskTime = 0f;
        private float _dayTimer = 0f;
        private float _mistakeTimer = 0f;

        // Group tracking
        private ListeningGroup _activeListeningGroup;
        private ListeningGroup _lastProgressGroup;

        // Random Suspicion Variables
        private float _nextSuspicionTimer = 0f;
        private float _stateTimer = 0f;
        private SuspicionState _suspicionState = SuspicionState.Idle;

        private void OnEnable()
        {
            EventManager.OnListenStateChanged += HandleStateChange;
            EventManager.OnDayStarted += StartDay;
            EventManager.OnGroupZoneTriggered += HandleGroupZoneChanged;
        }

        private void OnDisable()
        {
            EventManager.OnListenStateChanged -= HandleStateChange;
            EventManager.OnDayStarted -= StartDay;
            EventManager.OnGroupZoneTriggered -= HandleGroupZoneChanged;
        }

        private void StartDay(DayConfig newConfig)
        {
            _currentDayConfig = newConfig;
            _currentProgressTime = 0f;
            _currentRiskTime = 0f;
            _dayTimer = 0f;
            _activeListeningGroup = null;
            _lastProgressGroup = null;

            _suspicionState = SuspicionState.Idle;

            ScheduleNextSuspicion();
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

            HandleDayTimer();
            HandleListeningAndRisk();
            HandleRandomSuspicion();
        }

        private void HandleDayTimer()
        {
            _dayTimer += Time.deltaTime;
            EventManager.OnDayTimeUpdated?.Invoke(_dayTimer / _currentDayConfig.totalDayTime);

            if (_dayTimer >= _currentDayConfig.totalDayTime)
            {
                _isGameActive = false;
                EventManager.OnDayFailed?.Invoke();
            }
        }

        private void HandleListeningAndRisk()
        {
            if (_isListening)
            {
                if (_activeListeningGroup != _lastProgressGroup)
                {
                    ResetListeningProgress();
                    _lastProgressGroup = _activeListeningGroup;
                }

                _currentProgressTime += Time.deltaTime;
                EventManager.OnProgressUpdated?.Invoke(_currentProgressTime / _currentDayConfig.requiredListeningTime);

                if (_currentProgressTime >= _currentDayConfig.requiredListeningTime)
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
            if (_activeListeningGroup != null && _activeListeningGroup.IsRealHint)
            {
                _isGameActive = false;
                StartCoroutine(DelayedHintCollected());
            }
            else
            {
                if (_activeListeningGroup != null)
                {
                    _activeListeningGroup.HasBeenCompleted = true;
                }
                ResetListeningProgress();
                EventManager.OnConfusingHintCompleted?.Invoke();
            }
        }

        private IEnumerator DelayedHintCollected()
        {
            yield return new WaitForSeconds(hintCollectedDelay);
            EventManager.OnListenComplete?.Invoke();
        }

        private void ResetListeningProgress()
        {
            _currentProgressTime = 0f;
            EventManager.OnProgressUpdated?.Invoke(0f);
        }

        private void HandleRandomSuspicion()
        {
            switch (_suspicionState)
            {
                case SuspicionState.Idle:
                    _nextSuspicionTimer -= Time.deltaTime;
                    if (_nextSuspicionTimer <= 0)
                    {
                        _suspicionState = SuspicionState.Warning;
                        _stateTimer = _currentDayConfig.reactionTime;
                        EventManager.OnSuspicionWarningStarted?.Invoke(_currentDayConfig.reactionTime);
                    }
                    break;

                case SuspicionState.Warning:
                    _stateTimer -= Time.deltaTime;
                    if (_stateTimer <= 0)
                    {
                        if (_isListening)
                        {
                            TriggerCaught();
                        }
                        else
                        {
                            _suspicionState = SuspicionState.Looking;
                            _stateTimer = _currentDayConfig.lookingTime;
                            EventManager.OnSuspicionLookingStarted?.Invoke();
                        }
                    }
                    break;

                case SuspicionState.Looking:
                    _stateTimer -= Time.deltaTime;

                    if (_isListening)
                    {
                        _mistakeTimer += Time.deltaTime;
                        if (_mistakeTimer >= _currentDayConfig.mistakeGracePeriod)
                        {
                            TriggerCaught();
                        }
                    }
                    else
                    {
                        _mistakeTimer = 0f;

                        if (_stateTimer <= 0)
                        {
                            _suspicionState = SuspicionState.Idle;
                            EventManager.OnSuspicionWarningEnded?.Invoke();
                            ScheduleNextSuspicion();
                        }
                    }
                    break;
            }
        }

        private void ScheduleNextSuspicion()
        {
            _nextSuspicionTimer = Random.Range(_currentDayConfig.minSuspicionInterval, _currentDayConfig.maxSuspicionInterval);
        }

        private void TriggerCaught()
        {
            _isGameActive = false;
            EventManager.OnCleanerCaught?.Invoke();
        }
    }
}
