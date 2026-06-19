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
        public static Action<float> OnContinuousRiskUpdated;

        // Core Game Events
        public static Action OnListenComplete;
        public static Action OnCleanerCaught;

        // Random Suspicion Events
        public static Action<float> OnSuspicionWarningStarted;
        public static Action OnSuspicionLookingStarted;
        public static Action OnSuspicionWarningEnded;

        // Day Management
        public static Action<DayConfig> OnDayStarted;

        // Strikes
        public static Action<int> OnStrikeAdded;

        // Listening Zone (legacy single-target)
        public static Action<bool> OnListenZoneTriggered;

        // Group Listening System
        public static Action<ListeningGroup, bool> OnGroupZoneTriggered;
        public static Action OnConfusingHintCompleted;

        public static Action<Transform> OnEnemyStartedTalking;

        // Transition between doors
        public static Action<Transform> OnTeleport;

        // UI & Game State Navigation Events
        public static Action OnIntroFinished;
        public static Action OnGameStarted;
        public static Action OnGamePaused;
        public static Action OnGameResumed;
        public static Action OnAllCluesCollected;
        public static Action OnCaughtGameOver;
        public static Action OnGameOver;
        public static Action OnReturnToMainMenu;
        public static Action ResetGame;

        // Board Overlay
        public static Action OnBoardOpened;
        public static Action OnBoardClosed;

        // Conversations
        public static Action<Transform, string, float> OnAlienStartedTalking;
        public static Action OnAlienStoppedTalking;
    }
}
