using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [Header("Gameplay")]
    public GameObject startButton;
    public GameObject gameOverText;
    public GameObject pipeSpawner;
    public GameObject backshot;
    public Bird bird;

    [Header("UI")]
    public TMP_Text scoreText;         // Score tijdens spel
    public GameObject scoreboardPanel; // Panel voor scoreboard
    public TMP_Text scoreboardText;    // Text in scoreboard
    public Button extraButton;         // Extra button na Game Over

    private bool gameStarted = false;
    private float score = 0f;

    void Start()
    {
        pipeSpawner.SetActive(false);
        backshot.SetActive(false);
        scoreboardPanel.SetActive(false);
        extraButton.gameObject.SetActive(false);
        gameOverText.SetActive(false);
        scoreText.text = "Score: 0.00";
    }

    void Update()
    {
        if (gameStarted)
        {
            score += Time.deltaTime;
            scoreText.text = "Score: " + score.ToString("F2");
        }
    }

    public void StartGame()
    {
        gameStarted = true;
        startButton.SetActive(false);
        gameOverText.SetActive(false);

        pipeSpawner.SetActive(true);
        backshot.SetActive(true);
        bird.StartFlying();
        score = 0f;
    }

    public void GameOver()
    {
        gameStarted = false;
        gameOverText.SetActive(true);
        pipeSpawner.SetActive(false);

        SaveScore(score);   // Sla score persistent op
        ShowScoreboard();   // Toon scoreboard
        Invoke("EnableExtraButton", 0.5f);
    }

    void SaveScore(float newScore)
    {
        // Voeg de nieuwe score toe aan een lijst van oude scores
        float[] scores = new float[5];
        for (int i = 0; i < 5; i++)
        {
            scores[i] = PlayerPrefs.GetFloat("score" + i, 0f);
        }

        // Voeg nieuwe score
        scores[4] = newScore;

        // Sorteer van hoog naar laag
        System.Array.Sort(scores);
        System.Array.Reverse(scores);

        // Sla top 5 scores terug op
        for (int i = 0; i < 5; i++)
        {
            PlayerPrefs.SetFloat("score" + i, scores[i]);
        }

        PlayerPrefs.Save();
    }

    void ShowScoreboard()
    {
        scoreboardPanel.SetActive(true);
        scoreboardText.text = "Top Scores:\n";

        for (int i = 0; i < 5; i++)
        {
            float s = PlayerPrefs.GetFloat("score" + i, 0f);
            if (s > 0f)
                scoreboardText.text += s.ToString("F2") + "\n";
        }
    }


    void EnableExtraButton()
    {
        extraButton.gameObject.SetActive(true);
    }

    public void RestartGame()
    {
        // Simpele scene reload, scores blijven behouden dankzij PlayerPrefs
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
