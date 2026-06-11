using GeneralScripts;
using TMPro;
using UnityEngine;

namespace UI.Conversation
{
    public class ConversationPanelUI : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private GameObject conversationPanel;
        [SerializeField] private TextMeshProUGUI conversationText;

        private bool isListening;

        private void Awake()
        {
            HidePanel();
        }
        
        private void OnEnable()
        {
            EventManager.OnListenStateChanged += HandleListenStateChanged;
            EventManager.OnAlienStartedTalking += HandleAlienStartedTalking;
            EventManager.OnAlienStoppedTalking += HandleAlienStoppedTalking;
        }

        private void OnDisable()
        {
            EventManager.OnListenStateChanged -= HandleListenStateChanged;
            EventManager.OnAlienStartedTalking -= HandleAlienStartedTalking;
            EventManager.OnAlienStoppedTalking -= HandleAlienStoppedTalking;
        }

        private void HandleListenStateChanged(bool listening)
        {
            isListening = listening;

            if (isListening)
            {
                ShowPanel();
            }
            else
            {
                HidePanel();
            }
        }

        private void HandleAlienStartedTalking(Transform speakerSpeechPoint, string text)
        {
            if (!isListening)
            {
                return;
            }

            ShowPanel();

            if (conversationText != null)
            {
                conversationText.text = text;
            }
        }

        private void HandleAlienStoppedTalking()
        {
            if (conversationText != null)
            {
                conversationText.text = "";
            }

            HidePanel();
        }

        private void ShowPanel()
        {
            if (conversationPanel != null)
            {
                conversationPanel.SetActive(true);
            }
        }

        private void HidePanel()
        {
            if (conversationPanel != null)
            {
                conversationPanel.SetActive(false);
            }
        }
    }
}