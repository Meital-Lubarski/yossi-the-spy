using System;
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
    }
}
