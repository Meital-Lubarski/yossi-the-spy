using UnityEngine;

namespace Enemy
{
    public class DangerRadiusPulse : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer radiusRenderer;
        [SerializeField] private float pulseSpeed = 3f;
        [SerializeField] private float minAlpha = 0.25f;
        [SerializeField] private float maxAlpha = 0.65f;
        [SerializeField] private float scaleAmount = 0.08f;

        private Vector3 _originalScale;
        private Color _originalColor;

        private void Awake()
        {
            if (radiusRenderer == null)
            {
                radiusRenderer = GetComponent<SpriteRenderer>();
            }

            _originalScale = transform.localScale;

            if (radiusRenderer != null)
            {
                _originalColor = radiusRenderer.color;
            }
        }

        private void Update()
        {
            float t = (Mathf.Sin(Time.time * pulseSpeed) + 1f) / 2f;

            transform.localScale = _originalScale * (1f + t * scaleAmount);

            if (radiusRenderer != null)
            {
                Color color = _originalColor;
                color.a = Mathf.Lerp(minAlpha, maxAlpha, t);
                radiusRenderer.color = color;
            }
        }
    }
}