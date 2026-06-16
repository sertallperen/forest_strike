using UnityEngine;

[RequireComponent(typeof(Collider))]
public class AmmoBoxStation : MonoBehaviour
{
    public int ammoAmount = 30;
    public float cooldown = 20f;

    private float nextUseTime;

    private void Start()
    {
        Collider stationCollider = GetComponent<Collider>();
        stationCollider.isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        TryGiveAmmo(other);
    }

    private void OnTriggerStay(Collider other)
    {
        TryGiveAmmo(other);
    }

    private void TryGiveAmmo(Collider other)
    {
        if (Time.time < nextUseTime)
        {
            return;
        }

        PlayerWeapon playerWeapon = other.GetComponent<PlayerWeapon>();

        if (playerWeapon == null)
        {
            playerWeapon = other.GetComponentInChildren<PlayerWeapon>();
        }

        if (playerWeapon == null)
        {
            return;
        }

        playerWeapon.AddReserveAmmo(ammoAmount);
        nextUseTime = Time.time + cooldown;
        GameHUD.Instance.ShowCombatMessage("Ammo box +" + ammoAmount + " ammo");
    }
}
