using System.Collections;
using GeneralScripts;
using UnityEngine;

namespace Tutorial
{
    public class FinishedSentenceIndicator : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private float delayAfterFinish = 1f;

        [SerializeField] private GameObject transcriptPanel;

        private bool _waitingForConversationEnd;

        private void OnEnable()
        {
            TutorialEventManager.OnTranscriptRecognition += StartTextPanel;
            EventManager.OnAlienStoppedTalking += HandleConversationFinished;
        }

        private void OnDisable()
        {
            TutorialEventManager.OnTranscriptRecognition -= StartTextPanel;
            EventManager.OnAlienStoppedTalking -= HandleConversationFinished;
        }

        private void StartTextPanel()
        {
            transcriptPanel.SetActive(true);
            _waitingForConversationEnd = true;
        }

        private void HandleConversationFinished()
        {
            if (!_waitingForConversationEnd) return;
            _waitingForConversationEnd = false;

            StartCoroutine(AdvanceAfterDelay());
        }

        private IEnumerator AdvanceAfterDelay()
        {
            yield return new WaitForSeconds(delayAfterFinish);

            transcriptPanel.SetActive(false);
            TutorialEventManager.OnBarRecognition?.Invoke();
        }
    }
}