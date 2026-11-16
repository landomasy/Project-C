/*
 * AI-Generated Code Citation
 * Model: Claude (Anthropic), Claude Sonnet 5.5
 * Date Generated: November 8, 2026
 * Prompt: "Write a trigger script that tells a player's respawn script that they reached a checkpoint."
 * Revision (November 15, 2026): Plays a particle burst the first time each player reaches the checkpoint.
 */

using System.Collections.Generic;
using UnityEngine;

public class CheckpointPlatform : MonoBehaviour
{
    public Transform spawnPoint;             // Where players reappear (an empty object on top of the platform); uses this object if empty
    public ParticleSystem activationEffect;  // Particle burst played when a player first reaches this checkpoint

    // Remembers which players have already triggered the effect, so it doesn't replay every time they touch it
    private HashSet<PlayerRespawn> activatedBy = new HashSet<PlayerRespawn>();

    // Runs when any collider enters this object's trigger collider
    void OnTriggerEnter(Collider other)
    {
        // The collider belongs to the player's Character Controller, so look upward for the respawn script
        PlayerRespawn respawn = other.GetComponentInParent<PlayerRespawn>();
        if (respawn == null) return;

        respawn.SetCheckpoint(spawnPoint != null ? spawnPoint : transform);

        // Add returns true only the first time a given player is added
        if (activatedBy.Add(respawn) && activationEffect != null)
            activationEffect.Play();
    }
}