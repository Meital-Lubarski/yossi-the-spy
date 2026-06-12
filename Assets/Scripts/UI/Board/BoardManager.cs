using DayManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace UI.Board
{
    public class BoardManager : MonoBehaviour
    {
        [SerializeField] private GameObject[] clues;

        private int currentClues = 0;

        private void Start()
        {
            currentClues = DayState.cluesCollected;
            ShowBoard(currentClues);
        }

        private void Update()
        {
            if (Keyboard.current == null)
            {
                return;
            }

            // Cheat: add clue
            if (Keyboard.current.digit1Key.wasPressedThisFrame)
            {
                if (currentClues < clues.Length)
                {
                    currentClues++;
                    ShowBoard(currentClues);

                    Debug.Log($"Cheat: clue {currentClues} revealed");
                }
            }

            // Cheat: reset board visually
            if (Keyboard.current.rKey.wasPressedThisFrame)
            {
                currentClues = DayState.cluesCollected;
                ShowBoard(currentClues);
                
                Debug.Log("Board reset");
            }
        }

        private void ShowBoard(int clueCount)
        {
            for (int i = 0; i < clues.Length; i++)
            {
                clues[i].SetActive(i < clueCount);
            }
        }
    }
}