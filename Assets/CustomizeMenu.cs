/*
 * AI-Generated Code Citation
 * Model: Claude (Anthropic), Claude Sonnet 5.5
 * Date Generated: November 15, 2026
 * Prompt: "Write a short script to show and hide a Customize panel, hiding the main menu panel
 *          while it is open and keeping gamepad navigation working."
 */

using UnityEngine;
using UnityEngine.EventSystems;

public class CustomizeMenu : MonoBehaviour
{
    public GameObject customizePanel;      // The Customize UI panel
    public GameObject mainPanel;           // Main menu panel, hidden while Customize is open
    public GameObject firstSelected;       // Selected when the panel opens, so a gamepad can navigate (a row's > button)
    public GameObject customizeButton;     // The main menu's Customize button, re-selected when the panel closes

    // Opens the Customize panel and hides the main menu behind it
    public void OpenCustomize()
    {
        customizePanel.SetActive(true);
        mainPanel.SetActive(false);
        Select(firstSelected);
    }

    // Closes the Customize panel, saves the choices, and shows the main menu again
    public void CloseCustomize()
    {
        PlayerPrefs.Save();
        customizePanel.SetActive(false);
        mainPanel.SetActive(true);
        Select(customizeButton);
    }

    // Moves the menu selection (used by gamepad navigation) to the given object
    void Select(GameObject target)
    {
        if (EventSystem.current != null && target != null)
            EventSystem.current.SetSelectedGameObject(target);
    }
}