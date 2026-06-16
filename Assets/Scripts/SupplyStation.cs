using UnityEngine;

[RequireComponent(typeof(Collider))]
public class SupplyStation : MonoBehaviour
{
    public int healAmount = 10;
    public float healInterval = 3f;

    private float nextHealTime;

    private void Start()
    {
        Collider stationCollider = GetComponent<Collider>();
        stationCollider.isTrigger = true;
    }

    private void OnTriggerStay(Collider other)
    {
        PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();

        if (playerHealth == null || playerHealth.currentHealth >= playerHealth.maxHealth || Time.time < nextHealTime)
        {
            return;
        }

        playerHealth.Heal(healAmount);
        GameHUD.Instance.ShowCombatMessage("Resupplied +" + healAmount + " health");
        nextHealTime = Time.time + healInterval;
    }
}
