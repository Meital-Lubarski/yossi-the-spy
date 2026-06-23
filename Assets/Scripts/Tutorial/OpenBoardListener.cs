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
            boardIndicatorPanel.SetActive(true);
            boardPanel.SetActive(true);
        }
        private void OnDisable()
        {
            TutorialEventManager.OnPressToBoard += OpenBoard;
        }

        private void OnEnable()
        {
            TutorialEventManager.OnPressToBoard -= OpenBoard;
        }

        private void OpenBoard()
        {
            boardIndicatorPanel.SetActive(true);
            boardPanel.SetActive(true);
        }
    }
}
