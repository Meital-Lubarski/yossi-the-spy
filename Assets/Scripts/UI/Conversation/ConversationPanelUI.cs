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

        private bool _isListening;
        private AlienConversation _activeConversation;
        private Coroutine _typingCoroutine;
        private ListeningGroup _lastListenedGroup;
        private float _currentTypingSpeed;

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
            ResetConversationState();
        }

        private void HandleDayStarted(DayConfig dayConfig)
        {
            ShowPanel();
            ResetConversationState();
        }

        private void HandleListenStateChanged(bool listening)
        {
            _isListening = listening;

            if (_isListening)
            {
                AlienConversation conversation = GetActiveConversation();
                if (conversation == null) return;

                ListeningGroup currentGroup = characterListening.CurrentGroup;
                bool isSameGroup = currentGroup == _lastListenedGroup;
                _lastListenedGroup = currentGroup;

                if (isSameGroup && _activeConversation != null && !_activeConversation.IsFinished)
                {
                    _activeConversation.ResumeConversation();
                    ResumeTyping();
                }
                else if (!isSameGroup || _activeConversation == null)
                {
                    if (_activeConversation != null)
                    {
                        _activeConversation.ResetConversationState();
                    }
                    ClearText();
                    _activeConversation = conversation;
                    _activeConversation.StartConversation();
                }
            }
            else
            {
                if (_activeConversation != null)
                {
                    _activeConversation.PauseConversation();
                }
                StopTyping();
            }
        }

        private void HandleConfusingCompleted()
        {
            if (_activeConversation != null)
            {
                _activeConversation.ResetConversationState();
                _activeConversation = null;
            }

            StopTyping();
            ClearText();
            _lastListenedGroup = null;
        }

        private AlienConversation GetActiveConversation()
        {
            if (characterListening == null || characterListening.CurrentGroup == null)
            {
                return null;
            }

            return characterListening.CurrentGroup.Conversation;
        }

        private void HandleAlienStartedTalking(Transform speakerSpeechPoint, string text, float duration)
        {
            if (!_isListening) return;
            if (conversationText == null) return;

            StopTyping();
            _currentTypingSpeed = CalculateTypingSpeed(text, duration);
            _typingCoroutine = StartCoroutine(TypeText(text));
        }

        private float CalculateTypingSpeed(string text, float duration)
        {
            if (string.IsNullOrEmpty(text) || duration <= 0f) return 0.02f;
            conversationText.text = text;
            conversationText.ForceMeshUpdate();
            int charCount = conversationText.textInfo.characterCount;
            if (charCount <= 0) return 0.02f;
            return duration / charCount;
        }

        private void HandleAlienStoppedTalking()
        {
            StopTyping();
            if (!_isListening)
            {
                ClearText();
            }
        }

        private void ResumeTyping()
        {
            if (conversationText == null || string.IsNullOrEmpty(conversationText.text)) return;
            StopTyping();
            int currentVisible = conversationText.maxVisibleCharacters;
            _typingCoroutine = StartCoroutine(TypeText(conversationText.text, currentVisible));
        }

        private void ResetConversationState()
        {
            if (_activeConversation != null)
            {
                _activeConversation.ResetConversationState();
                _activeConversation = null;
            }
            StopTyping();
            ClearText();
            _lastListenedGroup = null;
        }

        private IEnumerator TypeText(string fullText, int startFrom = 0)
        {
            conversationText.text = fullText;
            conversationText.ForceMeshUpdate();
            conversationText.maxVisibleCharacters = startFrom;

            int totalCharacters = conversationText.textInfo.characterCount;

            while (conversationText.maxVisibleCharacters < totalCharacters)
            {
                conversationText.maxVisibleCharacters++;
                yield return new WaitForSeconds(_currentTypingSpeed);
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