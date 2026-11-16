/*
 * AI-Generated Code Citation
 * Model: Claude (Anthropic), Claude Sonnet 5.5
 * Date Generated: November 8, 2026
 * Prompt: "Write an orbiting third-person camera for a local split-screen game using the new
 *          Input System, with different handling for mouse and gamepad look, and collision
 *          so the camera doesn't pass through walls."
 * Revision (November 15, 2026): Applies the mouse and controller sensitivity multipliers saved
 *          from the Options menu when the camera starts.
 */

using UnityEngine;
using UnityEngine.InputSystem;

public class ThirdPersonCamera : MonoBehaviour
{
    public Transform target;               // The player to follow; defaults to this camera's parent
    public float pivotHeight = 1.6f;       // How high above the player's feet the camera looks
    public float distance = 4f;            // How far behind the player the camera sits
    public float minPitch = -30f;          // Lowest the camera can look (looking up from below)
    public float maxPitch = 60f;           // Highest the camera can go (looking down from above)
    public float mouseSensitivity = 0.1f;  // Degrees per pixel of mouse movement
    public float stickLookSpeed = 150f;    // Degrees per second at full stick
    public float collisionRadius = 0.25f;  // Size of the sphere used to detect walls
    public float collisionBuffer = 0.1f;   // Gap kept between the camera and a wall
    public float zoomOutSpeed = 8f;        // How quickly the camera returns after being pushed in

    private PlayerInput playerInput;       // The input belonging to this camera's player
    private InputAction lookAction;
    private float yaw;                     // Left/right angle around the player
    private float pitch = 15f;             // Up/down angle
    private float currentDistance;

    void Start()
    {
        if (target == null) target = transform.parent;
        playerInput = target.GetComponent<PlayerInput>();
        lookAction = playerInput.actions["Look"];

        // Apply the sensitivity multipliers saved from the Options menu (1 means unchanged)
        mouseSensitivity *= PlayerPrefs.GetFloat("MouseSensitivity", 1f);
        stickLookSpeed *= PlayerPrefs.GetFloat("StickSensitivity", 1f);

        yaw = target.eulerAngles.y;
        currentDistance = distance;

        // The mouse belongs to the keyboard player, so lock the cursor for them
        if (playerInput.currentControlScheme == "Keyboard&Mouse")
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    // LateUpdate runs after the player has moved, so the camera never lags a frame behind
    void LateUpdate()
    {
        // A mouse reports distance moved this frame (no frame-time scaling); a stick reports a push amount (scaled)
        Vector2 look = lookAction.ReadValue<Vector2>();
        bool usingGamepad = playerInput.currentControlScheme == "Gamepad";
        Vector2 delta = usingGamepad ? look * stickLookSpeed * Time.deltaTime : look * mouseSensitivity;

        yaw += delta.x;
        pitch = Mathf.Clamp(pitch - delta.y, minPitch, maxPitch);

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 pivot = target.position + Vector3.up * pivotHeight; // The point the camera orbits
        Vector3 backward = rotation * Vector3.back;                 // Direction from the player to the camera

        // Look for walls between the player and the camera
        float targetDistance = distance;
        RaycastHit[] hits = Physics.SphereCastAll(pivot, collisionRadius, backward, distance, ~0, QueryTriggerInteraction.Ignore);
        float closest = float.PositiveInfinity;
        foreach (RaycastHit hit in hits)
        {
            // Players (including the other one) never block the camera
            if (hit.collider.GetComponentInParent<PlayerInput>() != null) continue;
            // Ignore hits from inside a collider, where the cast began
            if (hit.distance <= 0f) continue;
            closest = Mathf.Min(closest, hit.distance);
        }
        if (closest < float.PositiveInfinity)
            targetDistance = Mathf.Max(0.5f, closest - collisionBuffer);

        // Move in instantly when a wall is in the way, but ease back out smoothly
        if (targetDistance < currentDistance) currentDistance = targetDistance;
        else currentDistance = Mathf.Lerp(currentDistance, targetDistance, 1f - Mathf.Exp(-zoomOutSpeed * Time.deltaTime));

        transform.SetPositionAndRotation(pivot + backward * currentDistance, rotation);
    }
}