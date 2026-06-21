using DayManagement;
using GeneralScripts;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class StrikesUI : MonoBehaviour
    {
        [SerializeField] private Image[] heartImages;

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

        private void HandleGameStarted(DayConfig config)
        {
            ResetHearts();
        }

        private void Start()
        {
            ResetHearts();
        }

        private void HandleStrike(int strikeCount)
        {
            int index = strikeCount - 1;
            if (index >= 0 && index < heartImages.Length)
            {
                heartImages[index].enabled = false;
            }
        }

        private void ResetHearts()
        {
            foreach (Image heart in heartImages)
            {
                if (heart != null)
                    heart.enabled = true;
            }
        }
    }
}
