/*
 * AI-Generated Code Citation
 * Model: Claude (Anthropic), Claude Sonnet 5.5
 * Date Generated: November 8, 2026
 * Prompt: "Write a RaceManager for a local two-player Unity tower-climbing race that waits for
 *          both players to join, runs a countdown, freezes player input until the race starts,
 *          ends the race when a player reaches the summit or the time limit runs out, and shows
 *          a results screen with the winner's time and how far up the tower the other player got."
 * Revision (November 15, 2026): Added IsRacing and paused so a pause menu can freeze player input,
 *          and a GoToMainMenu method for the results screen.
 * Revision (November 15, 2026): Reads the player count chosen in the Main Menu, stops new players
 *          joining once the race can start, and shows solo-style results in one-player mode.
 */

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class RaceManager : MonoBehaviour
{
    // Singleton reference so other scripts (like SummitGoal) can reach the RaceManager easily
    public static RaceManager Instance;

    // The stages of a race, in order
    private enum RaceState { WaitingForPlayers, Countdown, Racing, Finished }

    [Header("Race Settings")]
    public int requiredPlayers = 2;      // Players needed to start; the Main Menu choice overrides this when there is one
    public float countdownSeconds = 3f;  // Length of the 3-2-1 countdown
    public float timeLimit = 300f;       // Seconds before the race ends and everyone loses
    public float towerBaseY = 0f;        // Height of the ground, used to work out how far up players got
    public Transform summit;             // The SummitGoal object, whose height marks the top of the tower

    [Header("UI")]
    public TextMeshProUGUI centerText;   // Waiting message, countdown numbers, and "GO!"
    public TextMeshProUGUI timerText;    // Time remaining, shown at the top of the screen
    public GameObject resultsPanel;      // Panel shown when the race ends
    public TextMeshProUGUI resultsText;  // Text inside the results panel

    // Set by the pause menu; while true, players can't move or look
    [HideInInspector] public bool paused;

    // True while the race itself is running (not waiting, counting down, or finished)
    public bool IsRacing => state == RaceState.Racing;

    private RaceState state = RaceState.WaitingForPlayers;
    private float countdownTimer;        // Counts down during the countdown stage
    private float raceTime;              // Seconds elapsed since the race started
    private float goMessageTimer;        // How long "GO!" stays on screen

    // The highest point each player has reached, keyed by player number
    private Dictionary<int, float> highestPoint = new Dictionary<int, float>();

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        // If the player count was chosen in the Main Menu, use it instead of the Inspector value
        if (GameSettings.PlayerCount > 0) requiredPlayers = GameSettings.PlayerCount;

        if (resultsPanel != null) resultsPanel.SetActive(false);
        UpdateTimerText(timeLimit);
    }

    void Update()
    {
        switch (state)
        {
            case RaceState.WaitingForPlayers:
                // PlayerInput.all lists every player that has joined so far
                centerText.text = "Press a key or controller button to join\n" + PlayerInput.all.Count + " / " + requiredPlayers;
                if (PlayerInput.all.Count >= requiredPlayers)
                {
                    state = RaceState.Countdown;
                    countdownTimer = countdownSeconds;

                    // Everyone who is needed has joined, so stop accepting more players
                    if (PlayerInputManager.instance != null) PlayerInputManager.instance.DisableJoining();
                }
                break;

            case RaceState.Countdown:
                countdownTimer -= Time.deltaTime;
                if (countdownTimer <= 0f) StartRace();
                else centerText.text = Mathf.CeilToInt(countdownTimer).ToString();
                break;

            case RaceState.Racing:
                UpdateRace();
                break;

            case RaceState.Finished:
                // Restart with R on the keyboard or the Start button on a gamepad
                if (RestartPressed()) Restart();
                break;
        }

        // Players can only move and look while the race is actually running (and not paused)
        ApplyInputState();
    }

    void StartRace()
    {
        state = RaceState.Racing;
        raceTime = 0f;
        highestPoint.Clear();
        centerText.text = "GO!";
        goMessageTimer = 1f;
    }

    void UpdateRace()
    {
        raceTime += Time.deltaTime;
        float timeRemaining = timeLimit - raceTime;

        // Clear the "GO!" message after a second
        if (goMessageTimer > 0f)
        {
            goMessageTimer -= Time.deltaTime;
            if (goMessageTimer <= 0f) centerText.text = "";
        }

        // Remember how high each player has climbed (used for the loser's progress)
        for (int i = 0; i < PlayerInput.all.Count; i++)
        {
            PlayerInput player = PlayerInput.all[i];
            float height = player.transform.position.y;
            if (!highestPoint.ContainsKey(player.playerIndex) || height > highestPoint[player.playerIndex])
                highestPoint[player.playerIndex] = height;
        }

        UpdateTimerText(timeRemaining);

        // Time limit reached: everyone loses
        if (timeRemaining <= 0f) EndRaceTimeUp();
    }

    // Called by SummitGoal when a player touches the top of the tower
    public void PlayerReachedTop(PlayerInput winner)
    {
        if (state != RaceState.Racing) return;

        string text;

        if (requiredPlayers == 1)
        {
            // Solo run: there is no opponent to beat, so just report the time
            text = "SUMMIT REACHED!\nTime: " + FormatTime(raceTime);
        }
        else
        {
            text = "PLAYER " + (winner.playerIndex + 1) + " WINS!\nTime: " + FormatTime(raceTime);

            // Show how far up the tower each of the other players got
            for (int i = 0; i < PlayerInput.all.Count; i++)
            {
                PlayerInput other = PlayerInput.all[i];
                if (other == winner) continue;
                text += "\n\nPlayer " + (other.playerIndex + 1) + " reached " + ProgressPercent(other.playerIndex) + "% of the tower";
            }
        }

        ShowResults(text);
    }

    void EndRaceTimeUp()
    {
        string text;

        if (requiredPlayers == 1)
        {
            int playerNumber = PlayerInput.all[0].playerIndex;
            text = "TIME'S UP!\nYou reached " + ProgressPercent(playerNumber) + "% of the tower";
        }
        else
        {
            text = "TIME'S UP!\nBoth players lose";

            for (int i = 0; i < PlayerInput.all.Count; i++)
            {
                PlayerInput player = PlayerInput.all[i];
                text += "\n\nPlayer " + (player.playerIndex + 1) + " reached " + ProgressPercent(player.playerIndex) + "% of the tower";
            }
        }

        ShowResults(text);
    }

    // Shows the results panel and gives the mouse back so the buttons can be clicked
    void ShowResults(string text)
    {
        state = RaceState.Finished;
        centerText.text = "";
        if (resultsPanel != null) resultsPanel.SetActive(true);
        if (resultsText != null) resultsText.text = text;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // How far up the tower a player got, as a whole-number percentage
    int ProgressPercent(int playerIndex)
    {
        if (summit == null || !highestPoint.ContainsKey(playerIndex)) return 0;
        float fraction = Mathf.InverseLerp(towerBaseY, summit.position.y, highestPoint[playerIndex]);
        return Mathf.RoundToInt(Mathf.Clamp01(fraction) * 100f);
    }

    // Turns every player's input on during the race (unless paused) and off at all other times
    void ApplyInputState()
    {
        bool shouldBeActive = state == RaceState.Racing && !paused;

        for (int i = 0; i < PlayerInput.all.Count; i++)
        {
            PlayerInput player = PlayerInput.all[i];
            if (player.inputIsActive == shouldBeActive) continue;

            if (shouldBeActive) player.ActivateInput();
            else player.DeactivateInput();
        }
    }

    bool RestartPressed()
    {
        if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame) return true;

        foreach (Gamepad pad in Gamepad.all)
        {
            if (pad.startButton.wasPressedThisFrame) return true;
        }
        return false;
    }

    // Reloads the scene for a new race; also called by the optional Restart button
    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // Returns to the Main Menu scene; called by the results screen's Main Menu button
    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    // Countdown clock for the HUD, rounded up to whole seconds (for example 04:59)
    void UpdateTimerText(float secondsRemaining)
    {
        if (timerText == null) return;
        int total = Mathf.CeilToInt(Mathf.Max(0f, secondsRemaining));
        timerText.text = (total / 60).ToString("00") + ":" + (total % 60).ToString("00");
    }

    // Precise time for the results screen (for example 02:13.45)
    string FormatTime(float seconds)
    {
        int minutes = (int)(seconds / 60f);
        float remainder = seconds - minutes * 60f;
        return minutes.ToString("00") + ":" + remainder.ToString("00.00");
    }
}