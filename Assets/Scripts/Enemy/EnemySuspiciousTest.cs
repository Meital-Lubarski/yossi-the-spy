using GeneralScripts;
using UnityEngine;
using UnityEngine.UI;

namespace Enemy
{
    public class EnemySuspiciousTest : MonoBehaviour
    {
        [SerializeField] private Slider suspicionBar;

        private bool _isDoingRandomSuspicion = false;
        private float _lastContinuousRisk = 0f;

        private bool _isInWarningCountdown = false;
        private float _warningDuration;
        private float _warningElapsed;
        private float _warningStartValue;

        private void OnEnable()
        {
            EventManager.OnContinuousRiskUpdated += HandleContinuousRisk;

            EventManager.OnSuspicionWarningStarted += HandleWarningStarted;
            EventManager.OnSuspicionLookingStarted += HandleLookingStarted;
            EventManager.OnSuspicionWarningEnded += HandleWarningEnded;
        }

        private void OnDisable()
        {
            EventManager.OnContinuousRiskUpdated -= HandleContinuousRisk;

            EventManager.OnSuspicionWarningStarted -= HandleWarningStarted;
            EventManager.OnSuspicionLookingStarted -= HandleLookingStarted;
            EventManager.OnSuspicionWarningEnded -= HandleWarningEnded;
        }

        private void Start()
        {
            SetBar(0f);
        }

        private void Update()
        {
            if (!_isInWarningCountdown) return;
            if (suspicionBar == null) return;

            _warningElapsed += Time.deltaTime;
            float t = Mathf.Clamp01(_warningElapsed / _warningDuration);
            SetBar(Mathf.Lerp(_warningStartValue, 1f, t));
        }

        private void HandleContinuousRisk(float normalizedRisk)
        {
            _lastContinuousRisk = normalizedRisk;
            if (_isDoingRandomSuspicion) return;
            SetBar(normalizedRisk);
        }

        private void HandleWarningStarted(float reactionTime)
        {
            _isDoingRandomSuspicion = true;
            _isInWarningCountdown = true;
            _warningDuration = reactionTime;
            _warningElapsed = 0f;
            _warningStartValue = suspicionBar != null ? suspicionBar.value : 0f;
        }

        private void HandleLookingStarted()
        {
            _isInWarningCountdown = false;
            SetBar(1f);
        }

        private void HandleWarningEnded()
        {
            _isDoingRandomSuspicion = false;
            _isInWarningCountdown = false;
            SetBar(_lastContinuousRisk);
        }

        private void SetBar(float value)
        {
            if (suspicionBar != null)
                suspicionBar.value = Mathf.Clamp01(value);
        }
    }
}
