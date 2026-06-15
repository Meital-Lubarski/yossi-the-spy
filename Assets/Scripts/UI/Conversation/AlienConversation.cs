using System.Collections;
using DayManagement;
using GeneralScripts;
using UnityEngine;

namespace Enemy
{
    public class AlienConversation : MonoBehaviour
    {
        [System.Serializable]
        public class ConversationLine
        {
            public Transform speakerSpeechPoint;

            [TextArea(2, 4)]
            public string text;

            public float duration = 2f;

            [Header("Fake Hint")]
            public bool randomizeFakeIcon;

            [Header("Real Hint")]
            public bool useRealIcons;
            public string[] realIconNames;
        }

        [SerializeField] private ConversationLine[] lines;

        [Header("Real Hint Selection")]
        [SerializeField] private bool chooseLineByCollectedClues;

        [Header("Fake Icons")]
        [SerializeField] private string[] randomSpriteNames = { "ball", "sardines", "banana", "alarm" };

        private Coroutine conversationCoroutine;
        private int _currentLineIndex;
        private float _lineTimeElapsed;
        private bool _isFinished;
        private float _requiredListeningTime;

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
            _requiredListeningTime = config.requiredListeningTime;
        }

        public bool IsFinished => _isFinished;

        public void StartConversation()
        {
            StopConversation();
            _currentLineIndex = 0;
            _lineTimeElapsed = 0f;
            _isFinished = false;
            conversationCoroutine = StartCoroutine(PlayConversation(false));
        }

        public void PauseConversation()
        {
            if (conversationCoroutine != null)
            {
                StopCoroutine(conversationCoroutine);
                conversationCoroutine = null;
            }
        }

        public void ResumeConversation()
        {
            if (conversationCoroutine != null || _isFinished) return;
            conversationCoroutine = StartCoroutine(PlayConversation(true));
        }

        public void ResetConversationState()
        {
            PauseConversation();
            _currentLineIndex = 0;
            _lineTimeElapsed = 0f;
            _isFinished = false;
        }

        public void StopConversation()
        {
            if (conversationCoroutine != null)
            {
                StopCoroutine(conversationCoroutine);
                conversationCoroutine = null;
            }

            EventManager.OnAlienStoppedTalking?.Invoke();
        }

        private IEnumerator PlayConversation(bool resuming)
        {
            if (lines == null || lines.Length == 0)
            {
                yield break;
            }

            if (chooseLineByCollectedClues)
            {
                int clueIndex = Mathf.Clamp(DayState.cluesCollected, 0, lines.Length - 1);
                float lineDuration = _requiredListeningTime;
                float startTime = resuming ? _lineTimeElapsed : 0f;
                yield return PlayLine(lines[clueIndex], lineDuration, startTime, !resuming);
            }
            else
            {
                int totalTextLength = 0;
                foreach (ConversationLine line in lines)
                {
                    totalTextLength += Mathf.Max(line.text.Length, 1);
                }

                int startIndex = resuming ? _currentLineIndex : 0;
                for (int i = startIndex; i < lines.Length; i++)
                {
                    _currentLineIndex = i;
                    bool isResumedLine = resuming && i == startIndex;
                    float startTime = isResumedLine ? _lineTimeElapsed : 0f;
                    float lineDuration = _requiredListeningTime * ((float)Mathf.Max(lines[i].text.Length, 1) / totalTextLength);

                    yield return PlayLine(lines[i], lineDuration, startTime, !isResumedLine);
                    _lineTimeElapsed = 0f;
                }
            }

            _isFinished = true;
            conversationCoroutine = null;
            EventManager.OnAlienStoppedTalking?.Invoke();
        }

        private IEnumerator PlayLine(ConversationLine line, float duration, float startTime, bool fireStartEvent)
        {
            string finalText = line.text;

            if (line.randomizeFakeIcon)
            {
                finalText = InsertRandomFakeIconAtRandomPosition(finalText);
            }

            if (line.useRealIcons)
            {
                finalText = InsertRealIcons(finalText, line.realIconNames);
            }

            if (fireStartEvent)
            {
                EventManager.OnAlienStartedTalking?.Invoke(
                    line.speakerSpeechPoint,
                    finalText,
                    duration
                );
            }

            _lineTimeElapsed = startTime;
            while (_lineTimeElapsed < duration)
            {
                _lineTimeElapsed += Time.deltaTime;
                yield return null;
            }
        }

        private string InsertRandomFakeIconAtRandomPosition(string originalText)
        {
            if (randomSpriteNames == null || randomSpriteNames.Length == 0)
            {
                return originalText;
            }

            string randomSpriteName = randomSpriteNames[Random.Range(0, randomSpriteNames.Length)];
            string spriteTag = $"<sprite name=\"{randomSpriteName}\">";

            string[] words = originalText.Split(' ');
            int randomPosition = Random.Range(0, words.Length + 1);

            string result = "";

            for (int i = 0; i < words.Length; i++)
            {
                if (i == randomPosition)
                {
                    result += spriteTag + " ";
                }

                result += words[i] + " ";
            }

            if (randomPosition == words.Length)
            {
                result += spriteTag;
            }

            return result.Trim();
        }

        private string InsertRealIcons(string originalText, string[] realIconNames)
        {
            if (realIconNames == null || realIconNames.Length == 0)
            {
                return originalText;
            }

            string finalText = originalText;

            foreach (string iconName in realIconNames)
            {
                if (string.IsNullOrWhiteSpace(iconName)) continue;

                string placeholder = "{" + iconName + "}";
                string spriteTag = $"<sprite name=\"{iconName}\">";

                finalText = finalText.Replace(placeholder, spriteTag);
            }

            return finalText;
        }
    }
}