using System;
using UnityEngine;

namespace Tutorial
{
    public class OpenBoardListener : MonoBehaviour
    {
        [SerializeField] private GameObject boardIndicatorPanel;
        [SerializeField] private GameObject boardPanel;

        private void Start()
        {
            boardIndicatorPanel.SetActive(false);
            boardPanel.SetActive(false);
        }
        private void OnEnable()
        {
            TutorialEventManager.OnPressToBoard += OpenBoard;
            TutorialEventManager.OnCopRecognition += CloseBoardPanel;
        }
        private void OnDisable()
        {
            TutorialEventManager.OnPressToBoard -= OpenBoard;
            TutorialEventManager.OnCopRecognition -= CloseBoardPanel;
        }


        private void OpenBoard()
        {
            boardIndicatorPanel.SetActive(true);
            boardPanel.SetActive(true);
        }

        private void CloseBoardPanel()
        {
            boardPanel.SetActive(false);
        }
    }
}
