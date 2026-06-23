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
        [SerializeField] private ListeningGroup tutorialGroup;
        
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
            // מחכים פריים אחד כדי לתת ל-ListeningGroup זמן להתאפס ולכבות את הטריגר
            yield return null;

            var listenZone = tutorialGroup.GetComponentInChildren<GroupListenZone>(true);
            
            if (listenZone != null)
            {
                // מחכים *רק* עד שהטריגר נדלק חזרה (וזה קורה כשהאחרון מגיע)
                while (!listenZone.gameObject.activeInHierarchy)
                {
                    yield return null;
                }

                // הקבוצה הגיעה! מפעילים את האירוע
                TutorialEventManager.OnSpaceRecognition?.Invoke();
            }
            else
            {
                Debug.LogError("AlienWalkIn: Could not find GroupListenZone in the tutorialGroup!");
            }
        }
    }
}