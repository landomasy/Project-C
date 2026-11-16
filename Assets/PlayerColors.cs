/*
 * AI-Generated Code Citation
 * Model: Claude (Anthropic), Claude Sonnet 5.5
 * Date Generated: November 15, 2026
 * Prompt: "Write a static helper class for a two-player Unity game that holds a color palette and
 *          reads or writes each player's saved body and accent color choices through PlayerPrefs,
 *          with different default colors for each player."
 */

using UnityEngine;

public static class PlayerColors
{
    // The colors players can choose from. Edit this list to change the palette.
    public static readonly Color[] Palette = new Color[]
    {
        new Color(0.85f, 0.15f, 0.15f), // 0 Red
        new Color(0.95f, 0.55f, 0.10f), // 1 Orange
        new Color(0.95f, 0.85f, 0.20f), // 2 Yellow
        new Color(0.20f, 0.70f, 0.30f), // 3 Green
        new Color(0.10f, 0.70f, 0.75f), // 4 Teal
        new Color(0.15f, 0.35f, 0.90f), // 5 Blue
        new Color(0.55f, 0.25f, 0.80f), // 6 Purple
        new Color(0.95f, 0.45f, 0.70f), // 7 Pink
        new Color(0.95f, 0.95f, 0.95f), // 8 White
        new Color(0.12f, 0.12f, 0.12f)  // 9 Black
    };

    // Default palette positions, used until a player picks something (index 0 = Player 1, index 1 = Player 2)
    private static readonly int[] DefaultBody = { 5, 0 };    // Player 1 blue, Player 2 red
    private static readonly int[] DefaultAccent = { 8, 8 };  // Both white

    // The PlayerPrefs name a choice is saved under, for example "Player0Body"
    public static string Key(int playerIndex, bool accent)
    {
        return "Player" + playerIndex + (accent ? "Accent" : "Body");
    }

    // The palette position that is used when nothing has been saved yet
    public static int DefaultIndex(int playerIndex, bool accent)
    {
        int[] defaults = accent ? DefaultAccent : DefaultBody;
        return defaults[Mathf.Clamp(playerIndex, 0, defaults.Length - 1)];
    }

    // The saved palette position for a player's body or accent color
    public static int GetIndex(int playerIndex, bool accent)
    {
        int index = PlayerPrefs.GetInt(Key(playerIndex, accent), DefaultIndex(playerIndex, accent));
        return Mathf.Clamp(index, 0, Palette.Length - 1); // Guards against a bad saved value
    }

    // The saved color itself
    public static Color GetColor(int playerIndex, bool accent)
    {
        return Palette[GetIndex(playerIndex, accent)];
    }
}