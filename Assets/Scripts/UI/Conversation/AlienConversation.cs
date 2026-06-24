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
        private int _chosenRealHintIndex = -1;
        private int _loopedRealHintIndex;
        private float _lineTimeElapsed;
        private bool _isFinished;

        public bool IsFinished => _isFinished;
        public int CurrentRealHintIndex => _chosenRealHintIndex;

        public void StartConversation()
        {
            if (conversationCoroutine != null) return;
            if (_isFinished) return;

            if (_lineTimeElapsed > 0f)
            {
                ResumeConversation();
                return;
            }

            _currentLineIndex = 0;
            _lineTimeElapsed = 0f;
            _isFinished = false;

            if (chooseLineByCollectedClues && _chosenRealHintIndex < 0)
            {
                ChooseRealHintIndex();
            }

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
            _chosenRealHintIndex = -1;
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
                if (_chosenRealHintIndex < 0)
                {
                    ChooseRealHintIndex();
                }

                float startTime = resuming ? _lineTimeElapsed : 0f;

                yield return PlayLine(
                    lines[_chosenRealHintIndex],
                    lines[_chosenRealHintIndex].duration,
                    startTime,
                    !resuming
                );
            }
            else
            {
                int startIndex = resuming ? _currentLineIndex : 0;

                for (int i = startIndex; i < lines.Length; i++)
                {
                    _currentLineIndex = i;

                    bool isResumedLine = resuming && i == startIndex;
                    float startTime = isResumedLine ? _lineTimeElapsed : 0f;

                    yield return PlayLine(lines[i], lines[i].duration, startTime, !isResumedLine);
                    _lineTimeElapsed = 0f;
                }
            }

            if (chooseLineByCollectedClues && DayState.cluesCollected >= lines.Length)
            {
                _loopedRealHintIndex++;
            }

            _isFinished = true;
            conversationCoroutine = null;
            EventManager.OnAlienStoppedTalking?.Invoke();
        }

        private void ChooseRealHintIndex()
        {
            if (DayState.cluesCollected < lines.Length)
            {
                _chosenRealHintIndex = DayState.cluesCollected;
            }
            else
            {
                _chosenRealHintIndex = _loopedRealHintIndex % lines.Length;
            }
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
            string spriteTag = $"<sprite name=\"{randomSpriteName}\"></size>";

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
                string spriteTag = $"<sprite name=\"{iconName}\"></size>";

                finalText = finalText.Replace(placeholder, spriteTag);
            }

            return finalText;
        }
    }
}