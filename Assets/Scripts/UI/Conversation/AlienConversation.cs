using System.Collections;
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
        }

        [SerializeField] private ConversationLine[] lines;

        private Coroutine conversationCoroutine;

        public void StartConversation()
        {
            if (conversationCoroutine != null)
            {
                StopCoroutine(conversationCoroutine);
            }

            conversationCoroutine = StartCoroutine(PlayConversation());
        }

        private IEnumerator PlayConversation()
        {
            foreach (ConversationLine line in lines)
            {
                if (line.speakerSpeechPoint == null)
                {
                    continue;
                }

                EventManager.OnAlienStartedTalking?.Invoke(
                    line.speakerSpeechPoint,
                    line.text
                );

                yield return new WaitForSeconds(line.duration);
            }

            EventManager.OnAlienStoppedTalking?.Invoke();
            conversationCoroutine = null;
        }
    }
}