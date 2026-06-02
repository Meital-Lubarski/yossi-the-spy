using UnityEngine;
using UnityEngine.UI;
using GeneralScripts;

public class MainMenuPanel : MonoBehaviour
{
    [SerializeField] private GameObject panelObject;
    [SerializeField] private Button startButton;

    private void OnEnable()
    {
        startButton.onClick.AddListener(StartGame);
    }

    private void OnDisable()
    {
        startButton.onClick.RemoveListener(StartGame);
    }

    public void TogglePanel(bool active)
    {
        panelObject.SetActive(active);
    }

    private void StartGame()
    {
        EventManager.OnGameStarted?.Invoke();
    }
}