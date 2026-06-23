using System.Collections;
using GeneralScripts;
using UnityEngine;

namespace Tutorial
{
    public class ActivateSuspiciousBar : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private float delayAfterFinish = 5f;

        [SerializeField] private GameObject suspiciousBarPanel;
        
        private void OnEnable()
        {
            TutorialEventManager.OnBarRecognition += StartTextPanel;
        }

        private void OnDisable()
        {
            TutorialEventManager.OnBarRecognition -= StartTextPanel;
        }

        private void StartTextPanel()
        {
            suspiciousBarPanel.SetActive(true);
            StartCoroutine(AdvanceAfterDelay());
        }

        private IEnumerator AdvanceAfterDelay()
        {
            yield return new WaitForSeconds(delayAfterFinish);

            suspiciousBarPanel.SetActive(false);
            TutorialEventManager.OnCopRecognition?.Invoke();
        }
    }
}
