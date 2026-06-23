using System.Collections;
using Enemy;
using GeneralScripts;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Tutorial
{
    public class FinishedSentenceIndicator : MonoBehaviour
    {
        [Header("Settings")]
        [Tooltip("Time in seconds the player must press the movement keys continuously before the action triggers.")]
        [SerializeField] private float delayBeforeAction = 2f;

        [SerializeField] private GameObject transcriptPanel;
        
        private Coroutine _actionCoroutine;
        
        private void OnEnable()
        {
            TutorialEventManager.OnTranscriptRecognition += StartTextPanel;
        }

        private void OnDisable()
        {
            TutorialEventManager.OnTranscriptRecognition -= StartTextPanel;
        }

        private void StartTextPanel()
        {
            transcriptPanel.SetActive(true);
        }
/*
        private void HandleGroupZoneChanged(ListeningGroup group, bool entered)
        {
            _isInListenZone = entered;

            if (!entered && _actionCoroutine != null)
            {
                StopCoroutine(_actionCoroutine);
                _actionCoroutine = null;
            }
        }*/
        private IEnumerator WaitAndPerformAction()
        {
            yield return new WaitForSeconds(delayBeforeAction);
            
            transcriptPanel.SetActive(false);
            
            TutorialEventManager.OnBarRecognition?.Invoke();
        }
    }
}