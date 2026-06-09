using UnityEngine;
using UnityEngine.InputSystem;

public class BoardManager : MonoBehaviour
{
    [SerializeField] private GameObject[] clues;

    private int currentClues = 0;

    private void Start()
    {
        ShowBoard(0);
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

        // Cheat: reset board
        if (Keyboard.current.rKey.wasPressedThisFrame)
        {
            currentClues = 0;
            ShowBoard(0);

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