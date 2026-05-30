using System;
using GeneralScripts;
using UnityEngine;

public class EnemySuspiciousTest : MonoBehaviour
{
    [SerializeField] private SpriteRenderer enemyRenderer; 
    
    [SerializeField] private Color relaxedColor = Color.yellow;
    [SerializeField] private Color suspiciousColor = Color.red;

    private void OnEnable()
    {
        EventManager.OnContinuousRiskUpdated += HandleContinuousRisk;
        
        EventManager.OnSuspicionWarningStarted += HandleWarningStarted;
        EventManager.OnSuspicionWarningEnded += HandleWarningEnded;
    }

    private void OnDisable()
    {
        EventManager.OnContinuousRiskUpdated -= HandleContinuousRisk;
        
        EventManager.OnSuspicionWarningStarted -= HandleWarningStarted;
        EventManager.OnSuspicionWarningEnded -= HandleWarningEnded;
    }

    private void HandleContinuousRisk(float normalizedRisk)
    {
        if (enemyRenderer != null)
        {
            enemyRenderer.color = Color.Lerp(relaxedColor, suspiciousColor, normalizedRisk);
        }
    }

    private void HandleWarningStarted()
    {
        if (enemyRenderer != null)
        {
            enemyRenderer.color = suspiciousColor;
        }
    }

    private void HandleWarningEnded()
    {
        if (enemyRenderer != null)
        {
            enemyRenderer.color = relaxedColor;
        }
    }
}
