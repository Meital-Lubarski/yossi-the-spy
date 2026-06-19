namespace DayManagement
{
    public class DayState
    {
        public static int cluesCollected = 0;
        public static int strikes = 0;
        public static bool isReturningToGame = false;

        public static void ResetState()
        {
            cluesCollected = 0;
            strikes = 0;
        }
    }
}
