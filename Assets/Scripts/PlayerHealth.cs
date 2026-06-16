using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;
    public float healDelayAfterDamage = 5f;
    public float healInterval = 2f;
    public int healAmount = 5;

    private bool isDead;
    private float lastDamageTime;
    private float nextHealTime;

    private void Start()
    {
        currentHealth = maxHealth;
        GameHUD.Instance.SetHealthText(currentHealth, maxHealth);
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.hKey.wasPressedThisFrame)
        {
            TakeDamage(10);
        }

        HealOverTime();
    }

    public void TakeDamage(int damageAmount)
    {
        if (isDead)
        {
            return;
        }

        currentHealth -= damageAmount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        GameHUD.Instance.SetHealthText(currentHealth, maxHealth);
        GameHUD.Instance.ShowDamageEffect();
        lastDamageTime = Time.time;
        nextHealTime = Time.time + healDelayAfterDamage;

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void Heal(int healAmount)
    {
        if (isDead)
        {
            return;
        }

        int previousHealth = currentHealth;
        currentHealth += healAmount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        GameHUD.Instance.SetHealthText(currentHealth, maxHealth);

        if (currentHealth > previousHealth)
        {
            GameHUD.Instance.ShowHealEffect();
        }
    }

    private void Die()
    {
        isDead = true;
        PlayerMovement movement = GetComponent<PlayerMovement>();
        MouseLook mouseLook = GetComponentInChildren<MouseLook>();

        if (movement != null)
        {
            movement.enabled = false;
        }

        if (mouseLook != null)
        {
            mouseLook.enabled = false;
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        GameHUD.Instance.ShowMissionFailed();

        Debug.Log("Player died.");
    }

    private void HealOverTime()
    {
        if (isDead || currentHealth >= maxHealth)
        {
            return;
        }

        if (Time.time < lastDamageTime + healDelayAfterDamage || Time.time < nextHealTime)
        {
            return;
        }

        Heal(healAmount);
        nextHealTime = Time.time + healInterval;
    }
}
