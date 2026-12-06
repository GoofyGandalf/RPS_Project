using UnityEngine;

[RequireComponent(typeof(Camera))]
public class AspectRatioLetterbox : MonoBehaviour
{
    [SerializeField]
    [Min(0.1f)]
    private float targetAspectRatio = 16f / 9f;

    private Camera targetCamera;
    private int previousScreenWidth;
    private int previousScreenHeight;

    private void Awake()
    {
        targetCamera = GetComponent<Camera>();
        UpdateViewport();
    }

    private void LateUpdate()
    {
        if (Screen.width != previousScreenWidth || Screen.height != previousScreenHeight)
            UpdateViewport();
    }

    private void UpdateViewport()
    {
        previousScreenWidth = Screen.width;
        previousScreenHeight = Screen.height;

        float screenAspectRatio = (float)Screen.width / Screen.height;

        if (screenAspectRatio > targetAspectRatio)
        {
            float viewportWidth = targetAspectRatio / screenAspectRatio;
            targetCamera.rect = new Rect((1f - viewportWidth) * 0.5f, 0f, viewportWidth, 1f);
        }
        else
        {
            float viewportHeight = screenAspectRatio / targetAspectRatio;
            targetCamera.rect = new Rect(0f, (1f - viewportHeight) * 0.5f, 1f, viewportHeight);
        }
    }
}
