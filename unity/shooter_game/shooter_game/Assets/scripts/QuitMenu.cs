using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class QuitMenu1 : MonoBehaviour
{
    public GameObject quitMenuPanel;
    public TMP_Text menuStatsText;

    private Kansloos kansloosScript;

    void Start()
    {
        kansloosScript = FindObjectOfType<Kansloos>();
    }
 
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            bool isActive = quitMenuPanel.activeSelf;
            quitMenuPanel.SetActive(!isActive);

            if (!isActive)
            {
                Time.timeScale = 0f;

                if (kansloosScript != null && menuStatsText != null)
                {
                    string timeFormatted = kansloosScript.GetFormattedTime();
                    int kills = kansloosScript.GetKillCount();
                    menuStatsText.text = $"Time: {timeFormatted}\nKills: {kills}";
                }
            }
            else
            {
                Time.timeScale = 1f;
            }
        }
    }

    public void RespawnPlayer()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void ShowDeathMenu(string message)
    {
        if (quitMenuPanel != null)
        {
            quitMenuPanel.SetActive(true);

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            Time.timeScale = 0f;

            // Zorg dat kansloosScript actueel is
            if (kansloosScript == null)
                kansloosScript = Object.FindFirstObjectByType<Kansloos>();

            // Stel de message en stats in
            if (menuStatsText != null)
            {
                string statsText = message;

                if (kansloosScript != null)
                {
                    string timeFormatted = kansloosScript.GetFormattedTime();
                    int kills = kansloosScript.GetKillCount();
                    statsText += $"\nTime: {timeFormatted}\nKills: {kills}";
                }

                menuStatsText.text = statsText;
            }
        }
    }


}
