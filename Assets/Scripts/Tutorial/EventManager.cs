using System;

namespace Tutorial
{
    public static class TutorialEventManager
    {
        public static Action OnTutorialStart;
        public static Action OnPlayerMoved;
        public static Action OnInsertAliens;
        public static Action OnSpaceRecognition;
        public static Action OnTranscriptRecognition;
        public static Action OnBarRecognition;
        public static Action OnPressToBoard;
        public static Action ToggleOptionsInBar;
        public static Action OnBoardOpened;
        public static Action OnPauseButtonIndicator;
        public static Action OnPauseIndicatorShown;
        public static Action OnCopRecognition;
        public static Action OnShowHearts;
        public static Action OnTutorialEnd;
    }
}
