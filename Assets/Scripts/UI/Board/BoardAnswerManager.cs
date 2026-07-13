using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class BoardAnswerManager : MonoBehaviour
{
    [Header("All Board Dropdowns")]
    [SerializeField] private TMP_Dropdown[] allDropdowns;

    [Header("Right Column - Target Planet Dropdowns")]
    [SerializeField] private TMP_Dropdown[] targetPlanetDropdowns;

    [Header("Home Planet Names By Row")]
    [SerializeField] private string[] homePlanetNames;

    [Header("Correct Answer")]
    [SerializeField] private int correctHomePlanetRow = 1;

    [Header("Empty Option")]
    [SerializeField] private int emptyOptionIndex = 0;

    [Header("Earth Option")]
    [SerializeField] private int earthOptionIndex = 3;

    [Header("Small Bomb Panel")]
    [SerializeField] private GameObject bombPanel;
    [SerializeField] private Image bombPanelImage;
    [SerializeField] private Sprite[] bombPanelSpritesByRow;

    [Header("Result Panels")]
    [SerializeField] private BoardEndPanel winPanel;
    [SerializeField] private BoardEndPanel losePanel;

    [Header("Board Sounds")]
    [SerializeField] private BoardSounds boardSounds;
    
    [Header("Tutorial Preferences")]
    [SerializeField] private bool isTutorial;
    
    private int suspectedRow = -1;
    private bool canBomb = false;

    private static int[] savedDropdownValues;

    private void Start()
    {
        RestoreDropdownValues();

        if (bombPanel != null)
            bombPanel.SetActive(false);

        RegisterDropdownListeners();

        CheckBoard();
    }

    private void Update()
    {
        if (!canBomb)
            return;
        if (isTutorial)
            return;
        
        if (Keyboard.current != null &&
            Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            BombSelectedPlanet();
        }
    }

    private void OnDestroy()
    {
        UnregisterDropdownListeners();
    }

    private void RegisterDropdownListeners()
    {
        if (allDropdowns == null)
            return;

        foreach (TMP_Dropdown dropdown in allDropdowns)
        {
            if (dropdown != null)
            {
                dropdown.onValueChanged.AddListener(HandleDropdownChanged);
            }
        }
    }

    private void UnregisterDropdownListeners()
    {
        if (allDropdowns == null)
            return;

        foreach (TMP_Dropdown dropdown in allDropdowns)
        {
            if (dropdown != null)
            {
                dropdown.onValueChanged.RemoveListener(HandleDropdownChanged);
            }
        }
    }

    private void HandleDropdownChanged(int value)
    {
        SaveDropdownValues();
        CheckBoard();
    }

    public void CheckBoard()
    {
        if (!IsBoardComplete())
        {
            HideBombPanel();
            return;
        }

        suspectedRow = FindRowThatTargetsEarth();

        if (suspectedRow == -1)
        {
            HideBombPanel();
            return;
        }

        if (bombPanelImage != null &&
            bombPanelSpritesByRow != null &&
            suspectedRow >= 0 &&
            suspectedRow < bombPanelSpritesByRow.Length)
        {
            bombPanelImage.sprite = bombPanelSpritesByRow[suspectedRow];
        }

        if (bombPanel != null)
            bombPanel.SetActive(true);

        canBomb = true;
    }

    private void BombSelectedPlanet()
    {

        canBomb = false;

        if (bombPanel != null)
            bombPanel.SetActive(false);

        CloseAllDropdowns();
        SetDropdownsInteractable(false);

        if (suspectedRow == correctHomePlanetRow)
        {
            boardSounds?.PlayBombPressedSound();
            winPanel.TogglePanel(true);
            winPanel.transform.SetAsLastSibling();
        }
        else
        {
            boardSounds?.PlayWrongBombPressedSound();
            losePanel.TogglePanel(true);
            losePanel.transform.SetAsLastSibling();
        }
    }

    private void HideBombPanel()
    {
        canBomb = false;
        suspectedRow = -1;

        if (bombPanel != null)
            bombPanel.SetActive(false);
    }

    private bool IsBoardComplete()
    {
        if (allDropdowns == null)
            return false;

        foreach (TMP_Dropdown dropdown in allDropdowns)
        {
            if (dropdown == null)
                continue;

            if (dropdown.value == emptyOptionIndex)
                return false;
        }

        return true;
    }

    private int FindRowThatTargetsEarth()
    {
        if (targetPlanetDropdowns == null)
            return -1;

        for (int i = 0; i < targetPlanetDropdowns.Length; i++)
        {
            if (targetPlanetDropdowns[i] != null &&
                targetPlanetDropdowns[i].value == earthOptionIndex)
            {
                return i;
            }
        }

        return -1;
    }

    // Closes any open dropdown list popup so it doesn't render on top of the
    // win/lose panel (the expanded list is a separate popup, so SetAsLastSibling
    // on the panel alone can't cover it).
    private void CloseAllDropdowns()
    {
        if (allDropdowns == null)
            return;

        foreach (TMP_Dropdown dropdown in allDropdowns)
        {
            if (dropdown != null)
            {
                dropdown.Hide();
            }
        }
    }

    private void SetDropdownsInteractable(bool interactable)
    {
        if (allDropdowns == null)
            return;

        foreach (TMP_Dropdown dropdown in allDropdowns)
        {
            if (dropdown != null)
            {
                dropdown.interactable = interactable;
            }
        }
    }

    private void SaveDropdownValues()
    {
        if (allDropdowns == null)
            return;

        savedDropdownValues = new int[allDropdowns.Length];

        for (int i = 0; i < allDropdowns.Length; i++)
        {
            if (allDropdowns[i] != null)
            {
                savedDropdownValues[i] = allDropdowns[i].value;
            }
        }
    }

    private void RestoreDropdownValues()
    {
        if (savedDropdownValues == null)
            return;

        if (allDropdowns == null)
            return;

        int length = Mathf.Min(savedDropdownValues.Length, allDropdowns.Length);

        for (int i = 0; i < length; i++)
        {
            if (allDropdowns[i] != null)
            {
                allDropdowns[i].SetValueWithoutNotify(savedDropdownValues[i]);
            }
        }
    }

    public static void ResetBoard()
    {
        savedDropdownValues = null;
    }
}