using GeneralScripts;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Conversation
{
    public class RandomSpeakerUI : MonoBehaviour
    {
        [SerializeField] private Image speakerImage;
        [SerializeField] private Sprite[] spritePool;

        private int _lastSpriteIndex = -1;

        private void OnEnable()
        {
            EventManager.OnAlienStartedTalking += HandleAlienStartedTalking;
        }

        private void OnDisable()
        {
            EventManager.OnAlienStartedTalking -= HandleAlienStartedTalking;
        }

        private void HandleAlienStartedTalking(Transform speakerSpeechPoint, string text, float duration)
        {
            RandomizeSprite();
        }

        private void RandomizeSprite()
        {
            if (spritePool == null || spritePool.Length == 0 || speakerImage == null) return;

            if (spritePool.Length == 1)
            {
                speakerImage.sprite = spritePool[0];
                return;
            }

            int index;
            do
            {
                index = Random.Range(0, spritePool.Length);
            } while (index == _lastSpriteIndex);

            _lastSpriteIndex = index;
            speakerImage.sprite = spritePool[index];
        }
    }
}
