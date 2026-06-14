using System.Collections;
using Character;
using DayManagement;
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

        [Header("Player Reference")]
        [SerializeField] private CharacterListening characterListening;

        [Header("Typewriter Settings")]
        [SerializeField] private float typingSpeed = 0.02f;

        private bool _isListening;
        private AlienConversation _activeConversation;
        private Coroutine _typingCoroutine;

        private void Awake()
        {
            HidePanel();
            ClearText();
        }

        private void OnEnable()
        {
            EventManager.OnGameStarted += HandleGameStarted;
            EventManager.OnDayStarted += HandleDayStarted;

            EventManager.OnListenStateChanged += HandleListenStateChanged;
            EventManager.OnAlienStartedTalking += HandleAlienStartedTalking;
            EventManager.OnAlienStoppedTalking += HandleAlienStoppedTalking;
            EventManager.OnConfusingHintCompleted += HandleConfusingCompleted;
        }

        private void OnDisable()
        {
            EventManager.OnGameStarted -= HandleGameStarted;
            EventManager.OnDayStarted -= HandleDayStarted;

            EventManager.OnListenStateChanged -= HandleListenStateChanged;
            EventManager.OnAlienStartedTalking -= HandleAlienStartedTalking;
            EventManager.OnAlienStoppedTalking -= HandleAlienStoppedTalking;
            EventManager.OnConfusingHintCompleted -= HandleConfusingCompleted;
        }

        private void HandleGameStarted()
        {
            ShowPanel();
            ClearText();
        }

        private void HandleDayStarted(DayConfig dayConfig)
        {
            ShowPanel();
            ClearText();
        }

        private void HandleListenStateChanged(bool listening)
        {
            _isListening = listening;

            if (_isListening)
            {
                ClearText();

                AlienConversation conversation = GetActiveConversation();
                if (conversation != null)
                {
                    _activeConversation = conversation;
                    _activeConversation.StartConversation();
                }
            }
            else
            {
                if (_activeConversation != null)
                {
                    _activeConversation.StopConversation();
                    _activeConversation = null;
                }

                StopTyping();
                ClearText();
            }
        }

        private void HandleConfusingCompleted()
        {
            if (_activeConversation != null)
            {
                _activeConversation.StopConversation();
                _activeConversation = null;
            }

            StopTyping();
            ClearText();
        }

        private AlienConversation GetActiveConversation()
        {
            if (characterListening == null || characterListening.CurrentGroup == null)
            {
                return null;
            }

            return characterListening.CurrentGroup.Conversation;
        }

        private void HandleAlienStartedTalking(Transform speakerSpeechPoint, string text)
        {
            if (!_isListening) return;
            if (conversationText == null) return;

            StopTyping();
            _typingCoroutine = StartCoroutine(TypeText(text));
        }

        private void HandleAlienStoppedTalking()
        {
            StopTyping();
            ClearText();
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

            _typingCoroutine = null;
        }

        private void StopTyping()
        {
            if (_typingCoroutine != null)
            {
                StopCoroutine(_typingCoroutine);
                _typingCoroutine = null;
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