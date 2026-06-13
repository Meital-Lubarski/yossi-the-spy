using System.Collections;
using Enemy;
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

        [Header("Conversation")]
        [SerializeField] private AlienConversation alienConversation;

        [Header("Typewriter Settings")]
        [SerializeField] private float typingSpeed = 0.02f;

        private bool isListening;
        private Coroutine typingCoroutine;

        private void Awake()
        {
            HidePanel();
            ClearText();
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
                ClearText();

                if (alienConversation != null)
                {
                    alienConversation.StartConversation();
                }
                else
                {
                    Debug.LogWarning("AlienConversation is missing.");
                }
            }
            else
            {
                if (alienConversation != null)
                {
                    alienConversation.StopConversation();
                }

                StopTyping();
                ClearText();
                HidePanel();
            }
        }

        private void HandleAlienStartedTalking(Transform speakerSpeechPoint, string text)
        {
            if (!isListening) return;

            ShowPanel();

            if (conversationText == null)
            {
                Debug.LogWarning("ConversationText is missing.");
                return;
            }

            StopTyping();
            typingCoroutine = StartCoroutine(TypeText(text));
        }

        private void HandleAlienStoppedTalking()
        {
            StopTyping();
            ClearText();

            if (!isListening)
            {
                HidePanel();
            }
        }

        private IEnumerator TypeText(string fullText)
        {
            conversationText.text = fullText;
            conversationText.ForceMeshUpdate();
            conversationText.maxVisibleCharacters = 0;

            int totalCharacters = conversationText.textInfo.characterCount;

            while (conversationText.maxVisibleCharacters < totalCharacters)
            {
                conversationText.maxVisibleCharacters++;
                yield return new WaitForSeconds(typingSpeed);
            }

            typingCoroutine = null;
        }

        private void StopTyping()
        {
            if (typingCoroutine != null)
            {
                StopCoroutine(typingCoroutine);
                typingCoroutine = null;
            }
        }

        private void ClearText()
        {
            if (conversationText != null)
            {
                conversationText.text = "";
                conversationText.maxVisibleCharacters = 0;
            }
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