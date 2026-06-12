using TMPro;
using UnityEngine;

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
    [SerializeField] private TextMeshProUGUI bombPanelText;

    [Header("Result Panels")]
    [SerializeField] private BoardEndPanel winPanel;
    [SerializeField] private BoardEndPanel losePanel;

    private int suspectedRow = -1;
    private bool canBomb = false;

    private static int[] savedDropdownValues;

    private void Start()
    {
        RestoreDropdownValues();

        if (bombPanel != null)
            bombPanel.SetActive(false);

        foreach (TMP_Dropdown dropdown in allDropdowns)
        {
            dropdown.onValueChanged.AddListener(_ =>
            {
                SaveDropdownValues();
                CheckBoard();
            });
        }

        CheckBoard();
    }

    private void Update()
    {
        if (!canBomb)
            return;

        if (UnityEngine.InputSystem.Keyboard.current != null &&
            UnityEngine.InputSystem.Keyboard.current.bKey.wasPressedThisFrame)
        {
            BombSelectedPlanet();
        }
    }

    private void OnDestroy()
    {
        foreach (TMP_Dropdown dropdown in allDropdowns)
        {
            dropdown.onValueChanged.RemoveAllListeners();
        }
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

        string planetName = homePlanetNames[suspectedRow];

        if (bombPanel != null)
            bombPanel.SetActive(true);

        if (bombPanelText != null)
        {
            bombPanelText.text =
                $"The alien from Planet {planetName} wants to destroy Earth.\n\nPress B to bomb Planet {planetName}.";
        }

        canBomb = true;
    }

    private void BombSelectedPlanet()
    {
        canBomb = false;

        if (bombPanel != null)
            bombPanel.SetActive(false);

        SetDropdownsInteractable(false);

        if (suspectedRow == correctHomePlanetRow)
            winPanel.TogglePanel(true);
        else
            losePanel.TogglePanel(true);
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
        foreach (TMP_Dropdown dropdown in allDropdowns)
        {
            if (dropdown.value == emptyOptionIndex)
                return false;
        }

        return true;
    }

    private int FindRowThatTargetsEarth()
    {
        for (int i = 0; i < targetPlanetDropdowns.Length; i++)
        {
            if (targetPlanetDropdowns[i].value == earthOptionIndex)
                return i;
        }

        return -1;
    }

    private void SetDropdownsInteractable(bool interactable)
    {
        foreach (TMP_Dropdown dropdown in allDropdowns)
        {
            dropdown.interactable = interactable;
        }
    }

    private void SaveDropdownValues()
    {
        savedDropdownValues = new int[allDropdowns.Length];

        for (int i = 0; i < allDropdowns.Length; i++)
        {
            savedDropdownValues[i] = allDropdowns[i].value;
        }
    }

    private void RestoreDropdownValues()
    {
        if (savedDropdownValues == null)
            return;

        for (int i = 0; i < allDropdowns.Length; i++)
        {
            allDropdowns[i].SetValueWithoutNotify(savedDropdownValues[i]);
        }
    }

    public static void ResetBoard()
    {
        savedDropdownValues = null;
    }
}