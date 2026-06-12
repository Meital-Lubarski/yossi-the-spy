using System;
using DayManagement;
using GeneralScripts;
using TMPro;
using UnityEngine;

namespace UI.Days
{
    public class DayCounterUI : MonoBehaviour
    {
        [SerializeField] private TMP_Text dayCounterText;
        private void Start()
        {
            UpdateDayText();
        }

        private void OnEnable()
        {
            EventManager.OnDayStarted += HandleDayStarted;
        }

        private void OnDisable()
        {
            EventManager.OnDayStarted -= HandleDayStarted;
        }

        private void HandleDayStarted(DayConfig config)
        {
            UpdateDayText();
        }

        private void UpdateDayText()
        {
            if (dayCounterText != null)
            {
                dayCounterText.text = "Day: " + DayState.currentDayNumber;
            }
        }
    }
}
