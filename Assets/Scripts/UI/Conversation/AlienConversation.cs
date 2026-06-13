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
            foreach (ConversationLine line in lines)
            {
                EventManager.OnAlienStartedTalking?.Invoke(
                    line.speakerSpeechPoint,
                    line.text
                );

                yield return new WaitForSeconds(line.duration);
            }

            conversationCoroutine = null;
            EventManager.OnAlienStoppedTalking?.Invoke();
        }
    }
}