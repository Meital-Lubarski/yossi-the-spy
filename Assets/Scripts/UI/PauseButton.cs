using UnityEngine;
using UnityEngine.UI;
using GeneralScripts;

public class PauseButton : MonoBehaviour
{
    [SerializeField] private Button pauseButton;

    private void OnEnable()
    {
        pauseButton.onClick.AddListener(PauseGame);
    }

    private void OnDisable()
    {
        pauseButton.onClick.RemoveListener(PauseGame);
    }

    private void PauseGame()
    {
        EventManager.OnGamePaused?.Invoke();
    }
}