/*
 * AI-Generated Code Citation
 * Model: Claude (Anthropic), Claude Sonnet 5.5
 * Date Generated: November 15, 2026
 * Prompt: "Write a simple Main Menu script for a Unity game with buttons that start the race scene
 *          in one-player or two-player mode, a method to quit, and that hides the Quit button
 *          in web builds."
 */

using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    public string raceSceneName = "SampleScene"; // Exact name of the scene file with the race (check Assets/Scenes)
    public GameObject quitButton;                // Hidden in web builds, where quitting does nothing

    void Start()
    {
        // Reset things that a previous race may have changed
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

#if UNITY_WEBGL
        // Application.Quit does nothing in a browser, so hide the button
        if (quitButton != null) quitButton.SetActive(false);
#endif
    }

    // Called by the 1 Player button
    public void StartOnePlayer()
    {
        GameSettings.PlayerCount = 1;
        SceneManager.LoadScene(raceSceneName);
    }

    // Called by the 2 Players button
    public void StartTwoPlayers()
    {
        GameSettings.PlayerCount = 2;
        SceneManager.LoadScene(raceSceneName);
    }

    // Called by the Quit button (only works in a built game, not in the Editor or a browser)
    public void QuitGame()
    {
        Application.Quit();
    }
}