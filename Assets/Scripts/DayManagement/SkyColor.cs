using GeneralScripts;
using UnityEngine;

namespace DayManagement
{
    public class SkyColor : MonoBehaviour
    {
        [Header("Sky Settings")]
        [Tooltip("Set the sky colors over time. Left side (0) is morning, right side (1) is night.")]
        [SerializeField] private Gradient skyColorGradient;

        private SpriteRenderer _spriteRenderer;
        private bool _isRendererNull;
        private bool _hasInitialized = false;

        private void Awake()
        {
            _isRendererNull = false;
            _spriteRenderer = GetComponent<SpriteRenderer>();
            if (_spriteRenderer == null)
            {
                _isRendererNull = true;
            }
        }

        private void OnEnable()
        {
            EventManager.OnDayTimeUpdated += HandleDayTimeUpdated;
            EventManager.OnDayStarted += HandleDayStarted;
        }

        private void OnDisable()
        {
            EventManager.OnDayTimeUpdated -= HandleDayTimeUpdated;
            EventManager.OnDayStarted -= HandleDayStarted;
        }

        private void HandleDayStarted(DayConfig config)
        {
            if (_hasInitialized) return;
            _hasInitialized = true;

            if (!_isRendererNull)
            {
                _spriteRenderer.color = skyColorGradient.Evaluate(0f);
            }
        }

        private void HandleDayTimeUpdated(float dayProgress)
        {
            // dayProgress is already normalized (0 to 1) 
            if (!_isRendererNull)
            {
                _spriteRenderer.color = skyColorGradient.Evaluate(dayProgress);
            }
        }
    }
}
