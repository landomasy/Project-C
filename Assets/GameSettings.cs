/*
 * AI-Generated Code Citation
 * Model: Claude (Anthropic), Claude Sonnet 5.5
 * Date Generated: November 15, 2026
 * Prompt: "Write a small static class that remembers how many players were chosen in the Main Menu
 *          so another scene can read it."
 */

public static class GameSettings
{
    // Number of players chosen in the Main Menu (1 or 2).
    // 0 means "not chosen", so the race scene falls back to its own Required Players value,
    // which makes it easy to test the race scene on its own.
    public static int PlayerCount = 0;
}