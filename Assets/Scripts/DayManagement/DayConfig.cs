using UnityEngine;

namespace DayManagement
{
    [System.Serializable]
    public struct DayConfig
    {
        [Header("Progress & Day Limit")]
        public float totalDayTime;
        [Tooltip("How long does it need to get a hint in a certain day")]
        public float requiredListeningTime;

        [Header("Continuous Risk")]
        [Tooltip("Max listen time before getting caught")]
        public float maxContinuousListenTime;
        [Tooltip("The pace of increasing in suspicious while cleaning")]
        public float cooldownRate;

        [Header("Random Suspicion")]
        public float minSuspicionInterval;
        public float maxSuspicionInterval;
        [Tooltip("How long does the player need to unpress space before getting caught")]
        public float reactionTime;

        [Tooltip("How long the enemy stares. If player listens during this time, they get caught.")]
        public float lookingTime;
        [Tooltip("Grace period if you accidentally tap while they are looking")]
        public float mistakeGracePeriod;

        [Header("Listening Groups")]
        [Tooltip("How many listening groups to spawn this day (1-3)")]
        [Range(1, 3)] public int numberOfGroups;
        [Tooltip("How many aliens per listening group (2-3)")]
        [Range(2, 3)] public int aliensPerGroup;
    }
}