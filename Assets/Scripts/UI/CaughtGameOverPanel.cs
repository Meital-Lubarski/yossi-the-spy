using GeneralScripts;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UI
{
    public class CaughtGameOverPanel : MonoBehaviour
    {
        [SerializeField] private GameObject panelObject;
        [SerializeField] private Button mainMenuButton;

        private void Awake()
        {
            if (panelObject != null)
                panelObject.SetActive(false);
        }

        private void OnEnable()
        {
            EventManager.OnCaughtGameOver += ShowPanel;

            if (mainMenuButton != null)
                mainMenuButton.onClick.AddListener(ReturnToMainMenu);
        }

        private void OnDisable()
        {
            EventManager.OnCaughtGameOver -= ShowPanel;

            if (mainMenuButton != null)
                mainMenuButton.onClick.RemoveListener(ReturnToMainMenu);
        }

        private void ShowPanel()
        {
            Time.timeScale = 0f;

            if (panelObject == null)
                return;

            panelObject.SetActive(true);

            if (EventSystem.current != null && mainMenuButton != null)
            {
                EventSystem.current.SetSelectedGameObject(null);
                EventSystem.current.SetSelectedGameObject(mainMenuButton.gameObject);
            }
        }

        private void ReturnToMainMenu()
        {
            Time.timeScale = 1f;
            EventManager.OnReturnToMainMenu?.Invoke();
        }
    }
}