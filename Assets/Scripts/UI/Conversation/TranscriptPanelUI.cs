using System.Collections;
using System.Reflection;
using Character;
using DayManagement;
using Enemy;
using GeneralScripts;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Conversation
{
    public class TranscriptPanelUI : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private GameObject transcriptPanel;
        [SerializeField] private TextMeshProUGUI transcriptText;
        [SerializeField] private ScrollRect scrollRect;

        [Header("Player Reference")]
        [SerializeField] private CharacterListening characterListening;

        [Header("Typing Settings")]
        [SerializeField] private float defaultTypingSpeed = 0.008f;

        private bool _isListening;
        private AlienConversation _activeConversation;
        private ListeningGroup _lastListenedGroup;
        private Coroutine _typingCoroutine;

        private string _fullTranscript = "";

        private string _currentFullTextToShow = "";
        private int _currentTotalVisibleCharacters;
        private int _baseVisibleCharacters;
        private float _currentTypingSpeed;
        private bool _currentLineIsRealHint;
        private bool _advancedRealHintForCurrentLine;

        private void Awake()
        {
            if (transcriptPanel != null)
                transcriptPanel.SetActive(true);

            ClearTranscript();
        }

        private void OnEnable()
        {
            EventManager.OnListenStateChanged += HandleListenStateChanged;
            EventManager.OnAlienStartedTalking += HandleAlienStartedTalking;
            EventManager.OnConfusingHintCompleted += HandleConfusingCompleted;
            EventManager.OnListenComplete += HandleListenCompleted;
            EventManager.OnCleanerCaught += HandleCaught;
            EventManager.ResetGame += ClearTranscript;
        }

        private void OnDisable()
        {
            EventManager.OnListenStateChanged -= HandleListenStateChanged;
            EventManager.OnAlienStartedTalking -= HandleAlienStartedTalking;
            EventManager.OnConfusingHintCompleted -= HandleConfusingCompleted;
            EventManager.OnListenComplete -= HandleListenCompleted;
            EventManager.OnCleanerCaught -= HandleCaught;
            EventManager.ResetGame -= ClearTranscript;
        }

        private void HandleListenStateChanged(bool listening)
        {
            _isListening = listening;

            if (_isListening)
            {
                AlienConversation conversation = GetActiveConversation();
                if (conversation == null) return;

                bool isRealHintConversation = IsRealHintConversation(conversation);

                if (isRealHintConversation && DayState.cluesCollected >= GetConversationLinesCount(conversation))
                    return;

                ListeningGroup currentGroup = characterListening.CurrentGroup;
                bool isSameGroup = currentGroup == _lastListenedGroup;
                _lastListenedGroup = currentGroup;

                if (isSameGroup && _activeConversation == conversation && !_activeConversation.IsFinished)
                {
                    _activeConversation.ResumeConversation();
                    ResumeTypingCurrentLine();
                }
                else
                {
                    CommitInProgressText();

                    if (_activeConversation != null)
                        _activeConversation.ResetConversationState();

                    _activeConversation = conversation;
                    _activeConversation.ResetConversationState();
                    _activeConversation.StartConversation();
                }
            }
            else
            {
                if (_activeConversation != null)
                    _activeConversation.PauseConversation();

                PauseTypingCurrentLine();
            }
        }

        private AlienConversation GetActiveConversation()
        {
            if (characterListening == null || characterListening.CurrentGroup == null)
                return null;

            return characterListening.CurrentGroup.Conversation;
        }

        private void HandleAlienStartedTalking(Transform speakerSpeechPoint, string text, float duration)
        {
            if (!_isListening || transcriptText == null || string.IsNullOrWhiteSpace(text))
                return;

            PauseTypingCurrentLine();

            string baseTranscript = _fullTranscript;

            if (!string.IsNullOrEmpty(baseTranscript))
                baseTranscript += "\n\n";

            _currentFullTextToShow = baseTranscript + text;
            _currentLineIsRealHint = IsRealHintConversation(_activeConversation);
            _advancedRealHintForCurrentLine = false;

            transcriptText.text = _currentFullTextToShow;
            transcriptText.ForceMeshUpdate();

            _baseVisibleCharacters = GetVisibleCharacterCount(baseTranscript);
            _currentTotalVisibleCharacters = transcriptText.textInfo.characterCount;
            _currentTypingSpeed = CalculateTypingSpeed(text, duration);

            transcriptText.maxVisibleCharacters = _baseVisibleCharacters;
            ScrollToBottom();

            _typingCoroutine = StartCoroutine(TypeCurrentLine());
        }

        private IEnumerator TypeCurrentLine()
        {
            int startVisible = transcriptText.maxVisibleCharacters;
            int charsToType = _currentTotalVisibleCharacters - startVisible;

            if (charsToType <= 0)
            {
                CommitCurrentLine();
                yield break;
            }

            float totalTime = charsToType * _currentTypingSpeed;
            float elapsed = 0f;

            transcriptText.maxVisibleCharacters = startVisible + 1;
            ScrollToBottom();

            while (transcriptText.maxVisibleCharacters < _currentTotalVisibleCharacters)
            {
                elapsed += Time.deltaTime;
                int revealed = 1 + Mathf.FloorToInt((elapsed / totalTime) * (charsToType - 1));
                int newVisible = Mathf.Min(startVisible + revealed, _currentTotalVisibleCharacters);

                if (newVisible > transcriptText.maxVisibleCharacters)
                {
                    transcriptText.maxVisibleCharacters = newVisible;
                    ScrollToBottom();
                }

                yield return null;
            }

            CommitCurrentLine();
        }

        private void CommitCurrentLine()
        {
            _fullTranscript = _currentFullTextToShow;
            transcriptText.text = _fullTranscript;
            transcriptText.maxVisibleCharacters = int.MaxValue;

            if (_currentLineIsRealHint && !_advancedRealHintForCurrentLine)
            {
                DayState.cluesCollected++;
                _advancedRealHintForCurrentLine = true;
            }

            _currentFullTextToShow = "";
            _typingCoroutine = null;
            ScrollToBottom();
        }

        private void ResumeTypingCurrentLine()
        {
            if (string.IsNullOrEmpty(_currentFullTextToShow)) return;
            if (_typingCoroutine != null) return;

            transcriptText.text = _currentFullTextToShow;
            transcriptText.ForceMeshUpdate();

            _typingCoroutine = StartCoroutine(TypeCurrentLine());
        }

        private void PauseTypingCurrentLine()
        {
            if (_typingCoroutine != null)
            {
                StopCoroutine(_typingCoroutine);
                _typingCoroutine = null;
            }
        }

        private int GetVisibleCharacterCount(string text)
        {
            if (string.IsNullOrEmpty(text))
                return 0;

            string previousText = transcriptText.text;

            transcriptText.text = text;
            transcriptText.ForceMeshUpdate();

            int count = transcriptText.textInfo.characterCount;

            transcriptText.text = previousText;
            transcriptText.ForceMeshUpdate();

            return count;
        }

        private float CalculateTypingSpeed(string text, float duration)
        {
            if (string.IsNullOrEmpty(text) || duration <= 0f)
                return defaultTypingSpeed;

            string previousText = transcriptText.text;

            transcriptText.text = text;
            transcriptText.ForceMeshUpdate();

            int visibleCharacters = transcriptText.textInfo.characterCount;

            transcriptText.text = previousText;
            transcriptText.ForceMeshUpdate();

            if (visibleCharacters <= 0)
                return defaultTypingSpeed;

            return Mathf.Max(0.003f, duration / visibleCharacters);
        }

        private void HandleListenCompleted()
        {
            CommitInProgressText();

            if (_currentLineIsRealHint && !_advancedRealHintForCurrentLine)
            {
                DayState.cluesCollected++;
                _advancedRealHintForCurrentLine = true;
            }

            ResetConversationReferences();
        }

        private void HandleCaught()
        {
            CommitInProgressText();
            ResetConversationReferences();
        }

        private void HandleConfusingCompleted()
        {
            CommitInProgressText();
            ResetConversationReferences();
        }

        private void CommitInProgressText()
        {
            PauseTypingCurrentLine();

            if (string.IsNullOrEmpty(_currentFullTextToShow)) return;

            transcriptText.text = _currentFullTextToShow;
            transcriptText.ForceMeshUpdate();

            int visibleChars = transcriptText.maxVisibleCharacters;
            int totalChars = transcriptText.textInfo.characterCount;

            if (visibleChars >= totalChars)
            {
                _fullTranscript = _currentFullTextToShow;
            }
            else if (visibleChars > _baseVisibleCharacters)
            {
                int cutIndex = transcriptText.textInfo.characterInfo[visibleChars].index;
                _fullTranscript = _currentFullTextToShow.Substring(0, cutIndex);
            }

            transcriptText.text = _fullTranscript;
            transcriptText.maxVisibleCharacters = int.MaxValue;
            _currentFullTextToShow = "";
        }

        private void ResetConversationReferences()
        {
            if (_activeConversation != null)
            {
                _activeConversation.ResetConversationState();
                _activeConversation = null;
            }

            _lastListenedGroup = null;
        }

        public void ClearTranscript()
        {
            PauseTypingCurrentLine();

            _fullTranscript = "";
            _currentFullTextToShow = "";
            _baseVisibleCharacters = 0;

            if (transcriptText != null)
            {
                transcriptText.text = "";
                transcriptText.maxVisibleCharacters = int.MaxValue;
            }

            ScrollToBottom();
        }

        private void ScrollToBottom()
        {
            if (scrollRect == null) return;

            Canvas.ForceUpdateCanvases();
            LayoutRebuilder.ForceRebuildLayoutImmediate(scrollRect.content);

            scrollRect.verticalNormalizedPosition = 0f;
            Canvas.ForceUpdateCanvases();
        }

        private bool IsRealHintConversation(AlienConversation conversation)
        {
            if (conversation == null) return false;

            FieldInfo field = typeof(AlienConversation).GetField(
                "chooseLineByCollectedClues",
                BindingFlags.NonPublic | BindingFlags.Instance
            );

            return field != null && (bool)field.GetValue(conversation);
        }

        private int GetConversationLinesCount(AlienConversation conversation)
        {
            if (conversation == null) return 0;

            FieldInfo field = typeof(AlienConversation).GetField(
                "lines",
                BindingFlags.NonPublic | BindingFlags.Instance
            );

            object value = field?.GetValue(conversation);

            if (value is AlienConversation.ConversationLine[] lines)
                return lines.Length;

            return 0;
        }
    }
}