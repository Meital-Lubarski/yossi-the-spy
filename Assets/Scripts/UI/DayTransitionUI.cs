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
        [SerializeField] private Button continueButton;
        [SerializeField] private Image clueImage;
        [SerializeField] private Sprite[] clueSprites;

        private void OnEnable()
        {
            clueImage.enabled = false;
            // Listen for all end-of-day scenarios
            EventManager.OnListenComplete += HandleDayWon;
            EventManager.OnCleanerCaught += HandleCaught;
            EventManager.OnDayFailed += HandleTimeOut;
            
            continueButton.onClick.AddListener(ContinueToNextDay);
        }

        private void OnDisable()
        {
            EventManager.OnListenComplete -= HandleDayWon;
            EventManager.OnCleanerCaught -= HandleCaught;
            EventManager.OnDayFailed -= HandleTimeOut;
            
            continueButton.onClick.RemoveListener(ContinueToNextDay);
        }

        private void Start()
        {
            transitionPanel.SetActive(false);
        }

        private void HandleDayWon()
        {
            ShowPanel("Clue Collected:", true);
            Debug.Log("Clue number " + DaysHandle.CluesNumber);

            if (DaysHandle.CluesNumber - 1 > clueSprites.Length)
            {
                Debug.Log("Need to add another clue image");
            }
            else
            {
                clueImage.sprite = clueSprites[DaysHandle.CluesNumber];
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
            
            // Pause the game so the new day (which DaysHandle already started in the background) 
            // doesn't immediately play out while the panel is open.
            Time.timeScale = 0f; 
        }

        private void ContinueToNextDay()
        {
            transitionPanel.SetActive(false);

            // Unpause to let the new day begin
            Time.timeScale = 1f;
        }
    }
}
