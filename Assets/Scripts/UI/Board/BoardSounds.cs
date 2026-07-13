using GeneralScripts;
using GeneralScripts.Sounds;
using TMPro;
using UnityEngine;

public class BoardSounds : MonoBehaviour
{
    [Header("General Board Dropdowns")]
    [SerializeField] private TMP_Dropdown[] boardDropdowns;

    [Header("Alien Dropdowns")]
    [SerializeField] private TMP_Dropdown[] alienDropdowns;

    [Header("Planet Dropdowns")]
    [SerializeField] private TMP_Dropdown[] planetDropdowns;

    [Header("Board SFX")]
    [SerializeField] private AudioClip dropdownChangedClip;
    [SerializeField] private AudioClip alienSelectedClip;
    [SerializeField] private AudioClip planetSelectedClip;
    [SerializeField] private AudioClip bombReadyClip;
    [SerializeField] private AudioClip bombPressedClip;
    [SerializeField] private AudioClip wrongBombPressedClip;

    [Header("Settings")]
    [SerializeField] private float sfxVolume = 1f;

    private bool hasFinishedInitialSetup = false;
    private bool isRegistered = false;
    private bool isBoardAudioActive = false;

    private void OnEnable()
    {
        RegisterDropdowns();

        hasFinishedInitialSetup = true;
    }

    private void OnDisable()
    {
        CloseBoardAudio();

        UnregisterDropdowns();

        hasFinishedInitialSetup = false;
    }

    public void OpenBoardAudio()
    {
        if (isBoardAudioActive)
            return;

        isBoardAudioActive = true;
        EventManager.OnBoardOpened?.Invoke();
    }

    public void CloseBoardAudio()
    {
        if (!isBoardAudioActive)
            return;

        isBoardAudioActive = false;
        EventManager.OnBoardClosed?.Invoke();
    }

    private void RegisterDropdowns()
    {
        if (isRegistered)
            return;

        if (boardDropdowns != null)
        {
            foreach (TMP_Dropdown dropdown in boardDropdowns)
            {
                if (dropdown != null)
                {
                    dropdown.onValueChanged.AddListener(HandleGeneralDropdownChanged);
                }
            }
        }

        if (alienDropdowns != null)
        {
            foreach (TMP_Dropdown dropdown in alienDropdowns)
            {
                if (dropdown != null)
                {
                    dropdown.onValueChanged.AddListener(HandleAlienDropdownChanged);
                }
            }
        }

        if (planetDropdowns != null)
        {
            foreach (TMP_Dropdown dropdown in planetDropdowns)
            {
                if (dropdown != null)
                {
                    dropdown.onValueChanged.AddListener(HandlePlanetDropdownChanged);
                }
            }
        }

        isRegistered = true;
    }

    private void UnregisterDropdowns()
    {
        if (!isRegistered)
            return;

        if (boardDropdowns != null)
        {
            foreach (TMP_Dropdown dropdown in boardDropdowns)
            {
                if (dropdown != null)
                {
                    dropdown.onValueChanged.RemoveListener(HandleGeneralDropdownChanged);
                }
            }
        }

        if (alienDropdowns != null)
        {
            foreach (TMP_Dropdown dropdown in alienDropdowns)
            {
                if (dropdown != null)
                {
                    dropdown.onValueChanged.RemoveListener(HandleAlienDropdownChanged);
                }
            }
        }

        if (planetDropdowns != null)
        {
            foreach (TMP_Dropdown dropdown in planetDropdowns)
            {
                if (dropdown != null)
                {
                    dropdown.onValueChanged.RemoveListener(HandlePlanetDropdownChanged);
                }
            }
        }

        isRegistered = false;
    }

    private void HandleGeneralDropdownChanged(int value)
    {
        if (!hasFinishedInitialSetup)
            return;

        PlayBoardSfx(dropdownChangedClip);
    }

    private void HandleAlienDropdownChanged(int value)
    {
        if (!hasFinishedInitialSetup)
            return;

        PlayBoardSfx(alienSelectedClip);
    }

    private void HandlePlanetDropdownChanged(int value)
    {
        if (!hasFinishedInitialSetup)
            return;

        PlayBoardSfx(planetSelectedClip);
    }

    public void PlayBombReadySound()
    {
        PlayBoardSfx(bombReadyClip);
    }

    public void PlayWrongBombPressedSound()
    {
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.StopCurrentBGM();
        }

        PlayBoardSfx(wrongBombPressedClip);
    }
    public void PlayBombPressedSound()
    {
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.StopCurrentBGM();
        }

        PlayBoardSfx(bombPressedClip);
    }

    private void PlayBoardSfx(AudioClip clip)
    {
        if (clip == null)
            return;

        if (SoundManager.Instance == null)
            return;

        SoundManager.Instance.PlaySoundFXClip(clip, transform, Mathf.Clamp01(sfxVolume));
    }
}