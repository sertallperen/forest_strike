using UnityEngine;
using UnityEngine.InputSystem;

public class InjuredSoldierFollower : MonoBehaviour
{
    public Transform player;
    public bool isFollowing;
    public bool canBeCommanded;
    public float followSpeed = 2.2f;
    public float stopDistance = 2.2f;
    public float interactDistance = 3f;
    public float ammoGiveInterval = 45f;
    public int ammoStock = 100;
    public int ammoGiveAmount = 30;
    public Vector3 followOffset = new Vector3(-1.2f, 0f, -1.6f);
    public AnimationClip idleClip;
    public AnimationClip runClip;

    private float nextAmmoGiveTime;
    private FloatingLabel floatingLabel;

    private void Start()
    {
        floatingLabel = GetComponent<FloatingLabel>();
        AddAnimationDriver();
        UpdateAmmoLabel();
    }

    private void Update()
    {
        if (player == null)
        {
            FindPlayer();
        }

        HandleCommandInput();

        if (!isFollowing)
        {
            return;
        }

        if (player == null)
        {
            return;
        }

        Vector3 targetPosition = player.position + player.TransformDirection(followOffset);
        targetPosition.y = transform.position.y;

        float distance = Vector3.Distance(transform.position, targetPosition);

        if (distance <= stopDistance)
        {
            LookAtPlayer();
            return;
        }

        transform.position = Vector3.MoveTowards(transform.position, targetPosition, followSpeed * Time.deltaTime);
        LookAtPlayer();
    }

    public void StartFollowing(Transform playerTransform)
    {
        player = playerTransform;
        canBeCommanded = true;
        isFollowing = true;
    }

    public void EnableCommands(Transform playerTransform)
    {
        player = playerTransform;
        canBeCommanded = true;
        isFollowing = false;
        GameHUD.Instance.ShowCombatMessage("E follow/wait | F ammo");
        UpdateAmmoLabel();
    }

    private void FindPlayer()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
        }
    }

    private void LookAtPlayer()
    {
        Vector3 lookDirection = player.position - transform.position;
        lookDirection.y = 0f;

        if (lookDirection != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(lookDirection);
        }
    }

    private void HandleCommandInput()
    {
        if (!canBeCommanded || player == null || Keyboard.current == null)
        {
            return;
        }

        if (Vector3.Distance(transform.position, player.position) > interactDistance)
        {
            return;
        }

        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            isFollowing = !isFollowing;
            GameHUD.Instance.ShowCombatMessage(isFollowing ? "Soldier following" : "Soldier waiting");
            UpdateAmmoLabel();
            return;
        }

        if (Keyboard.current.fKey.wasPressedThisFrame)
        {
            TryGiveAmmo();
        }
    }

    private void TryGiveAmmo()
    {
        if (ammoStock <= 0)
        {
            GameHUD.Instance.ShowCombatMessage("Soldier has no ammo left");
            return;
        }

        if (Time.time < nextAmmoGiveTime)
        {
            int secondsLeft = Mathf.CeilToInt(nextAmmoGiveTime - Time.time);
            GameHUD.Instance.ShowCombatMessage("Soldier ammo ready in " + secondsLeft + "s");
            return;
        }

        PlayerWeapon playerWeapon = player.GetComponent<PlayerWeapon>();

        if (playerWeapon == null)
        {
            playerWeapon = player.GetComponentInChildren<PlayerWeapon>();
        }

        if (playerWeapon == null)
        {
            return;
        }

        int ammoToGive = Mathf.Min(ammoGiveAmount, ammoStock);
        playerWeapon.AddReserveAmmo(ammoToGive);
        ammoStock -= ammoToGive;
        nextAmmoGiveTime = Time.time + ammoGiveInterval;
        GameHUD.Instance.ShowCombatMessage("Soldier gave +" + ammoToGive + " ammo");
        UpdateAmmoLabel();
    }

    private void UpdateAmmoLabel()
    {
        if (floatingLabel == null)
        {
            floatingLabel = GetComponent<FloatingLabel>();
        }

        if (floatingLabel != null)
        {
            floatingLabel.SetLabelText("Injured Soldier\nAmmo: " + ammoStock);
        }
    }

    private void AddAnimationDriver()
    {
        if (GetComponent<SoldierAnimationDriver>() == null)
        {
            SoldierAnimationDriver animationDriver = gameObject.AddComponent<SoldierAnimationDriver>();
            animationDriver.idleClip = idleClip;
            animationDriver.runClip = runClip;
        }
    }
}
