using DayManagement;
using GeneralScripts;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class StrikesUI : MonoBehaviour
    {
        [SerializeField] private Image[] heartImages;
        [SerializeField] private Sprite fullHeartSprite;
        [SerializeField] private Sprite emptyHeartSprite;

        private void OnEnable()
        {
            EventManager.OnStrikeAdded += HandleStrike;
            EventManager.OnGameStarted += HandleGameStarted;
        }

        private void OnDisable()
        {
            EventManager.OnStrikeAdded -= HandleStrike;
            EventManager.OnGameStarted -= HandleGameStarted;
        }

        private void Start()
        {
            ResetHearts();
        }

        private void HandleGameStarted(DayConfig config)
        {
            ResetHearts();
        }

        private void HandleStrike(int strikeCount)
        {
            int index = strikeCount - 1;

            if (index >= 0 && index < heartImages.Length && heartImages[index] != null)
            {
                heartImages[index].enabled = true;
                heartImages[index].sprite = emptyHeartSprite;
            }
        }

        private void ResetHearts()
        {
            foreach (Image heart in heartImages)
            {
                if (heart != null)
                {
                    heart.enabled = true;
                    heart.sprite = fullHeartSprite;
                }
            }
        }
    }
}