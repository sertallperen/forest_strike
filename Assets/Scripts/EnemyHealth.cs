using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;
    public StoryQuestManager questManager;

    private void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damageAmount)
    {
        currentHealth -= damageAmount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        if (questManager == null)
        {
            questManager = FindFirstObjectByType<StoryQuestManager>();
        }

        if (questManager != null)
        {
            questManager.EnemyDefeated();
        }

        GameHUD.Instance.ShowCombatMessage("Enemy defeated");

        Destroy(gameObject);
    }
}
