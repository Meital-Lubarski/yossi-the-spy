using System.Collections;
using Enemy;
using UnityEngine;

namespace Tutorial
{
    public class EnterCopToScene : MonoBehaviour
    {
        [Header("Cop Settings")]
        [SerializeField] private Alien copPrefab;
        [SerializeField] private Transform startPoint;
        [SerializeField] private Transform targetPoint;

        [Header("UI Settings")]
        [SerializeField] private float delayAfterFinish = 4f;
        [SerializeField] private GameObject copBarPanel;
        
        private void OnEnable()
        {
            TutorialEventManager.OnCopRecognition += HandleCopEvent;
        }

        private void OnDisable()
        {
            TutorialEventManager.OnCopRecognition -= HandleCopEvent;
        }

        private void HandleCopEvent()
        {
            SpawnAndMoveCop();
            
            copBarPanel.SetActive(true);
            StartCoroutine(AdvanceAfterDelay());
        }

        private void SpawnAndMoveCop()
        {
            if (copPrefab == null || startPoint == null || targetPoint == null) return;

            Alien copInstance = Instantiate(copPrefab, startPoint.position, Quaternion.identity);
            
            copInstance.IsCop = true;
            copInstance.InitializeAsGroupMemberWalkIn(targetPoint, startPoint.position, null);
        }

        private IEnumerator AdvanceAfterDelay()
        {
            yield return new WaitForSeconds(delayAfterFinish);

            copBarPanel.SetActive(false);
            TutorialEventManager.OnShowHearts?.Invoke();
        }
    }
}