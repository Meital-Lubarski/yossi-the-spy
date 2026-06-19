using DayManagement;
using GeneralScripts;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace UI.Days
{
    public class DayTimerUI : MonoBehaviour
    {
        [Header("Clock Settings")]
        [Tooltip("If true, the clock empties out (1 to 0) as time passes. If false, it fills up (0 to 1).")]
        [SerializeField] private bool invertFill = true;

        [SerializeField] private Image timerImage;

        private bool _hasInitialized = false;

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

            timerImage.fillAmount = invertFill ? 1f : 0f;
        }

        private void HandleDayTimeUpdated(float dayProgress)
        {
            if (invertFill)
            {
                timerImage.fillAmount = 1f - dayProgress;
            }
            else
            {
                timerImage.fillAmount = dayProgress;
            }
        }
    }
}
