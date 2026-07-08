using UnityEngine;
using UnityEngine.UI;
using GeneralScripts;

public class GameOverPanel : MonoBehaviour
{
    [SerializeField] private GameObject panelObject;
    [SerializeField] private Button mainMenuButton;

    private void OnEnable()
    {
        if (mainMenuButton != null)
            mainMenuButton.onClick.AddListener(ReturnToMainMenu);
    }

    private void OnDisable()
    {
        if (mainMenuButton != null)
            mainMenuButton.onClick.RemoveListener(ReturnToMainMenu);
    }

    public void TogglePanel(bool active)
    {
        if (panelObject != null)
            panelObject.SetActive(active);
    }

    private void ReturnToMainMenu()
    {
        EventManager.OnReturnToMainMenu?.Invoke();
    }
}