using UnityEngine;
using UnityEngine.UI;
using GeneralScripts;

public class GameOverPanel : MonoBehaviour
{
    [SerializeField] private GameObject panelObject;
    [SerializeField] private Button mainMenuButton;

    private void OnEnable()
    {
        mainMenuButton.onClick.AddListener(ReturnToMainMenu);
    }

    private void OnDisable()
    {
        mainMenuButton.onClick.RemoveListener(ReturnToMainMenu);
    }

    public void TogglePanel(bool active)
    {
        panelObject.SetActive(active);
    }

    private void ReturnToMainMenu()
    {
        EventManager.OnReturnToMainMenu?.Invoke();
    }
}