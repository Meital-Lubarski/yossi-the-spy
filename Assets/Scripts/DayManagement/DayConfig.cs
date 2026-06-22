using UnityEngine;

namespace DayManagement
{
    [System.Serializable]
    public struct DayConfig
    {
        [Header("Continuous Risk")]
        [Tooltip("Max listen time before getting caught")]
        public float maxContinuousListenTime;
        [Tooltip("The pace of increasing in suspicious while cleaning")]
        public float cooldownRate;
        
        [Header("Listening Groups")]
        [Tooltip("How many listening groups to spawn (1-3)")]
        [Range(1, 4)] public int numberOfGroups;
        [Tooltip("How many aliens per listening group (2-3)")]
        [Range(2, 3)] public int aliensPerGroup;
    }
}
