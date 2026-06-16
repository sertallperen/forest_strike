using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerWeapon : MonoBehaviour
{
    public Camera playerCamera;
    public Transform weaponVisual;
    public GameObject muzzleFlash;
    public float attackRange = 80f;
    public int damage = 25;
    public float fireRate = 6f;
    public int magazineSize = 30;
    public int reserveAmmo = 270;
    public float reloadTime = 1.6f;
    public float recoilKickBack = 0.14f;
    public float recoilKickUp = 0.07f;
    public float weaponReturnSpeed = 18f;
    public float cameraRecoilAmount = 1.15f;

    private float nextFireTime;
    private int currentAmmo;
    private bool isReloading;
    private float reloadFinishTime;
    private Vector3 weaponDefaultPosition;
    private Vector3 weaponTargetPosition;
    private float muzzleFlashHideTime;
    private PlayerCameraMode cameraMode;

    private void Start()
    {
        if (playerCamera == null)
        {
            playerCamera = GetComponentInChildren<Camera>();
        }

        FindWeaponVisual();
        cameraMode = GetComponent<PlayerCameraMode>();
        currentAmmo = magazineSize;
        UpdateAmmoUI();
    }

    private void Update()
    {
        if (isReloading)
        {
            UpdateWeaponVisual();

            if (Time.time >= reloadFinishTime)
            {
                FinishReload();
            }

            return;
        }

        if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
        {
            StartReload();
            return;
        }

        if (Mouse.current != null && Mouse.current.leftButton.isPressed && Time.time >= nextFireTime)
        {
            UseWeapon();
            nextFireTime = Time.time + (1f / fireRate);
        }

        UpdateWeaponVisual();
    }

    private void UseWeapon()
    {
        if (currentAmmo <= 0)
        {
            StartReload();
            return;
        }

        if (playerCamera == null)
        {
            Debug.Log("Weapon needs a camera.");
            return;
        }

        currentAmmo--;
        UpdateAmmoUI();
        PlayFireEffect();

        if (cameraMode != null)
        {
            cameraMode.PlayBodyShootAnimation();
        }

        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, attackRange))
        {
            EnemyHealth enemyHealth = hit.collider.GetComponent<EnemyHealth>();

            if (enemyHealth == null)
            {
                enemyHealth = hit.collider.GetComponentInParent<EnemyHealth>();
            }

            if (enemyHealth == null)
            {
                enemyHealth = hit.collider.GetComponentInChildren<EnemyHealth>();
            }

            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(damage);
                GameHUD.Instance.ShowHitMarker();
                GameHUD.Instance.ShowCombatMessage("Enemy hit");
            }
        }
    }

    private void StartReload()
    {
        if (isReloading || currentAmmo >= magazineSize || reserveAmmo <= 0)
        {
            return;
        }

        isReloading = true;
        reloadFinishTime = Time.time + reloadTime;
        GameHUD.Instance.ShowCombatMessage("Reloading...");
        UpdateAmmoUI();
        StartReloadEffect();
    }

    private void FinishReload()
    {
        int neededAmmo = magazineSize - currentAmmo;
        int ammoToLoad = Mathf.Min(neededAmmo, reserveAmmo);

        currentAmmo += ammoToLoad;
        reserveAmmo -= ammoToLoad;
        isReloading = false;
        weaponTargetPosition = weaponDefaultPosition;

        UpdateAmmoUI();
    }

    private void UpdateAmmoUI()
    {
        GameHUD.Instance.SetAmmoText(currentAmmo, reserveAmmo, isReloading);
    }

    public void AddReserveAmmo(int ammoAmount)
    {
        reserveAmmo += ammoAmount;
        UpdateAmmoUI();
    }

    private void FindWeaponVisual()
    {
        if (playerCamera == null)
        {
            return;
        }

        if (weaponVisual == null)
        {
            weaponVisual = playerCamera.transform.Find("WeaponVisual_AKM");
        }

        if (weaponVisual == null)
        {
            return;
        }

        Transform flashTransform = weaponVisual.Find("MuzzleFlash");

        if (flashTransform != null)
        {
            muzzleFlash = flashTransform.gameObject;
            muzzleFlash.SetActive(false);
        }

        weaponDefaultPosition = weaponVisual.localPosition;
        weaponTargetPosition = weaponDefaultPosition;
    }

    private void PlayFireEffect()
    {
        if (weaponVisual == null)
        {
            FindWeaponVisual();
        }

        if (weaponVisual != null)
        {
            weaponTargetPosition = weaponDefaultPosition + new Vector3(0f, recoilKickUp, -recoilKickBack);
        }

        if (playerCamera != null)
        {
            playerCamera.transform.localRotation *= Quaternion.Euler(-cameraRecoilAmount, Random.Range(-0.25f, 0.25f), 0f);
        }

        if (muzzleFlash != null)
        {
            muzzleFlash.transform.localRotation = Quaternion.Euler(Random.Range(-8f, 8f), Random.Range(0f, 360f), Random.Range(-8f, 8f));
            muzzleFlash.transform.localScale = Vector3.one * Random.Range(1.0f, 1.35f);
            muzzleFlash.SetActive(true);
            muzzleFlashHideTime = Time.time + 0.065f;
        }
    }

    private void StartReloadEffect()
    {
        if (weaponVisual == null)
        {
            FindWeaponVisual();
        }

        if (weaponVisual != null)
        {
            weaponTargetPosition = weaponDefaultPosition + new Vector3(-0.08f, -0.22f, -0.08f);
        }
    }

    private void UpdateWeaponVisual()
    {
        if (weaponVisual == null)
        {
            FindWeaponVisual();
        }

        if (weaponVisual != null)
        {
            if (!isReloading)
            {
                weaponTargetPosition = Vector3.Lerp(weaponTargetPosition, weaponDefaultPosition, weaponReturnSpeed * Time.deltaTime);
            }

            weaponVisual.localPosition = Vector3.Lerp(weaponVisual.localPosition, weaponTargetPosition, weaponReturnSpeed * Time.deltaTime);
        }

        if (muzzleFlash != null && muzzleFlash.activeSelf && Time.time >= muzzleFlashHideTime)
        {
            muzzleFlash.SetActive(false);
        }
    }
}
