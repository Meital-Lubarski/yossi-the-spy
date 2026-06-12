using DayManagement;
using GeneralScripts;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class DayTransitionUI : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private GameObject transitionPanel;
        [SerializeField] private TextMeshProUGUI titleText;
        [SerializeField] private Image clueImage;
        [SerializeField] private Sprite[] clueSprites;

        private void OnEnable()
        {
            if (clueImage != null)
                clueImage.enabled = false;

            EventManager.OnListenComplete += HandleDayWon;
            EventManager.OnCleanerCaught += HandleCaught;
            EventManager.OnDayFailed += HandleTimeOut;
        }

        private void OnDisable()
        {
            EventManager.OnListenComplete -= HandleDayWon;
            EventManager.OnCleanerCaught -= HandleCaught;
            EventManager.OnDayFailed -= HandleTimeOut;
        }

        private void Start()
        {
            if (transitionPanel != null)
                transitionPanel.SetActive(false);
        }

        private void HandleDayWon()
        {
            ShowPanel("Clue Collected:", true);

            int spriteIndex = DaysHandle.CluesNumber - 1;

            if (spriteIndex >= 0 && spriteIndex < clueSprites.Length)
            {
                clueImage.sprite = clueSprites[spriteIndex + 1];
                clueImage.enabled = true;
            }
            else
            {
                clueImage.enabled = false;
                Debug.LogWarning("No clue sprite for index: " + spriteIndex);
            }
        }

        private void HandleCaught()
        {
            ShowPanel("You Were Caught!\nBe more careful.", false);
        }

        private void HandleTimeOut()
        {
            ShowPanel("Shift Ended!\nYou didn't find anything.", false);
        }

        private void ShowPanel(string message, bool showClueImage)
        {
            clueImage.enabled = showClueImage;
            titleText.text = message;
            transitionPanel.SetActive(true);
            Time.timeScale = 0f;
        }

        public void ContinueToNextDay()
        {
            transitionPanel.SetActive(false);
            Time.timeScale = 1f;
            EventManager.OnNextDayRequested?.Invoke();
        }
    }
}