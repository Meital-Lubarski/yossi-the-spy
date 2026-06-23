using System;
using System.Collections;
using Enemy;
using UnityEngine;

namespace Tutorial
{
    public class AlienWalkIn : MonoBehaviour
    {
        [Header("Locations")]
        [Tooltip("The point where the aliens spawn")]
        [SerializeField] private Transform entryPoint;
        
        [Header("Listening Group Integration")]
        [Tooltip("גררי לכאן את ה-ListeningGroup שהכנת עבור הטוטוריאל")]
        [SerializeField] private ListeningGroup tutorialGroup;
        
        [Tooltip("גררי לכאן את השיחה שהם אמורים לנהל")]
        [SerializeField] private AlienConversation tutorialConversation;

        private bool _hasTriggered = false;

        private void OnEnable()
        {
            TutorialEventManager.OnInsertAliens += TriggerWalkIn;
        }

        private void OnDisable()
        {
            TutorialEventManager.OnInsertAliens -= TriggerWalkIn;
        }
        
        private void TriggerWalkIn()
        {
            if (_hasTriggered) return;
            _hasTriggered = true; 

            if (tutorialGroup == null) return;

            tutorialGroup.InitializeWalkIn(true, tutorialConversation);

            int count = tutorialGroup.GetIdlePositionCount();
            for (int i = 0; i < count; i++)
            {
                Alien alien = AlienPool.Instance.Get();
                tutorialGroup.AssignAlienWalkIn(alien, i, entryPoint.position);
            }

            StartCoroutine(WaitForGroupToArrive());
        }

        private IEnumerator WaitForGroupToArrive()
        {
            yield return new WaitForSeconds(0.5f);

            var listenZone = tutorialGroup.GetComponentInChildren<GroupListenZone>(true);
            
            if (listenZone != null)
            {
                while (!listenZone.gameObject.activeInHierarchy)
                {
                    yield return null;
                }
            }
            else
            {
                yield return new WaitForSeconds(3f);
            }

            TutorialEventManager.OnSpaceRecognition?.Invoke();
        }
    }
}