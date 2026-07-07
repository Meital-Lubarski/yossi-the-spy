using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(TMP_Dropdown))]
public class TMPDropdownNoScrollbarFix : MonoBehaviour
{
    [SerializeField] private float listHeight = 153f;

    private void LateUpdate()
    {
        RectTransform dropdownList = transform.Find("Dropdown List") as RectTransform;

        if (dropdownList == null)
            return;

        FixDropdownList(dropdownList);
    }

    private void FixDropdownList(RectTransform dropdownList)
    {
        // Force the height of the opened list
        dropdownList.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, listHeight);

        // Disable scrolling logic
        ScrollRect scrollRect = dropdownList.GetComponent<ScrollRect>();
        if (scrollRect != null)
        {
            scrollRect.horizontal = false;
            scrollRect.vertical = false;
            scrollRect.horizontalScrollbar = null;
            scrollRect.verticalScrollbar = null;
        }

        // Hide any scrollbar object that Unity copied from the template
        Scrollbar[] scrollbars = dropdownList.GetComponentsInChildren<Scrollbar>(true);
        foreach (Scrollbar scrollbar in scrollbars)
        {
            scrollbar.gameObject.SetActive(false);
        }

        // Remove the empty space that was reserved for the scrollbar
        RectTransform viewport = dropdownList.Find("Viewport") as RectTransform;
        StretchFull(viewport);

        RectTransform content = dropdownList.Find("Viewport/Content") as RectTransform;
        StretchHorizontal(content);

        if (content == null)
            return;

        // Make every generated item fill the full width
        foreach (Transform child in content)
        {
            RectTransform item = child as RectTransform;
            StretchHorizontal(item);

            RectTransform background = child.Find("Item Background") as RectTransform;
            StretchHorizontal(background);
        }
    }

    private static void StretchFull(RectTransform rectTransform)
    {
        if (rectTransform == null)
            return;

        rectTransform.anchorMin = Vector2.zero;
        rectTransform.anchorMax = Vector2.one;
        rectTransform.offsetMin = Vector2.zero;
        rectTransform.offsetMax = Vector2.zero;
    }

    private static void StretchHorizontal(RectTransform rectTransform)
    {
        if (rectTransform == null)
            return;

        rectTransform.anchorMin = new Vector2(0f, rectTransform.anchorMin.y);
        rectTransform.anchorMax = new Vector2(1f, rectTransform.anchorMax.y);

        Vector2 offsetMin = rectTransform.offsetMin;
        Vector2 offsetMax = rectTransform.offsetMax;

        offsetMin.x = 0f;
        offsetMax.x = 0f;

        rectTransform.offsetMin = offsetMin;
        rectTransform.offsetMax = offsetMax;
    }
}