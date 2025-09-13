using UnityEngine;
using System;

public class BossHealth : MonoBehaviour
{
    [SerializeField] float maxHealth = 100f;
    public event Action<float> OnHealthChanged;

    private float currentHealth;

    void Start()
    {
        currentHealth = maxHealth;
        OnHealthChanged?.Invoke(currentHealth / maxHealth);
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        currentHealth = Mathf.Max(0f, currentHealth);
        OnHealthChanged?.Invoke(currentHealth / maxHealth);
    }

    private void Die()
    {
        Debug.Log("Boss defeated!");

        // Optionally destroy the boss
        Destroy(gameObject);

        // Call the menu with win message
        QuitMenu1 quitMenu = FindObjectOfType<QuitMenu1>();
        if (quitMenu != null)
        {
            quitMenu.ShowDeathMenu("You Win!");
        }

        // Optionally stop other gameplay systems, disable player, etc.
    }
}
