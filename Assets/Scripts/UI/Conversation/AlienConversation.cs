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

        public void StartConversation()
        {
            StopConversation();
            conversationCoroutine = StartCoroutine(PlayConversation());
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

        private IEnumerator PlayConversation()
        {
            if (lines == null || lines.Length == 0)
            {
                yield break;
            }

            if (chooseLineByCollectedClues)
            {
                int clueIndex = Mathf.Clamp(DayState.cluesCollected, 0, lines.Length - 1);

                if (PlayerPrefs.GetInt(gameObject.name + "_LastShownHint", -1) == clueIndex && clueIndex < lines.Length - 1)
                {
                    clueIndex++;
                }

                PlayerPrefs.SetInt(gameObject.name + "_LastShownHint", clueIndex);

                yield return PlayLine(lines[clueIndex]);
            }
            else
            {
                // Fake conversations: play all lines in order
                foreach (ConversationLine line in lines)
                {
                    yield return PlayLine(line);
                }
            }
            conversationCoroutine = null;
            EventManager.OnAlienStoppedTalking?.Invoke();
        }

        private IEnumerator PlayLine(ConversationLine line)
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

            EventManager.OnAlienStartedTalking?.Invoke(
                line.speakerSpeechPoint,
                finalText
            );

            yield return new WaitForSeconds(line.duration);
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