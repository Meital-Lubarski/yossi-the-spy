using GeneralScripts;
using UnityEngine;

public class CaughtGameOverMusicPlayer : MonoBehaviour
{
    private void OnEnable()
    {
        EventManager.OnCaughtGameOver += PlayCaughtGameOverMusic;
    }

    private void OnDisable()
    {
        EventManager.OnCaughtGameOver -= PlayCaughtGameOverMusic;
    }

    private void PlayCaughtGameOverMusic()
    {
        if (SoundManager.Instance == null)
        {
            Debug.LogWarning("CaughtGameOverMusicPlayer: SoundManager.Instance is missing.");
            return;
        }

        SoundManager.Instance.PlayGameOverMusicFromResultPanel();
    }
}