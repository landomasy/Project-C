/*
 * AI-Generated Code Citation
 * Model: Claude (Anthropic), Claude Sonnet 5.5
 * Date Generated: November 15, 2026
 * Prompt: "Write a menu row script with Next and Previous methods that cycles through a color
 *          palette, shows the chosen color on a UI Image, and saves the choice for a given player."
 */

using UnityEngine;
using UnityEngine.UI;

public class ColorSelector : MonoBehaviour
{
    public int playerIndex;   // 0 for Player 1, 1 for Player 2
    public bool isAccent;     // Unchecked = body color, checked = accent color
    public Image preview;     // The swatch that shows the chosen color

    private int index;        // Current position in the palette

    void Start()
    {
        // Load this player's saved choice (or the default) and show it
        index = PlayerColors.GetIndex(playerIndex, isAccent);
        UpdatePreview();
    }

    // Called by the ">" button
    public void Next()
    {
        Change(1);
    }

    // Called by the "<" button
    public void Previous()
    {
        Change(-1);
    }

    // Moves through the palette (wrapping around at either end) and saves the new choice
    void Change(int step)
    {
        int count = PlayerColors.Palette.Length;
        index = (index + step + count) % count;

        PlayerPrefs.SetInt(PlayerColors.Key(playerIndex, isAccent), index);
        UpdatePreview();
    }

    void UpdatePreview()
    {
        if (preview != null) preview.color = PlayerColors.Palette[index];
    }
}