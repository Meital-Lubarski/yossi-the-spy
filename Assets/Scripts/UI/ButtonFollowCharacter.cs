using UnityEngine;

namespace UI
{
    [RequireComponent(typeof(RectTransform))]
    public class ButtonFollowCharacter : MonoBehaviour
    {
        [Header("Tracking Targets")]
        [Tooltip("The character transform in the world space.")]
        public Transform targetCharacter;
    
        [Tooltip("The camera viewing the 2D scene. Defaults to Camera.main.")]
        public Camera mainCamera;

        [Header("Positioning")]
        [Tooltip("Offset in world units so the button hovers above or next to the character.")]
        public Vector3 worldOffset = new Vector3(0, 1.5f, 0);

        private RectTransform rectTransform;

        void Start()
        {
            rectTransform = GetComponent<RectTransform>();

            // Automatically grab the main camera if one isn't assigned in the inspector
            if (mainCamera == null)
            {
                mainCamera = Camera.main;
            }
        }

        // We use LateUpdate so the UI position updates AFTER the character has moved in Update
        void LateUpdate()
        {
            if (targetCharacter == null || mainCamera == null) return;

            // Convert the character's world position (plus our offset) into screen pixels
            Vector2 screenPosition = mainCamera.WorldToScreenPoint(targetCharacter.position + worldOffset);

            // Apply the screen position to the button's RectTransform
            rectTransform.position = screenPosition;
        }
    }
}
