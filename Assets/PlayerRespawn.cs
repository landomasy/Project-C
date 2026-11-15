/*
 * AI-Generated Code Citation
 * Model: Claude (Anthropic), Claude Sonnet 5.5
 * Date Generated: November 8, 2026
 * Prompt: "Write a per-player respawn script for a Unity tower-climbing game that remembers the
 *          highest checkpoint each player has touched, sends them back to it if they fall too
 *          far, and also lets them respawn manually with an Input System action."
 */

using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerInput), typeof(ThirdPersonPlayer))]
public class PlayerRespawn : MonoBehaviour
{
    public float fallRespawnDistance = 15f; // How far below the last checkpoint a player can fall before being sent back
    public float spawnSpread = 1.5f;        // Side-to-side gap between the two players when they respawn together

    private PlayerInput playerInput;
    private ThirdPersonPlayer player;
    private InputAction respawnAction;      // The Interact action (E on keyboard, X on Xbox); the default asset makes it a hold
    private Vector3 respawnPosition;        // Where this player returns to
    private bool initialized;

    void Awake()
    {
        playerInput = GetComponent<PlayerInput>();
        player = GetComponent<ThirdPersonPlayer>();
        respawnAction = playerInput.actions["Interact"];
    }

    void Update()
    {
        // On the first frame, remember where the player started (after ThirdPersonPlayer has spread the players apart)
        if (!initialized)
        {
            respawnPosition = transform.position;
            initialized = true;
        }

        bool fellTooFar = transform.position.y < respawnPosition.y - fallRespawnDistance;
        bool manualRespawn = respawnAction.WasPerformedThisFrame();

        if (fellTooFar || manualRespawn)
            player.Teleport(respawnPosition);
    }

    // Called by a CheckpointPlatform when this player touches it
    public void SetCheckpoint(Transform spawnPoint)
    {
        // Only count checkpoints higher than the current one, so a lower checkpoint never sends the player backward
        if (spawnPoint.position.y <= respawnPosition.y + 0.1f) return;

        // Offset each player sideways so two players respawning together don't land on the same spot,
        // and lift slightly so the player doesn't start inside the floor
        float offset = (playerInput.playerIndex - 0.5f) * spawnSpread;
        respawnPosition = spawnPoint.position + spawnPoint.right * offset + Vector3.up * 0.1f;
    }
}