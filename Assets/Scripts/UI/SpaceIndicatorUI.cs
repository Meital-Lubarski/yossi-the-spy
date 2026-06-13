using Enemy;
using GeneralScripts;
using UnityEngine;

namespace UI
{
    public class SpaceIndicatorUI : MonoBehaviour
    {
        [Header("UI References")]
        [Tooltip("Drag the UI GameObject (Image/Text) that shows the 'Press Space' prompt here.")]
        [SerializeField] private GameObject promptVisual;

        private void Awake()
        {
            if (promptVisual != null)
            {
                promptVisual.SetActive(false);
            }
        }

        private void OnEnable()
        {
            EventManager.OnGroupZoneTriggered += UpdateIndicator;
        }

        private void OnDisable()
        {
            EventManager.OnGroupZoneTriggered -= UpdateIndicator;
        }

        private void UpdateIndicator(ListeningGroup group, bool isInsideZone)
        {
            if (promptVisual != null)
            {
                promptVisual.SetActive(isInsideZone);
            }
        }
    }
}
