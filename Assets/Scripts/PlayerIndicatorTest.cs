using GeneralScripts;
using UnityEngine;

public class PlayerIndicatorTest : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SpriteRenderer playerRenderer;

    [Header("Color Settings")]
    [SerializeField] private Color notListeningColor = Color.blue;
    [SerializeField] private Color fullyListeningColor = Color.green;

    [Tooltip("How many seconds of continuous listening to reach full green")]
    [SerializeField] private float timeToFullProgress = 2.0f;

    private bool _isListening = false;
    private float _currentLerpTime = 0f;

    private void Reset()
    {
        if (playerRenderer == null)
            playerRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        if (playerRenderer == null) playerRenderer = GetComponent<SpriteRenderer>();
        
        SetColor(notListeningColor);
    }

    private void OnEnable()
    {
        EventManager.OnListenStateChanged += HandleListenStateChange;
    }

    private void OnDisable()
    {
        EventManager.OnListenStateChanged -= HandleListenStateChange;
    }

    private void HandleListenStateChange(bool isListening)
    {
        _isListening = isListening;

        if (!_isListening)
        {
            _currentLerpTime = 0f;
            SetColor(notListeningColor);
        }
    }

    private void Update()
    {
        if (_isListening && playerRenderer != null)
        {
            _currentLerpTime += Time.deltaTime;
            
            float clampedTime = Mathf.Min(_currentLerpTime, timeToFullProgress);
            
            float t = clampedTime / timeToFullProgress;
            
            SetColor(Color.Lerp(notListeningColor, fullyListeningColor, t));
        }
    }

    private void SetColor(Color color)
    {
        if (playerRenderer != null)
        {
            playerRenderer.color = color;
        }
    }
}
