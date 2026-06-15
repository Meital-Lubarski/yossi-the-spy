using System;
using DayManagement;
using Enemy;
using UnityEngine;

namespace GeneralScripts
{
    public static class EventManager
    {
        public static Action<bool> OnListenStateChanged; // true = listening, false = cleaning

        // Progress Events (Values between 0 and 1)
        public static Action<float> OnProgressUpdated;
        public static Action<float> OnContinuousRiskUpdated;
        public static Action<float> OnDayTimeUpdated;

        // Core Game Events
        public static Action OnListenComplete; // Finished required listening for the day
        public static Action OnCleanerCaught; // Caught by over-listening or random suspicion
        public static Action OnDayFailed; // Day ended before gathering enough clues

        // Random Suspicion Events
        public static Action<float> OnSuspicionWarningStarted;
        public static Action OnSuspicionLookingStarted;
        public static Action OnSuspicionWarningEnded;

        // Day Management
        public static Action<DayConfig> OnDayStarted;
        public static Action OnPassMaxDays;

        // Listening Zone (legacy single-target)
        public static Action<bool> OnListenZoneTriggered;

        // Group Listening System
        public static Action<ListeningGroup, bool> OnGroupZoneTriggered;
        public static Action OnConfusingHintCompleted;

        public static Action<Transform> OnEnemyStartedTalking;

        // Transition between doors
        public static Action<Transform> OnTeleport;

        // UI & Game State Navigation Events
        public static Action OnGameStarted;
        public static Action OnGamePaused;
        public static Action OnGameResumed;
        public static Action OnAllCluesCollected;
        public static Action OnGameOver;
        public static Action OnReturnToMainMenu;
        public static Action OnNextDayRequested;

        public static Action ResetGame;

        // Conversations
        public static Action<Transform, string, float> OnAlienStartedTalking;
        public static Action OnAlienStoppedTalking;
    }
}
