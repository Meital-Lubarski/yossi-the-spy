using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

namespace Tutorial
{
    public class ActivateSuspiciousBar : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private float delayAfterFinish = 5f;
        [SerializeField] private float warningPanelVisibleTime = 3f;

        [Header("UI")]
        [SerializeField] private GameObject suspiciousBarPanel;
        [SerializeField] private GameObject suspiciousWarningPanel;
        [SerializeField] private Slider suspiciousSlider;

        [Header("Suspicion Demo")]
        [SerializeField] private float increaseSpeed = 0.5f;
        [SerializeField] private float decreaseSpeed = 0.25f;

        private bool isBarActive = false;
        private bool wasBarIntroduced = false;
        private Coroutine advanceCoroutine;
        private Coroutine hideWarningCoroutine;

        private void Start()
        {
            isBarActive = false;
            wasBarIntroduced = false;

            if (suspiciousSlider != null)
                suspiciousSlider.normalizedValue = 0f;

            if (suspiciousBarPanel != null)
                suspiciousBarPanel.SetActive(false);

            if (suspiciousWarningPanel != null)
                suspiciousWarningPanel.SetActive(false);
        }

        private void OnEnable()
        {
            TutorialEventManager.OnBarRecognition += StartTextPanel;
        }

        private void OnDisable()
        {
            TutorialEventManager.OnBarRecognition -= StartTextPanel;

            if (advanceCoroutine != null)
            {
                StopCoroutine(advanceCoroutine);
                advanceCoroutine = null;
            }

            if (hideWarningCoroutine != null)
            {
                StopCoroutine(hideWarningCoroutine);
                hideWarningCoroutine = null;
            }
        }

        private void Update()
        {
            if (!isBarActive || suspiciousSlider == null)
                return;

            bool isPressingSpace =
                Keyboard.current != null &&
                Keyboard.current.spaceKey.isPressed;

            if (isPressingSpace)
            {
                suspiciousSlider.normalizedValue += increaseSpeed * Time.deltaTime;
            }
            else
            {
                suspiciousSlider.normalizedValue -= decreaseSpeed * Time.deltaTime;
            }

            suspiciousSlider.normalizedValue = Mathf.Clamp01(suspiciousSlider.normalizedValue);
        }

        private void StartTextPanel()
        {
            if (wasBarIntroduced)
                return;

            wasBarIntroduced = true;

            if (suspiciousBarPanel != null)
                suspiciousBarPanel.SetActive(true);

            if (suspiciousWarningPanel != null)
                suspiciousWarningPanel.SetActive(true);

            if (suspiciousSlider != null)
                suspiciousSlider.normalizedValue = 0f;

            isBarActive = true;

            hideWarningCoroutine = StartCoroutine(HideWarningPanelAfterDelay());
            advanceCoroutine = StartCoroutine(AdvanceAfterDelay());
        }

        private IEnumerator HideWarningPanelAfterDelay()
        {
            yield return new WaitForSeconds(warningPanelVisibleTime);

            if (suspiciousWarningPanel != null)
                suspiciousWarningPanel.SetActive(false);

            hideWarningCoroutine = null;
        }

        private IEnumerator AdvanceAfterDelay()
        {
            yield return new WaitForSeconds(delayAfterFinish);

            if (suspiciousWarningPanel != null)
                suspiciousWarningPanel.SetActive(false);

            TutorialEventManager.OnPressToBoard?.Invoke();

            advanceCoroutine = null;
        }
    }
}