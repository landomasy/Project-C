/*
 * AI-Generated Code Citation
 * Model: Claude (Anthropic), Claude Sonnet 5.5
 * Date Generated: November 8, 2026
 * Prompt: "Write a trigger script that tells a player's respawn script that they reached a checkpoint."
 */

using UnityEngine;

public class CheckpointPlatform : MonoBehaviour
{
    public Transform spawnPoint;  // Where players reappear (an empty object on top of the platform); uses this object if empty

    // Runs when any collider enters this object's trigger collider
    void OnTriggerEnter(Collider other)
    {
        // The collider belongs to the player's Character Controller, so look upward for the respawn script
        PlayerRespawn respawn = other.GetComponentInParent<PlayerRespawn>();

        if (respawn != null)
            respawn.SetCheckpoint(spawnPoint != null ? spawnPoint : transform);
    }
}