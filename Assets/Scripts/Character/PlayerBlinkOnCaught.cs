using System.Collections;
using GeneralScripts;
using UnityEngine;

namespace Character
{
    public class PlayerBlinkOnCaught : MonoBehaviour
    {
        [Header("Blink Settings")]
        [SerializeField] private float blinkDuration = 1.2f;
        [SerializeField] private float blinkInterval = 0.12f;

        [Header("References")]
        [SerializeField] private SpriteRenderer[] spriteRenderers;

        private Coroutine _blinkCoroutine;

        private void Awake()
        {
            if (spriteRenderers == null || spriteRenderers.Length == 0)
            {
                spriteRenderers = GetComponentsInChildren<SpriteRenderer>();
            }
        }

        private void OnEnable()
        {
            EventManager.OnCleanerCaught += Blink;
            EventManager.OnGameStarted += StopBlinkOnGameStarted;
            EventManager.OnCaughtGameOver += StopBlink;
            EventManager.OnGameOver += StopBlink;
        }

        private void OnDisable()
        {
            EventManager.OnCleanerCaught -= Blink;
            EventManager.OnGameStarted -= StopBlinkOnGameStarted;
            EventManager.OnCaughtGameOver -= StopBlink;
            EventManager.OnGameOver -= StopBlink;
        }

        private void Blink()
        {
            if (_blinkCoroutine != null)
            {
                StopCoroutine(_blinkCoroutine);
            }

            _blinkCoroutine = StartCoroutine(BlinkRoutine());
        }

        private IEnumerator BlinkRoutine()
        {
            float timer = 0f;
            bool visible = true;

            while (timer < blinkDuration)
            {
                visible = !visible;
                SetVisible(visible);

                yield return new WaitForSeconds(blinkInterval);
                timer += blinkInterval;
            }

            SetVisible(true);
            _blinkCoroutine = null;
        }

        private void SetVisible(bool visible)
        {
            foreach (SpriteRenderer spriteRenderer in spriteRenderers)
            {
                if (spriteRenderer != null)
                {
                    spriteRenderer.enabled = visible;
                }
            }
        }

        private void StopBlinkOnGameStarted(DayManagement.DayConfig dayConfig)
        {
            StopBlink();
        }

        private void StopBlink()
        {
            if (_blinkCoroutine != null)
            {
                StopCoroutine(_blinkCoroutine);
                _blinkCoroutine = null;
            }

            SetVisible(true);
        }
    }
}