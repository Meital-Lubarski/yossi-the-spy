using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class BoardEndPanel : MonoBehaviour
{
    [SerializeField] private GameObject panelObject;
    [SerializeField] private Button mainMenuButton;
    [SerializeField] private string mainMenuSceneName = "MainMenuScene";

    public void TogglePanel(bool active)
    {
        panelObject.SetActive(active);

        if (active)
        {
            Time.timeScale = 0f;

            if (EventSystem.current != null && mainMenuButton != null)
            {
                EventSystem.current.SetSelectedGameObject(null);
                EventSystem.current.SetSelectedGameObject(mainMenuButton.gameObject);
            }
        }
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }
}