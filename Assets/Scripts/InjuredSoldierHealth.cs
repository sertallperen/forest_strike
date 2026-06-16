using UnityEngine;

public class InjuredSoldierHealth : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth = 100;
    public float damageMultiplier = 0.15f;

    private bool isDead;
    private float storedDamage;

    private void Start()
    {
        currentHealth = maxHealth;
        GameHUD.Instance.SetSoldierHealthText(currentHealth, maxHealth);
    }

    public void TakeDamage(int damageAmount)
    {
        if (isDead)
        {
            return;
        }

        storedDamage += damageAmount * damageMultiplier;
        int finalDamage = Mathf.FloorToInt(storedDamage);

        if (finalDamage <= 0)
        {
            return;
        }

        storedDamage -= finalDamage;
        currentHealth -= finalDamage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        GameHUD.Instance.SetSoldierHealthText(currentHealth, maxHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        isDead = true;
        GameHUD.Instance.SetMissionText("MISSION FAILED\nThe injured soldier died.");
        GameHUD.Instance.ShowMissionFailed();
        Debug.Log("Injured soldier died.");
    }
}
