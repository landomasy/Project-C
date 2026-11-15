/*
 * AI-Generated Code Citation
 * Model: Claude (Anthropic), Claude Sonnet 5.5
 * Date Generated: November 8, 2026
 * Prompt: "Write a trigger script that tells the RaceManager which player reached the top of the tower."
 */

using UnityEngine;
using UnityEngine.InputSystem;

public class SummitGoal : MonoBehaviour
{
    // Runs when any collider enters this object's trigger collider
    void OnTriggerEnter(Collider other)
    {
        // The collider belongs to the player's Character Controller, so look upward for the Player Input
        PlayerInput player = other.GetComponentInParent<PlayerInput>();

        if (player != null && RaceManager.Instance != null)
        {
            RaceManager.Instance.PlayerReachedTop(player);
        }
    }
}