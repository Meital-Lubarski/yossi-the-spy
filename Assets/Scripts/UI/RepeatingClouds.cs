using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(RawImage))]
public class RepeatingClouds : MonoBehaviour
{
    [Header("Cloud Animation Frames")]
    [SerializeField] private Texture[] cloudFrames;

    [Header("Frame Animation")]
    [SerializeField, Min(0.01f)]
    private float secondsPerFrame = 0.4f;

    [Header("Horizontal Movement")]
    [SerializeField]
    private float scrollSpeed = 0.02f;

    private RawImage rawImage;

    private int currentFrameIndex;
    private float frameTimer;
    private float uvPositionX;

    private void Awake()
    {
        rawImage = GetComponent<RawImage>();

        if (cloudFrames == null || cloudFrames.Length == 0)
        {
            Debug.LogError(
                "RepeatingClouds: No cloud frames were assigned.",
                this
            );

            enabled = false;
            return;
        }

        rawImage.texture = cloudFrames[0];

        Rect uvRect = rawImage.uvRect;
        uvRect.x = 0f;
        uvRect.y = 0f;
        uvRect.width = 1f;
        uvRect.height = 1f;
        rawImage.uvRect = uvRect;
    }

    private void Update()
    {
        MoveClouds();
        AnimateCloudFrames();
    }

    private void MoveClouds()
    {
        // ערך שלילי גורם לעננים להיראות כאילו הם נעים ימינה.
        uvPositionX -= scrollSpeed * Time.unscaledDeltaTime;
        uvPositionX = Mathf.Repeat(uvPositionX, 1f);

        Rect uvRect = rawImage.uvRect;
        uvRect.x = uvPositionX;
        rawImage.uvRect = uvRect;
    }

    private void AnimateCloudFrames()
    {
        frameTimer += Time.unscaledDeltaTime;

        if (frameTimer < secondsPerFrame)
            return;

        frameTimer -= secondsPerFrame;

        currentFrameIndex =
            (currentFrameIndex + 1) % cloudFrames.Length;

        rawImage.texture = cloudFrames[currentFrameIndex];
    }
}