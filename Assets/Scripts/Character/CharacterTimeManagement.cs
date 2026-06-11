using DayManagement;
using GeneralScripts;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Character
{
    public class CharacterTimeManagement : MonoBehaviour
    {
        // Enum to manage the three stages of suspicion just like in the game "Murder"
        private enum SuspicionState
        {
            Idle,
            Warning,
            Looking
        }
        
        private DayConfig _currentDayConfig;
    
        private bool _isListening = false;
        private bool _isGameActive = false;

        private float _currentProgressTime = 0f;
        private float _currentRiskTime = 0f;
        private float _dayTimer = 0f;
        private float _mistakeTimer = 0f;
        
        // Random Suspicion Variables
        private float _nextSuspicionTimer = 0f;
        private float _stateTimer = 0f;
        private SuspicionState _suspicionState = SuspicionState.Idle;
        
        private void OnEnable()
        {
            EventManager.OnListenStateChanged += HandleStateChange;
            EventManager.OnDayStarted += StartDay;
        }

        private void OnDisable()
        {
            EventManager.OnListenStateChanged -= HandleStateChange;
            EventManager.OnDayStarted -= StartDay;
        }

        // Calling this from GameManager when a day starts
        private void StartDay(DayConfig newConfig)
        {
            _currentDayConfig = newConfig;
            _currentProgressTime = 0f;
            _currentRiskTime = 0f;
            _dayTimer = 0f;
            
            // Reset suspicion state when a new day starts
            _suspicionState = SuspicionState.Idle;
        
            ScheduleNextSuspicion();
            _isGameActive = true;
        }

        private void HandleStateChange(bool isListening)
        {
            _isListening = isListening;
            if (_isGameActive &&
                isListening &&
                _suspicionState == SuspicionState.Looking)
            {
                Debug.Log("Caught Reason: Player listened while enemy was looking!");
                TriggerCaught();
            }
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
                // Progress Update
                _currentProgressTime += Time.deltaTime;
                EventManager.OnProgressUpdated?.Invoke(_currentProgressTime / _currentDayConfig.requiredListeningTime);

                if (_currentProgressTime >= _currentDayConfig.requiredListeningTime)
                {
                    _isGameActive = false;
                    EventManager.OnListenComplete?.Invoke();
                    return;
                }

                // Risk Update
                _currentRiskTime += Time.deltaTime;
                EventManager.OnContinuousRiskUpdated?.Invoke(_currentRiskTime / _currentDayConfig.maxContinuousListenTime);

                if (_currentRiskTime >= _currentDayConfig.maxContinuousListenTime)
                {
                    Debug.Log("Caught Reason: Continuous listen time (Risk) hit maximum!");
                    TriggerCaught();
                }
            }
            else
            {
                // Cooldown when cleaning
                if (_currentRiskTime > 0)
                {
                    _currentRiskTime -= Time.deltaTime * _currentDayConfig.cooldownRate;
                    _currentRiskTime = Mathf.Max(_currentRiskTime, 0f);
                    EventManager.OnContinuousRiskUpdated?.Invoke(_currentRiskTime / _currentDayConfig.maxContinuousListenTime);
                }
            }
        }

        private void HandleRandomSuspicion()
        {
            switch (_suspicionState)
            {
                case SuspicionState.Idle:
                    _nextSuspicionTimer -= Time.deltaTime;
                    if (_nextSuspicionTimer <= 0)
                    {
                        // Trigger Warning (e.g., enemy starts turning their head)
                        _suspicionState = SuspicionState.Warning;
                        _stateTimer = _currentDayConfig.reactionTime;
                        EventManager.OnSuspicionWarningStarted?.Invoke();
                    }
                    break;

                case SuspicionState.Warning:
                    _stateTimer -= Time.deltaTime;
                    if (_stateTimer <= 0)
                    {
                        // Reaction time is over! Check if player is still listening
                        if (_isListening)
                        {
                            Debug.Log("Caught Reason: Failed to stop listening before reaction time ended!");
                            TriggerCaught();
                        }
                        else
                        {
                            // Player stopped in time. Now the enemy stares.
                            _suspicionState = SuspicionState.Looking;
                            _stateTimer = _currentDayConfig.lookingTime;
                            EventManager.OnSuspicionLookingStarted?.Invoke();
                        }
                    }
                    break;

                case SuspicionState.Looking:
                    _stateTimer -= Time.deltaTime;
                    
                    // If the player starts listening WHILE the enemy is looking, they are caught instantly!
                    if (_isListening)
                    {
                        _mistakeTimer += Time.deltaTime;
                        if (_mistakeTimer >= _currentDayConfig.mistakeGracePeriod)
                        {
                            Debug.Log("Caught Reason: Listened too long while enemy was actively looking!");
                            TriggerCaught();
                        }
                    }
                    else
                    {
                        // Reset the mistake timer if they let go quickly enough
                        _mistakeTimer = 0f; 
        
                        if (_stateTimer <= 0)
                        {
                            // Enemy finished staring and turns back around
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
