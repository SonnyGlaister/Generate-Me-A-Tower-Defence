using UnityEngine;

// Fits Camera.main the frame's inner window
[RequireComponent(typeof(RectTransform))]
public class PlayfieldCamera : MonoBehaviour
{
    public Camera target;

    private readonly Vector3[] corners = new Vector3[4];
    private Canvas canvas;

    private Camera Cam => target != null ? target : Camera.main;

    private void Awake() => canvas = GetComponentInParent<Canvas>().rootCanvas;

    private void Start() => UpdateViewport();

    private void OnRectTransformDimensionsChange() => UpdateViewport();

    private void UpdateViewport()
    {
        Camera cam = Cam;
        if (cam == null || canvas == null || Screen.width == 0 || Screen.height == 0) return;

        Camera uiCam = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
        ((RectTransform)transform).GetWorldCorners(corners);
        Vector2 min = RectTransformUtility.WorldToScreenPoint(uiCam, corners[0]);
        Vector2 max = RectTransformUtility.WorldToScreenPoint(uiCam, corners[2]);

        cam.rect = Rect.MinMaxRect(min.x / Screen.width, min.y / Screen.height, max.x / Screen.width, max.y / Screen.height);
    }

    private void OnDisable()
    {
        Camera cam = Cam;
        if (cam != null) cam.rect = new Rect(0f, 0f, 1f, 1f);
    }
}
