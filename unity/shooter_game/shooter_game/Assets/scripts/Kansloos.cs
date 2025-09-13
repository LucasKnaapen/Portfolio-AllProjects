using TMPro;
using UnityEngine;

public class Kansloos : MonoBehaviour
{
    public TMP_Text resultText;       // Text shown on death/boss kill
    public TMP_Text liveStatsText;    // Text shown live during gameplay

    public Camera mainCamera;         // Active during gameplay
    public Camera deathCamera;        // Activated on death

    private float timer = 0f;
    private int enemyKills = 0;
    private bool gameEnded = false;

    private PlayerHealth playerHealth;

    void Start()
    {
        timer = 0f;
        enemyKills = 0;
        gameEnded = false;

        if (resultText != null)
            resultText.text = "";

        if (liveStatsText != null)
            liveStatsText.text = "";
    }

    void Update()
    {
        if (!gameEnded)
        {
            timer += Time.deltaTime;

            //  Live UI update
            if (liveStatsText != null)
            {
                string timeFormatted = timer.ToString("F2");
                liveStatsText.text = $"Time: {timeFormatted}\nKills: {enemyKills}";
            }

            // Shortcuts
            if (Input.GetKeyDown(KeyCode.K))
                EndGame("You died!");

            if (Input.GetKeyDown(KeyCode.E))
                RegisterKill();
        }
    }

    public void RegisterKill()
    {
        enemyKills++;
    }

    public void OnPlayerDeath()
    {
        EndGame("You Died!");
    }

    public void OnBossKilled()
    {
        EndGame("You Defeated the Boss!");
    }

    private void EndGame(string message)
    {
        playerHealth = Object.FindFirstObjectByType<PlayerHealth>();

        gameEnded = true;

        if (resultText != null)
        {
            string timeFormatted = timer.ToString("F2");
            resultText.text = "oooooooooooooo";
        }

        if (liveStatsText != null)
        {
            liveStatsText.text = ""; // optional: hide live UI on death
        }

        // Switch cameras
        //if (mainCamera != null) mainCamera.enabled = false;
        //if (deathCamera != null) deathCamera.enabled = true;

        // Pause game
        Time.timeScale = 0f;
    }

    // --- Helper methods for other scripts (like the menu) ---
    public string GetFormattedTime()
    {
        return timer.ToString("F2");
    }

    public int GetKillCount()
    {
        return enemyKills;
    }
}
