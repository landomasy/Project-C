/*
 * AI-Generated Code Citation
 * Model: Claude (Anthropic), Claude Sonnet 5.5
 * Date Generated: November 8, 2026
 * Prompt: "Write a third-person character controller for a local two-player parkour game using
 *          Unity's new Input System and a CharacterController, with camera-relative movement,
 *          sprinting, crouching, jumping with coyote time and jump buffering, and a model
 *          that turns to face the direction of movement."
 * Revision (November 8, 2026): Added a Teleport method, used by the respawn system, that moves
 *          the player and clears its momentum.
 */

using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerInput), typeof(CharacterController))]
public class ThirdPersonPlayer : MonoBehaviour
{
    [Header("Speeds")]
    public float walkSpeed = 5f;       // Normal movement speed (meters per second)
    public float sprintSpeed = 8f;     // Speed while sprint is held
    public float crouchSpeed = 2.5f;   // Speed while crouched
    public float groundAcceleration = 40f; // How quickly speed changes on the ground
    public float airAcceleration = 15f;    // How quickly speed changes in the air (less control)
    public float turnSmoothing = 12f;      // How quickly the model turns to face its movement direction

    [Header("Jumping")]
    public float jumpHeight = 1.5f;    // Height of a standing jump in meters
    public float gravity = -25f;       // Pulls the player down (stronger than real life for a snappier jump)
    public float coyoteTime = 0.15f;   // Grace period to still jump just after leaving a ledge
    public float jumpBuffer = 0.15f;   // Grace period so a jump pressed just before landing still counts

    [Header("Crouching")]
    public float standHeight = 2f;     // Height of the character while standing
    public float crouchHeight = 1.2f;  // Height of the character while crouched

    [Header("Spawning")]
    public float spawnSpacing = 3f;    // Distance between the two players when they spawn

    [Header("References")]
    public Transform model;            // The visible character, which turns to face its movement

    private PlayerInput playerInput;       // This player's own input
    private CharacterController controller;
    private InputAction moveAction;
    private InputAction jumpAction;
    private InputAction sprintAction;
    private InputAction crouchAction;

    private Vector3 horizontalVelocity;    // Current sideways movement
    private float verticalVelocity;        // Current up/down movement
    private float coyoteTimer;             // Counts down after leaving the ground
    private float jumpBufferTimer;         // Counts down after pressing jump
    private bool isCrouching;

    void Awake()
    {
        playerInput = GetComponent<PlayerInput>();
        controller = GetComponent<CharacterController>();

        // Each Player Input has its own copy of the actions, so players don't affect each other
        moveAction = playerInput.actions["Move"];
        jumpAction = playerInput.actions["Jump"];
        sprintAction = playerInput.actions["Sprint"];
        crouchAction = playerInput.actions["Crouch"];
    }

    void Start()
    {
        // Spread players out by player number so they don't spawn on top of each other.
        // The CharacterController is switched off briefly because it blocks direct position changes.
        controller.enabled = false;
        Vector3 spawnPosition = transform.position;
        spawnPosition.x = (playerInput.playerIndex - 0.5f) * spawnSpacing;
        transform.position = spawnPosition;
        controller.enabled = true;

        SetHeight(standHeight);
    }

    void Update()
    {
        HandleCrouch();
        HandleMovement();
        HandleJumpAndGravity();

        // Apply horizontal and vertical movement together in a single move
        Vector3 velocity = horizontalVelocity + Vector3.up * verticalVelocity;
        controller.Move(velocity * Time.deltaTime);
    }

    // Moves the player to a new position and clears all momentum (used when respawning)
    public void Teleport(Vector3 position)
    {
        controller.enabled = false;   // The CharacterController blocks direct position changes
        transform.position = position;
        controller.enabled = true;

        horizontalVelocity = Vector3.zero;
        verticalVelocity = 0f;
    }

    // Moves relative to where this player's camera is facing, and turns the model toward the movement
    void HandleMovement()
    {
        Vector2 input = moveAction.ReadValue<Vector2>();

        // Use only the camera's left/right angle so looking up or down doesn't slow movement
        Transform cam = playerInput.camera.transform;
        Quaternion cameraYaw = Quaternion.Euler(0f, cam.eulerAngles.y, 0f);
        Vector3 direction = cameraYaw * new Vector3(input.x, 0f, input.y);

        // Pick this frame's top speed
        float speed = walkSpeed;
        if (isCrouching) speed = crouchSpeed;
        else if (sprintAction.IsPressed()) speed = sprintSpeed;

        // Speed up or slow down smoothly toward the target velocity
        Vector3 targetVelocity = direction * speed;
        float acceleration = controller.isGrounded ? groundAcceleration : airAcceleration;
        horizontalVelocity = Vector3.MoveTowards(horizontalVelocity, targetVelocity, acceleration * Time.deltaTime);

        // Turn the visible model to face the direction of movement (only while actually moving)
        if (model != null && direction.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            model.rotation = Quaternion.Slerp(model.rotation, targetRotation, turnSmoothing * Time.deltaTime);
        }
    }

    // Handles jumping with coyote time and jump buffering, plus gravity
    void HandleJumpAndGravity()
    {
        bool grounded = controller.isGrounded;

        // Coyote time: stays "recently grounded" for a moment after walking off a ledge
        if (grounded) coyoteTimer = coyoteTime;
        else coyoteTimer -= Time.deltaTime;

        // Jump buffering: remember a jump press for a moment, in case it was pressed slightly early
        if (jumpAction.WasPressedThisFrame()) jumpBufferTimer = jumpBuffer;
        else jumpBufferTimer -= Time.deltaTime;

        // Keep the player pressed onto the ground while standing on it
        if (grounded && verticalVelocity < 0f) verticalVelocity = -2f;

        // Jump if one was requested recently and the player was grounded recently (and isn't crouching)
        if (jumpBufferTimer > 0f && coyoteTimer > 0f && !isCrouching)
        {
            // Physics formula for the launch speed that reaches the chosen jump height
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
            jumpBufferTimer = 0f;
            coyoteTimer = 0f; // Prevents jumping twice off the same ground contact
        }

        verticalVelocity += gravity * Time.deltaTime;
    }

    // Crouches while the crouch button is held, and only stands up if there is room above
    void HandleCrouch()
    {
        bool wantsCrouch = crouchAction.IsPressed();

        if (wantsCrouch && !isCrouching)
        {
            isCrouching = true;
            SetHeight(crouchHeight);
        }
        else if (!wantsCrouch && isCrouching && CanStandUp())
        {
            isCrouching = false;
            SetHeight(standHeight);
        }
    }

    // Checks for a ceiling above so the player can't stand up inside a low tunnel
    bool CanStandUp()
    {
        Vector3 origin = transform.position + Vector3.up * (crouchHeight + 0.05f);
        float distance = standHeight - crouchHeight;
        return !Physics.Raycast(origin, Vector3.up, distance, ~0, QueryTriggerInteraction.Ignore);
    }

    // Resizes the collision capsule and the visible model, keeping the feet on the ground
    void SetHeight(float height)
    {
        controller.height = height;
        controller.center = new Vector3(0f, height / 2f, 0f); // Root sits at the feet

        if (model != null)
        {
            // The default capsule is 2 meters tall, so scale it by height / 2
            model.localScale = new Vector3(1f, height / 2f, 1f);
            model.localPosition = new Vector3(0f, height / 2f, 0f);
        }
    }
}