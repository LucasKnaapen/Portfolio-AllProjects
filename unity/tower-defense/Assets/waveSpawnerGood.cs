using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class waveSpawnerGood : MonoBehaviour
{
    public Transform enemyPrefab;

    public Transform spawnPoint;

    public float timeBetweenWaves = 5f;
    private float countdown = 5f;

    public Text WaveCountDownText;

    private int waveIndex = 0;
    void Update()
    {
        if (countdown <= 0f)
        {
            StartCoroutine(spawnWave());
            countdown = timeBetweenWaves;
        }
        countdown -= Time.deltaTime;
        WaveCountDownText.text = Mathf.Round(countdown).ToString();
    }

    IEnumerator spawnWave ()
    {
        waveIndex++;
        for (int i = 0; i < waveIndex; i++)
        {
            spawnEnemy();
            yield return new WaitForSeconds(0.2f);
        }
    }

    void spawnEnemy()
    {
        if (enemyPrefab != null && spawnPoint != null)
        {
            Instantiate(enemyPrefab, spawnPoint.position, spawnPoint.rotation);
        }
        else
        {
            Debug.LogWarning("Missing reference! Either enemyPrefab or spawnPoint is null.");
        }
    }
}
