using UnityEngine;

namespace Tutorial
{
    public class OpenBoardListener : MonoBehaviour
    {
        public static bool IsBoardOpen { get; private set; }

        [SerializeField] private GameObject boardIndicatorPanel;
        [SerializeField] private GameObject boardPanel;

        private void Start()
        {
            IsBoardOpen = false;

            boardIndicatorPanel.SetActive(false);
            boardPanel.SetActive(false);
        }

        private void OnEnable()
        {
            TutorialEventManager.OnPressToBoard += OpenBoard;
            TutorialEventManager.OnPauseButtonIndicator += CloseBoardPanel;
        }

        private void OnDisable()
        {
            TutorialEventManager.OnPressToBoard -= OpenBoard;
            TutorialEventManager.OnPauseButtonIndicator -= CloseBoardPanel;

            IsBoardOpen = false;
        }

        private void OpenBoard()
        {
            IsBoardOpen = true;

            boardIndicatorPanel.SetActive(true);
            boardPanel.SetActive(true);
        }

        private void CloseBoardPanel()
        {
            IsBoardOpen = false;

            boardPanel.SetActive(false);
        }
    }
}