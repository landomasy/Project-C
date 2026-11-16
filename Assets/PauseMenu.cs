/*
 * AI-Generated Code Citation
 * Model: Claude (Anthropic), Claude Sonnet 5.5
 * Date Generated: November 15, 2026
 * Prompt: "Write a pause menu script for a local two-player Unity game that either player can
 *          open with the keyboard or a gamepad, freezes time and player input, and lets a
 *          gamepad navigate the pause buttons."
 */

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public GameObject pausePanel;     // The pause menu UI panel
    public GameObject resumeButton;   // Button selected on pause, so a gamepad can navigate immediately
    public GameObject quitButton;     // Hidden in web builds, where quitting does nothing

    private bool isPaused;

    void Start()
    {
        if (pausePanel != null) pausePanel.SetActive(false);

#if UNITY_WEBGL
        if (quitButton != null) quitButton.SetActive(false);
#endif
    }

    void Update()
    {
        // Only allow pausing while the race is actually running
        if (RaceManager.Instance == null || !RaceManager.Instance.IsRacing) return;

        if (PausePressed())
        {
            if (isPaused) Resume();
            else Pause();
        }
    }

    // Either player can pause: Escape or P on the keyboard, or Start on any gamepad
    // (P is included because browsers often swallow the Escape key)
    bool PausePressed()
    {
        if (Keyboard.current != null &&
            (Keyboard.current.escapeKey.wasPressedThisFrame || Keyboard.current.pKey.wasPressedThisFrame))
            return true;

        foreach (Gamepad pad in Gamepad.all)
        {
            if (pad.startButton.wasPressedThisFrame) return true;
        }
        return false;
    }

    public void Pause()
    {
        isPaused = true;
        pausePanel.SetActive(true);
        Time.timeScale = 0f;                    // Freezes movement and the race timer
        RaceManager.Instance.paused = true;     // Turns both players' input off

        Cursor.lockState = CursorLockMode.None; // Give the mouse back so the buttons can be clicked
        Cursor.visible = true;

        // Select a button so a gamepad can navigate the menu right away
        if (EventSystem.current != null && resumeButton != null)
            EventSystem.current.SetSelectedGameObject(resumeButton);
    }

    public void Resume()
    {
        isPaused = false;
        pausePanel.SetActive(false);
        Time.timeScale = 1f;
        RaceManager.Instance.paused = false;

        Cursor.lockState = CursorLockMode.Locked; // Hide the mouse again for the keyboard player
        Cursor.visible = false;
    }

    // Called by the pause menu's Main Menu button
    public void GoToMainMenu()
    {
        Time.timeScale = 1f;                    // Reset before leaving so the menu isn't frozen
        SceneManager.LoadScene("MainMenu");
    }

    // Called by the pause menu's Quit button (only works in a built game)
    public void QuitGame()
    {
        Application.Quit();
    }
}