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
            // Ensure it is turned off by default when the game starts
            if (promptVisual != null)
            {
                promptVisual.SetActive(false);
            }
        }

        private void OnEnable()
        {
            EventManager.OnListenZoneTriggered += UpdateIndicator;
        }

        private void OnDisable()
        {
            EventManager.OnListenZoneTriggered -= UpdateIndicator;
        }

        private void UpdateIndicator(bool isInsideZone)
        {
            if (promptVisual != null)
            {
                // Activate the visual prompt if inside the zone, deactivate if outside
                promptVisual.SetActive(isInsideZone);
            }
        }
    }
}
