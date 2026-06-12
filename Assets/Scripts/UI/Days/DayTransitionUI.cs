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
            transitionPanel.SetActive(false);
        }

        private void HandleDayWon()
        {
            ShowPanel("Clue Collected:", true);

            int spriteIndex = DaysHandle.CluesNumber - 1;
            if (spriteIndex >= 0 && spriteIndex < clueSprites.Length)
            {
                clueImage.sprite = clueSprites[spriteIndex +1];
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
        
        //option to continue without moving between scenes (not in use right now)
        public void ContinueToNextDay()
        {
            transitionPanel.SetActive(false);
            Time.timeScale = 1f;
            EventManager.OnNextDayRequested?.Invoke();
        }
    }
}
