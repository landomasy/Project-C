/*
 * AI-Generated Code Citation
 * Model: Claude (Anthropic), Claude Sonnet 5.5
 * Date Generated: November 15, 2026
 * Prompt: "Write an Options menu script for a two-player Unity game with sliders for volume,
 *          mouse sensitivity and controller sensitivity saved through PlayerPrefs, which hides
 *          the main menu panel while open and lets a gamepad navigate the sliders."
 */

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class OptionsMenu : MonoBehaviour
{
    public GameObject optionsPanel;   // The Options UI panel
    public GameObject mainPanel;      // Main menu panel, hidden while Options is open
    public Slider volumeSlider;       // Master volume, 0 to 1
    public Slider mouseSlider;        // Mouse sensitivity multiplier (1 = default)
    public Slider stickSlider;        // Controller stick sensitivity multiplier (1 = default)
    public GameObject optionsButton;  // The main menu's Options button, re-selected when Options closes

    void Start()
    {
        // Load the saved settings (defaults if nothing has been saved) and show them on the sliders.
        // SetValueWithoutNotify updates the sliders without triggering their change callbacks.
        float volume = PlayerPrefs.GetFloat("Volume", 1f);
        volumeSlider.SetValueWithoutNotify(volume);
        mouseSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat("MouseSensitivity", 1f));
        stickSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat("StickSensitivity", 1f));

        // Apply the saved volume as soon as the game starts
        AudioListener.volume = volume;
    }

    // Opens the Options panel and hides the main menu behind it
    public void OpenOptions()
    {
        optionsPanel.SetActive(true);
        mainPanel.SetActive(false);
        Select(volumeSlider.gameObject);  // So a gamepad can use the sliders right away
    }

    // Closes the Options panel, saves the settings, and shows the main menu again
    public void CloseOptions()
    {
        PlayerPrefs.Save();
        optionsPanel.SetActive(false);
        mainPanel.SetActive(true);
        Select(optionsButton);            // Returns the gamepad selection to the Options button
    }

    // Called by the volume slider whenever its value changes
    public void OnVolumeChanged(float value)
    {
        AudioListener.volume = value;
        PlayerPrefs.SetFloat("Volume", value);
    }

    // Called by the mouse sensitivity slider; the race scene's cameras read this when a race starts
    public void OnMouseSensitivityChanged(float value)
    {
        PlayerPrefs.SetFloat("MouseSensitivity", value);
    }

    // Called by the controller sensitivity slider; the race scene's cameras read this when a race starts
    public void OnStickSensitivityChanged(float value)
    {
        PlayerPrefs.SetFloat("StickSensitivity", value);
    }

    // Moves the menu selection (used by gamepad navigation) to the given object
    void Select(GameObject target)
    {
        if (EventSystem.current != null && target != null)
            EventSystem.current.SetSelectedGameObject(target);
    }
}