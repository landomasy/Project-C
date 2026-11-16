/*
 * AI-Generated Code Citation
 * Model: Claude (Anthropic), Claude Sonnet 5.5
 * Date Generated: November 15, 2026
 * Prompt: "Write a script for a spawned player in a local two-player Unity URP game that applies
 *          that player's saved body and accent colors to two renderers."
 */

using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerInput))]
public class PlayerAppearance : MonoBehaviour
{
    public Renderer bodyRenderer;    // The main body mesh (the Model capsule)
    public Renderer accentRenderer;  // The accent mesh (the Nose cube for now)

    void Start()
    {
        // playerIndex is 0 for the first player to join and 1 for the second
        int playerIndex = GetComponent<PlayerInput>().playerIndex;

        // Using .material gives each player a private copy, so changing one player's color
        // doesn't change the other's. "_BaseColor" is the main color property of URP's Lit shader.
        if (bodyRenderer != null)
            bodyRenderer.material.SetColor("_BaseColor", PlayerColors.GetColor(playerIndex, false));

        if (accentRenderer != null)
            accentRenderer.material.SetColor("_BaseColor", PlayerColors.GetColor(playerIndex, true));
    }
}