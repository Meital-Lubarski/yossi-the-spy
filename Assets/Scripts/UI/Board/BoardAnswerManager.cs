using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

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

    [Header("Confirmation Panel")]
    [SerializeField] private GameObject confirmPanel;
    [SerializeField] private TextMeshProUGUI confirmText;
    [SerializeField] private TextMeshProUGUI bombButtonText;
    [SerializeField] private GameObject bombButtonFirstSelected;

    [Header("Result Panels")]
    [SerializeField] private BoardEndPanel winPanel;
    [SerializeField] private BoardEndPanel losePanel;

    private int suspectedRow = -1;

    private static int[] savedDropdownValues;

    private void Start()
    {
        RestoreDropdownValues();

        foreach (TMP_Dropdown dropdown in allDropdowns)
        {
            dropdown.onValueChanged.AddListener(_ => SaveDropdownValues());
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
            return;

        suspectedRow = FindRowThatTargetsEarth();

        if (suspectedRow == -1)
            return;

        string planetName = homePlanetNames[suspectedRow];

        confirmText.text = $"The alien from planet {planetName} wants to bomb Earth.";
        bombButtonText.text = $"Bomb planet {planetName}";

        confirmPanel.SetActive(true);
        SetDropdownsInteractable(false);
        StartCoroutine(SetFocusNextFrame(bombButtonFirstSelected));
    }

    public void ConfirmBomb()
    {
        confirmPanel.SetActive(false);
        SetDropdownsInteractable(false);

        if (suspectedRow == correctHomePlanetRow)
            winPanel.TogglePanel(true);
        else
            losePanel.TogglePanel(true);
    }

    public void CancelBomb()
    {
        confirmPanel.SetActive(false);
        SetDropdownsInteractable(true);
        StartCoroutine(SetFocusNextFrame(allDropdowns[0].gameObject));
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

    private IEnumerator SetFocusNextFrame(GameObject selectedObject)
    {
        yield return null;

        if (EventSystem.current != null && selectedObject != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(selectedObject);
        }
    }
    public static void ResetBoard()
    {
        savedDropdownValues = null;
    }
    
}