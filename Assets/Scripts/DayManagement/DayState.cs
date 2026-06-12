namespace DayManagement
{
    public class DayState
    {
        public static int currentDayNumber = 1;
        public static int cluesCollected = 0;
        public static bool isReturningToGame = false;

        public static void ResetState()
        {
            currentDayNumber = 1;
            cluesCollected = 0;
        }
    }
}