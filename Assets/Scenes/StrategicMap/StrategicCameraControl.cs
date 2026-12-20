using UnityEngine;
using UnityEngine.InputSystem;

// Orbits the camera around the globe. Scroll wheel zooms, left-click-drag rotates.
// The camera moves; the globe stays put. On screen it looks like the globe is turning.
public class StrategicCameraControl : MonoBehaviour
{
    //Zoom limits come from GlobeManager.radius; the globe is assumed to sit at the origin.

    [Header("Rotation")]
    [Tooltip("Degrees per pixel of mouse drag when at max zoom-out. Slows down as you zoom in.")]
    public float rotateSpeed = 0.3f;
    [Tooltip("Stops the camera going over the poles and flipping upside down.")]
    public float maxPitch = 85f;

    [Header("Zoom")]
    [Tooltip("Closest the camera gets, as a multiple of the globe radius (1 = on the surface).")]
    public float minDistanceMultiplier = 1.2f;
    [Tooltip("Furthest the camera gets, as a multiple of the globe radius.")]
    public float maxDistanceMultiplier = 4f;
    [Tooltip("Fraction of the current height above the surface moved per scroll notch.")]
    public float zoomStep = 0.1f;
    [Tooltip("Higher = snappier zoom.")]
    public float zoomSmoothing = 10f;

    float yaw;
    float pitch;
    float distance;
    float targetDistance;

    float MinDistance => GlobeManager.radius * minDistanceMultiplier;
    float MaxDistance => GlobeManager.radius * maxDistanceMultiplier;

    void Start()
    {
        // Start from wherever the camera was placed in the scene.
        Vector3 offset = transform.position; // globe is always at the origin
        distance = Mathf.Clamp(offset.magnitude, MinDistance, MaxDistance);
        targetDistance = distance;
        Vector3 dir = offset.sqrMagnitude > 0f ? offset.normalized : Vector3.back;
        pitch = Mathf.Asin(dir.y) * Mathf.Rad2Deg;
        yaw = Mathf.Atan2(-dir.x, -dir.z) * Mathf.Rad2Deg;

        ApplyTransform();
    }

    void Update()
    {
        Mouse mouse = Mouse.current;
        if (mouse == null) return;

        // Zoom: step is proportional to height above the surface, so it feels the same at every distance.
        float scroll = mouse.scroll.ReadValue().y;
        if (scroll != 0f)
        {
            float height = targetDistance - GlobeManager.radius;
            targetDistance -= Mathf.Sign(scroll) * height * zoomStep;
            targetDistance = Mathf.Clamp(targetDistance, MinDistance, MaxDistance);
        }
        distance = Mathf.Lerp(distance, targetDistance, 1f - Mathf.Exp(-zoomSmoothing * Time.deltaTime));

        // Rotate: drag moves the globe with the mouse, slower when zoomed in.
        if (mouse.leftButton.isPressed)
        {
            Vector2 delta = mouse.delta.ReadValue();
            float zoomFactor = (distance - GlobeManager.radius) / (MaxDistance - GlobeManager.radius);
            float speed = rotateSpeed * Mathf.Max(zoomFactor, 0.05f);
            yaw += delta.x * speed;
            pitch -= delta.y * speed;
            pitch = Mathf.Clamp(pitch, -maxPitch, maxPitch);
        }

        ApplyTransform();
    }

    void ApplyTransform()
    {
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        transform.SetPositionAndRotation(-(rotation * Vector3.forward) * distance, rotation);
    }
}
