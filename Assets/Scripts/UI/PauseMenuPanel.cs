using UnityEngine;
using UnityEngine.UI;
using GeneralScripts;
using UnityEngine.EventSystems;

public class PauseMenuPanel : MonoBehaviour
{
    [SerializeField] private GameObject panelObject;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button mainMenuButton;

    private void OnEnable()
    {
        resumeButton.onClick.AddListener(ResumeGame);
        mainMenuButton.onClick.AddListener(ReturnToMainMenu);
    }

    private void OnDisable()
    {
        resumeButton.onClick.RemoveListener(ResumeGame);
        mainMenuButton.onClick.RemoveListener(ReturnToMainMenu);
    }

    public void TogglePanel(bool active)
    {
        if (active)
        {
            EventSystem.current.SetSelectedGameObject(resumeButton.gameObject);
        }
        panelObject.SetActive(active);
    }

    private void ResumeGame()
    {
        EventManager.OnGameResumed?.Invoke();
    }

    private void ReturnToMainMenu()
    {
        EventManager.OnReturnToMainMenu?.Invoke();
    }
}