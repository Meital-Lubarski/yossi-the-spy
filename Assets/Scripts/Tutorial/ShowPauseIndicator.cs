using System.Collections;
using UnityEngine;

namespace Tutorial
{
    public class ShowPauseIndicator : MonoBehaviour
    {
        [SerializeField] private GameObject pause;
        [SerializeField] private float delayBeforeHide = 5f;

        private void Awake()
        {
            pause.SetActive(false);
        }

        private void OnEnable()
        {
            TutorialEventManager.OnPauseButtonIndicator += ShowPausePanel;
        }

        private void OnDisable()
        {
            TutorialEventManager.OnPauseButtonIndicator -= ShowPausePanel;
        }

        private void ShowPausePanel()
        {
            pause.SetActive(true);
            TutorialEventManager.OnPauseIndicatorShown?.Invoke();
            StartCoroutine(HidePauseAndContinue());
        }

        private IEnumerator HidePauseAndContinue()
        {
            yield return new WaitForSeconds(delayBeforeHide);

            pause.SetActive(false);
            TutorialEventManager.OnCopRecognition?.Invoke();
        }
    }
}
