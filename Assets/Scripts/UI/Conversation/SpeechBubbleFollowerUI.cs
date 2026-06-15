using GeneralScripts;
using TMPro;
using UnityEngine;

namespace UI
{
    public class SpeechBubbleFollowerUI : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private RectTransform bubbleRect;
        [SerializeField] private GameObject bubbleVisual;
        [SerializeField] private TMP_Text bubbleText;

        [Header("Follow Settings")]
        [SerializeField] private Camera worldCamera;
        [SerializeField] private Vector3 worldOffset = Vector3.zero;

        private Transform currentTarget;

        private void Awake()
        {
            bubbleVisual.SetActive(false);

            if (worldCamera == null)
            {
                worldCamera = Camera.main;
            }
        }

        private void OnEnable()
        {
            EventManager.OnAlienStartedTalking += ShowBubble;
            EventManager.OnAlienStoppedTalking += HideBubble;
        }

        private void OnDisable()
        {
            EventManager.OnAlienStartedTalking -= ShowBubble;
            EventManager.OnAlienStoppedTalking -= HideBubble;
        }

        private void LateUpdate()
        {
            if (currentTarget == null || !bubbleVisual.activeSelf)
            {
                return;
            }

            Vector3 screenPosition = worldCamera.WorldToScreenPoint(currentTarget.position + worldOffset);
            bubbleRect.position = screenPosition;
        }

        private void ShowBubble(Transform target, string text, float duration)
        {
            currentTarget = target;
            bubbleText.text = text;
            bubbleVisual.SetActive(true);
        }

        private void HideBubble()
        {
            currentTarget = null;
            bubbleVisual.SetActive(false);
        }
    }
}