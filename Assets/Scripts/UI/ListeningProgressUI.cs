using GeneralScripts;
using UnityEngine;
using UnityEngine.UI;

public class ListeningProgressUI : MonoBehaviour
{
    [SerializeField] private Slider listeningProgressBar;

    private void OnEnable()
    {
        EventManager.OnProgressUpdated += UpdateProgressBar;
        EventManager.OnListenComplete += ResetProgressBar;
        EventManager.OnDayFailed += ResetProgressBar;
        EventManager.OnCleanerCaught += ResetProgressBar;
    }

    private void OnDisable()
    {
        EventManager.OnProgressUpdated -= UpdateProgressBar;
        EventManager.OnListenComplete -= ResetProgressBar;
        EventManager.OnDayFailed -= ResetProgressBar;
        EventManager.OnCleanerCaught -= ResetProgressBar;
    }

    private void Start()
    {
        ResetProgressBar();
    }

    private void UpdateProgressBar(float progress)
    {
        listeningProgressBar.value = Mathf.Clamp01(progress);
    }

    private void ResetProgressBar()
    {
        listeningProgressBar.value = 0f;
    }
}