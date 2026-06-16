using GeneralScripts;
using UnityEngine;
using UnityEngine.UI;

namespace Enemy
{
    public class EnemySuspiciousTest : MonoBehaviour
    {
        [SerializeField] private RawImage enemyRenderer;

        [Header("Colors")]
        [SerializeField] private Color relaxedColor = Color.yellow;
        [SerializeField] private Color warningColor = new Color(1f, 0.5f, 0f);
        [SerializeField] private Color suspiciousColor = Color.red;

        private bool _isDoingRandomSuspicion = false;
        private float _lastContinuousRisk = 0f;

        private bool _isInWarningCountdown = false;
        private float _warningDuration;
        private float _warningElapsed;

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

        private void Update()
        {
            if (!_isInWarningCountdown) return;
            if (enemyRenderer == null) return;

            _warningElapsed += Time.deltaTime;
            float t = Mathf.Clamp01(_warningElapsed / _warningDuration);
            enemyRenderer.color = Color.Lerp(warningColor, suspiciousColor, t);
        }

        private void HandleContinuousRisk(float normalizedRisk)
        {
            _lastContinuousRisk = normalizedRisk;
            if (_isDoingRandomSuspicion) return;
            if (enemyRenderer != null)
            {
                enemyRenderer.color = Color.Lerp(relaxedColor, suspiciousColor, normalizedRisk);
            }
        }

        private void HandleWarningStarted(float reactionTime)
        {
            _isDoingRandomSuspicion = true;
            _isInWarningCountdown = true;
            _warningDuration = reactionTime;
            _warningElapsed = 0f;
            if (enemyRenderer != null)
            {
                enemyRenderer.color = warningColor;
            }
        }

        private void HandleLookingStarted()
        {
            _isInWarningCountdown = false;
            if (enemyRenderer != null)
            {
                enemyRenderer.color = suspiciousColor;
            }
        }

        private void HandleWarningEnded()
        {
            _isDoingRandomSuspicion = false;
            _isInWarningCountdown = false;
            if (enemyRenderer != null)
            {
                enemyRenderer.color = Color.Lerp(relaxedColor, suspiciousColor, _lastContinuousRisk);
            }
        }
    }
}
