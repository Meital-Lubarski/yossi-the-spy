using System.Collections;
using UnityEngine;

namespace Tutorial
{
    public class ShowHearts : MonoBehaviour
    {
        [SerializeField] private GameObject hearts;
        [SerializeField] private GameObject heartsExpPanel;
        
        [SerializeField] private float delayAfterFinish = 4f;


        private void Awake()
        {
            hearts.SetActive(false);
            heartsExpPanel.SetActive(false);
        }
        private void OnEnable()
        {
            TutorialEventManager.OnCopRecognition += ShowHeartsPanel;
            TutorialEventManager.OnShowHearts += ShowHeartsExp;
        }

        private void OnDisable()
        {
            TutorialEventManager.OnCopRecognition -= ShowHeartsPanel;
            TutorialEventManager.OnShowHearts -= ShowHeartsExp;
        }

        private void ShowHeartsExp()
        {
            heartsExpPanel.SetActive(true);
           StartCoroutine(AdvanceAfterDelay());
        }

        private IEnumerator AdvanceAfterDelay()
        {
            yield return new WaitForSeconds(delayAfterFinish);
    
            heartsExpPanel.SetActive(false);
            TutorialEventManager.OnTutorialEnd?.Invoke();
        }
        private void ShowHeartsPanel()
        {
            hearts.SetActive(true);
        }
    }
}
