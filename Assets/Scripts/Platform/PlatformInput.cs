using UnityEngine;

// Unifies mouse+keyboard (Windows/Mac) and touch (Android/iOS) input behind one API
// so gameplay scripts (CameraController, BuildingPlacer, CityMapManager, UI) don't
// need per-platform branches themselves.
public static class PlatformInput
{
    public static bool IsTouch => Input.touchSupported && Application.isMobilePlatform;

    private const float TapMoveThreshold = 20f; // pixels
    private const float TapMaxDuration = 0.35f; // seconds

    private static Vector2 touchStartPos;
    private static float touchStartTime;
    private static bool touchIsDragging;

    // Desktop: WASD/arrow direction. Mobile: always zero (mobile pans by drag instead).
    public static Vector2 GetKeyboardPanDirection()
    {
        if (IsTouch) return Vector2.zero;

        Vector2 move = Vector2.zero;
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) move.y += 1f;
        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) move.y -= 1f;
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) move.x += 1f;
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) move.x -= 1f;
        return move;
    }

    // Mobile: single-finger drag delta in screen pixels. Desktop: zero.
    public static Vector2 GetTouchPanDelta()
    {
        if (!IsTouch || Input.touchCount != 1) return Vector2.zero;

        Touch t = Input.GetTouch(0);
        if (t.phase != TouchPhase.Moved) return Vector2.zero;

        if (Vector2.Distance(t.position, touchStartPos) > TapMoveThreshold)
            touchIsDragging = true;

        return touchIsDragging ? t.deltaPosition : Vector2.zero;
    }

    // Desktop: scroll wheel. Mobile: two-finger pinch delta.
    public static float GetZoomDelta()
    {
        if (!IsTouch) return Input.GetAxis("Mouse ScrollWheel");

        if (Input.touchCount != 2) return 0f;
        Touch t0 = Input.GetTouch(0);
        Touch t1 = Input.GetTouch(1);
        Vector2 prev0 = t0.position - t0.deltaPosition;
        Vector2 prev1 = t1.position - t1.deltaPosition;
        float prevDist = (prev0 - prev1).magnitude;
        float curDist = (t0.position - t1.position).magnitude;
        return (curDist - prevDist) * 0.02f;
    }

    // Call once per frame per consumer; tracks touch phase for tap-vs-drag disambiguation.
    public static void Track()
    {
        if (!IsTouch || Input.touchCount == 0) return;

        Touch t = Input.GetTouch(0);
        if (t.phase == TouchPhase.Began)
        {
            touchStartPos = t.position;
            touchStartTime = Time.unscaledTime;
            touchIsDragging = false;
        }
    }

    // True on the frame a tap (not a drag/pinch) completes. position = screen point of the tap.
    public static bool TryGetTap(out Vector2 position)
    {
        position = Vector2.zero;

        if (!IsTouch)
        {
            if (Input.GetMouseButtonDown(0))
            {
                position = Input.mousePosition;
                return true;
            }
            return false;
        }

        if (Input.touchCount != 1) return false;
        Touch t = Input.GetTouch(0);
        if (t.phase != TouchPhase.Ended) return false;

        bool wasShortTap = !touchIsDragging && (Time.unscaledTime - touchStartTime) <= TapMaxDuration;
        if (!wasShortTap) return false;

        position = t.position;
        return true;
    }

    // Scale factor for OnGUI touch targets: bigger on phones/high-DPI, normal on desktop.
    public static float UIScale
    {
        get
        {
            if (Application.isMobilePlatform) return Screen.dpi > 0 ? Mathf.Clamp(Screen.dpi / 160f, 1.5f, 3f) : 2f;
            return 1f;
        }
    }
}
