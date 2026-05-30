using System;
using GeneralScripts;
using UnityEngine;
using Random = UnityEngine.Random;

public class CharacterTimeManagement : MonoBehaviour
{
    [SerializeField] private DayConfig currentDayConfig;
    
    private bool _isListening = false;
    private bool _isGameActive = false;

    private float _currentProgressTime = 0f;
    private float _currentRiskTime = 0f;
    private float _dayTimer = 0f;

    // Random Suspicion Variables
    private float _nextSuspicionTimer = 0f;
    private bool _isWarningActive = false;
    private float _warningTimer = 0f;

    private void OnEnable()
    {
        EventManager.OnListenStateChanged += HandleStateChange;
    }

    private void OnDisable()
    {
        EventManager.OnListenStateChanged -= HandleStateChange;
    }

    // Call this from your GameManager when a day starts
    public void StartDay(DayConfig newConfig)
    {
        currentDayConfig = newConfig;
        _currentProgressTime = 0f;
        _currentRiskTime = 0f;
        _dayTimer = 0f;
        _isWarningActive = false;
        
        ScheduleNextSuspicion();
        _isGameActive = true;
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
        EventManager.OnDayTimeUpdated?.Invoke(_dayTimer / currentDayConfig.totalDayTime);

        if (_dayTimer >= currentDayConfig.totalDayTime)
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
            EventManager.OnProgressUpdated?.Invoke(_currentProgressTime / currentDayConfig.requiredListeningTime);

            if (_currentProgressTime >= currentDayConfig.requiredListeningTime)
            {
                _isGameActive = false;
                EventManager.OnListenComplete?.Invoke();
                return;
            }

            // Risk Update
            _currentRiskTime += Time.deltaTime;
            EventManager.OnContinuousRiskUpdated?.Invoke(_currentRiskTime / currentDayConfig.maxContinuousListenTime);

            if (_currentRiskTime >= currentDayConfig.maxContinuousListenTime)
            {
                TriggerCaught();
            }
        }
        else
        {
            // Cooldown when cleaning
            if (_currentRiskTime > 0)
            {
                _currentRiskTime -= Time.deltaTime * currentDayConfig.cooldownRate;
                _currentRiskTime = Mathf.Max(_currentRiskTime, 0f);
                EventManager.OnContinuousRiskUpdated?.Invoke(_currentRiskTime / currentDayConfig.maxContinuousListenTime);
            }
        }
    }

    private void HandleRandomSuspicion()
    {
        if (_isWarningActive)
        {
            _warningTimer -= Time.deltaTime;
            if (_warningTimer <= 0)
            {
                // Reaction time is over! Check if player is still listening
                if (_isListening)
                {
                    TriggerCaught();
                }
                else
                {
                    // Player survived the suspicion check
                    _isWarningActive = false;
                    EventManager.OnSuspicionWarningEnded?.Invoke();
                    ScheduleNextSuspicion();
                }
            }
        }
        else
        {
            _nextSuspicionTimer -= Time.deltaTime;
            if (_nextSuspicionTimer <= 0)
            {
                // Trigger Warning (e.g. King starts turning his head)
                _isWarningActive = true;
                _warningTimer = currentDayConfig.reactionTime;
                EventManager.OnSuspicionWarningStarted?.Invoke();
            }
        }
    }

    private void ScheduleNextSuspicion()
    {
        _nextSuspicionTimer = Random.Range(currentDayConfig.minSuspicionInterval, currentDayConfig.maxSuspicionInterval);
    }

    private void TriggerCaught()
    {
        _isGameActive = false;
        EventManager.OnCleanerCaught?.Invoke();
    }
}
