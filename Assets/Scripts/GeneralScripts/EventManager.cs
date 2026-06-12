using System;
using DayManagement;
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
        public static Action OnSuspicionWarningStarted;
        //Enemy is currently looking
        public static Action OnSuspicionLookingStarted;
        // Safe again
        public static Action OnSuspicionWarningEnded;
        
        //Day Management
        public static Action<DayConfig> OnDayStarted;
        public static Action OnPassMaxDays;
        
        // Add this line inside your EventManager class:
        public static Action<bool> OnListenZoneTriggered; // true = inside zone, false = outside zone
        
        public static Action<Transform> OnEnemyStartedTalking;
        
        //events for transition between doors
        public static Action<Transform> OnTeleport;
        
        // --- UI & Game State Navigation Events ---
        // These are required by UIManager, MainMenuPanel, PauseMenuPanel, and GameOverPanel
        public static Action OnGameStarted;       // Triggered when clicking Start in Main Menu
        public static Action OnGamePaused;        // Triggered when entering pause state
        public static Action OnGameResumed;       // Triggered when resuming from pause state
        public static Action OnAllCluesCollected; // Triggered on final victory (e.g., 5 clues collected)
        public static Action OnGameOver;          // Triggered on final loss (e.g., max days passed)
        public static Action OnReturnToMainMenu;  // Triggered when returning to the Main Menu
        public static Action OnNextDayRequested;
        
        public static Action ResetGame;
        //Conversations
        public static Action<Transform, string> OnAlienStartedTalking;
        public static Action OnAlienStoppedTalking;
    }
    
}
