using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class IntroSceneController : MonoBehaviour
{
    [SerializeField] private GameObject introScreen1;
    [SerializeField] private GameObject introScreen2;
    [SerializeField] private string mainMenuSceneName = "MainMenuScene";

    private int _currentScreen = 0;

    private void Start()
    {
        introScreen1.SetActive(true);
        introScreen2.SetActive(false);
    }

    private void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current.enterKey.wasPressedThisFrame)
        {
            Advance();
        }
    }

    private void Advance()
    {
        if (_currentScreen == 0)
        {
            _currentScreen = 1;
            introScreen1.SetActive(false);
            introScreen2.SetActive(true);
        }
        else
        {
            SceneManager.LoadScene(mainMenuSceneName);
        }
    }
}