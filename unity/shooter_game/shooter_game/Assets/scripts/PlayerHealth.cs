using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [Header("Player Health")]
    [SerializeField] private float maxHealth = 100f;
    private float currentHealth;

    private bool isDead = false;

    public TMP_Text health;

    public Canvas Canvas;

    public GameObject quitMenuPanel;

    public TMP_Text deathMessageText;


    void Start()
    {
        currentHealth = maxHealth;
        health.text = maxHealth.ToString();
    }

    public void TakeDamage(float amount)
    {
        if (isDead) return;

        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);

        health.text = currentHealth.ToString();

        if (currentHealth <= 0f)
        {
            Die();
        }
    }

    private void Die()
    {
        isDead = true;
        Debug.Log("Player died!");

        // Meld aan Kansloos dat de speler dood is (voor tijd en kills)
        Kansloos kansloos = Object.FindFirstObjectByType<Kansloos>();
        if (kansloos != null)
        {
            kansloos.OnPlayerDeath();
        }

        // UI verbergen
        if (Canvas != null)
            Canvas.enabled = false;

        // Speler uitschakelen
        gameObject.SetActive(false);

        // Toon death menu
        QuitMenu1 quitMenu = Object.FindFirstObjectByType<QuitMenu1>();
        if (quitMenu != null)
        {
            quitMenu.ShowDeathMenu("You Died!");
        }
        else
        {
            Debug.LogWarning("QuitMenu1 script niet gevonden in scene!");
        }
    }

}