using UnityEngine;

public class CameraController : MonoBehaviour
{
    public float panSpeed = 20f;
    public float touchPanSpeed = 0.05f;
    public float zoomSpeed = 15f;
    public float minZoom = 10f;
    public float maxZoom = 60f;
    public Vector2 panLimitX = new Vector2(-50f, 50f);
    public Vector2 panLimitZ = new Vector2(-50f, 50f);

    void Update()
    {
        PlatformInput.Track();
        HandlePan();
        HandleZoom();
    }

    void HandlePan()
    {
        Vector3 move = Vector3.zero;

        Vector2 keyDir = PlatformInput.GetKeyboardPanDirection();
        move.x += keyDir.x * panSpeed * Time.deltaTime;
        move.z += keyDir.y * panSpeed * Time.deltaTime;

        Vector2 touchDelta = PlatformInput.GetTouchPanDelta();
        move.x -= touchDelta.x * touchPanSpeed;
        move.z -= touchDelta.y * touchPanSpeed;

        Vector3 newPos = transform.position + move;
        newPos.x = Mathf.Clamp(newPos.x, panLimitX.x, panLimitX.y);
        newPos.z = Mathf.Clamp(newPos.z, panLimitZ.x, panLimitZ.y);
        transform.position = newPos;
    }

    void HandleZoom()
    {
        float zoomDelta = PlatformInput.GetZoomDelta();
        if (Mathf.Abs(zoomDelta) > 0.0001f)
        {
            Vector3 pos = transform.position;
            pos.y = Mathf.Clamp(pos.y - zoomDelta * zoomSpeed, minZoom, maxZoom);
            transform.position = pos;
        }
    }
}
