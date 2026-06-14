using GeneralScripts;
using UnityEngine;
using UnityEngine.UI;

namespace Enemy
{
    public class EnemySuspiciousTest : MonoBehaviour
    {
        [SerializeField] private RawImage enemyRenderer; 
    
        [Header("Colors")]
        [SerializeField] private Color relaxedColor = Color.yellow;
        [SerializeField] private Color warningColor = new Color(1f, 0.5f, 0f); // Orange for warning
        [SerializeField] private Color suspiciousColor = Color.red; // Red for actually looking

        private bool _isDoingRandomSuspicion = false;
        private void OnEnable()
        {
            EventManager.OnContinuousRiskUpdated += HandleContinuousRisk;
        
            EventManager.OnSuspicionWarningStarted += HandleWarningStarted;
            EventManager.OnSuspicionLookingStarted += HandleLookingStarted; // NEW
            EventManager.OnSuspicionWarningEnded += HandleWarningEnded;
        }

        private void OnDisable()
        {
            EventManager.OnContinuousRiskUpdated -= HandleContinuousRisk;
        
            EventManager.OnSuspicionWarningStarted -= HandleWarningStarted;
            EventManager.OnSuspicionLookingStarted -= HandleLookingStarted; // NEW
            EventManager.OnSuspicionWarningEnded -= HandleWarningEnded;
        }

        private void HandleContinuousRisk(float normalizedRisk)
        {
            if (_isDoingRandomSuspicion) return;
            // Optional: you can change this to Lerp between relaxed and warning color if you want!
            if (enemyRenderer != null)
            {
                enemyRenderer.color = Color.Lerp(relaxedColor, suspiciousColor, normalizedRisk);
            }
        }

        private void HandleWarningStarted()
        {
            if (enemyRenderer != null)
            {
                // Set to Orange (Reaction time phase)
                enemyRenderer.color = warningColor;
            }
        }

        //Handle when the enemy is actively looking
        private void HandleLookingStarted()
        {
            if (enemyRenderer != null)
            {
                // Set to Red (Must not listen phase)
                enemyRenderer.color = suspiciousColor;
            }
        }

        private void HandleWarningEnded()
        {
            if (enemyRenderer != null)
            {
                // Back to Yellow (Safe phase)
                enemyRenderer.color = relaxedColor;
            }
        }
    }
}