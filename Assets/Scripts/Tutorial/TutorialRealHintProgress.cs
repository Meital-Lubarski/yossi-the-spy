using DayManagement;
using Enemy;
using GeneralScripts;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Tutorial
{
    public class TutorialRealHintProgress : MonoBehaviour
    {
        [Header("Real Hint Conversation")]
        [SerializeField] private AlienConversation tutorialRealConversation;

        [Header("Settings")]
        [SerializeField] private bool resetCluesOnStart = true;

        private bool isConversationPlaying = false;
        private int lastAdvancedHintIndex = -1;

        private void Start()
        {
            if (resetCluesOnStart)
            {
                DayState.cluesCollected = 0;
                lastAdvancedHintIndex = -1;
            }

            if (tutorialRealConversation != null)
            {
                tutorialRealConversation.ResetConversationState();
            }

            Debug.Log("TutorialRealHintProgress Start. cluesCollected = " + DayState.cluesCollected);
        }

        private void OnEnable()
        {
            EventManager.OnAlienStoppedTalking += HandleAlienStoppedTalking;
        }

        private void OnDisable()
        {
            EventManager.OnAlienStoppedTalking -= HandleAlienStoppedTalking;
        }

        private void Update()
        {
            if (tutorialRealConversation == null)
                return;

            if (Keyboard.current == null)
                return;

            if (isConversationPlaying)
                return;
            
            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                StartCurrentRealHint();
            }
        }

        private void StartCurrentRealHint()
        {
            if (tutorialRealConversation == null)
                return;

            Debug.Log("Starting tutorial hint. cluesCollected = " + DayState.cluesCollected);

            isConversationPlaying = true;
            
            tutorialRealConversation.ResetConversationState();

            tutorialRealConversation.StartConversation();
        }

        private void HandleAlienStoppedTalking()
        {
            if (tutorialRealConversation == null)
                return;

            if (!isConversationPlaying)
                return;

            if (!tutorialRealConversation.IsFinished)
                return;

            int currentHintIndex = tutorialRealConversation.CurrentRealHintIndex;

            if (currentHintIndex < 0)
            {
                Debug.LogWarning("TutorialRealHintProgress: CurrentRealHintIndex is -1. Make sure Choose Line By Collected Clues is enabled.");
                isConversationPlaying = false;
                return;
            }

            if (currentHintIndex != lastAdvancedHintIndex)
            {
                lastAdvancedHintIndex = currentHintIndex;

                DayState.cluesCollected = currentHintIndex + 1;

                Debug.Log("Tutorial real hint advanced. cluesCollected = " + DayState.cluesCollected);
            }
            else
            {
                Debug.Log("TutorialRealHintProgress: hint was already advanced. index = " + currentHintIndex);
            }

            isConversationPlaying = false;

            
            tutorialRealConversation.ResetConversationState();

            Debug.Log("TutorialRealHintProgress: ready for next Space press.");
        }
    }
}