using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCameraMode : MonoBehaviour
{
    public Camera playerCamera;
    public Vector3 firstPersonPosition = new Vector3(0f, 0.75f, 0f);
    public Vector3 thirdPersonPosition = new Vector3(0f, 2.2f, -5.2f);
    public float cameraMoveSpeed = 10f;
    public float walkBobSpeed = 11f;
    public float walkBobAmount = 0.14f;
    public float sprintBobMultiplier = 1.75f;
    public AnimationClip bodyIdleClip;
    public AnimationClip bodyRunClip;
    public AnimationClip bodyShootClip;

    private bool thirdPerson;
    private Transform weaponVisual;
    private Transform handsVisual;
    private Transform bodyVisual;
    private SoldierAnimationDriver bodyAnimationDriver;
    private Renderer[] playerRenderers;
    private float bobTimer;

    private void Start()
    {
        if (playerCamera == null)
        {
            playerCamera = GetComponentInChildren<Camera>();
        }

        if (playerCamera != null)
        {
            weaponVisual = playerCamera.transform.Find("WeaponVisual_AKM");
            handsVisual = playerCamera.transform.Find("WeaponHands");
            bodyVisual = transform.Find("ThirdPersonBody");
            playerCamera.transform.localPosition = firstPersonPosition;
        }

        playerRenderers = GetComponentsInChildren<Renderer>();
        AddBodyAnimationDriver();
        SetThirdPersonObjects(false);
    }

    private void Update()
    {
        if (playerCamera == null)
        {
            return;
        }

        if (Keyboard.current != null && Keyboard.current.vKey.wasPressedThisFrame)
        {
            thirdPerson = !thirdPerson;

            if (weaponVisual == null)
            {
                weaponVisual = playerCamera.transform.Find("WeaponVisual_AKM");
            }

            if (handsVisual == null)
            {
                handsVisual = playerCamera.transform.Find("WeaponHands");
            }

            if (bodyVisual == null)
            {
                bodyVisual = transform.Find("ThirdPersonBody");
            }

            SetThirdPersonObjects(thirdPerson);

            GameHUD.Instance.ShowCombatMessage(thirdPerson ? "Third person camera" : "First person camera");
        }

        Vector3 targetPosition = thirdPerson ? thirdPersonPosition : firstPersonPosition;
        targetPosition += GetBobOffset();
        playerCamera.transform.localPosition = Vector3.Lerp(playerCamera.transform.localPosition, targetPosition, cameraMoveSpeed * Time.deltaTime);
    }

    private Vector3 GetBobOffset()
    {
        if (Keyboard.current == null)
        {
            bobTimer = 0f;
            return Vector3.zero;
        }

        bool isMoving =
            Keyboard.current.wKey.isPressed ||
            Keyboard.current.aKey.isPressed ||
            Keyboard.current.sKey.isPressed ||
            Keyboard.current.dKey.isPressed;

        if (!isMoving)
        {
            bobTimer = 0f;
            return Vector3.zero;
        }

        float sprintMultiplier = Keyboard.current.leftShiftKey.isPressed ? sprintBobMultiplier : 1f;
        bobTimer += Time.deltaTime * walkBobSpeed * sprintMultiplier;
        float yBob = Mathf.Sin(bobTimer) * walkBobAmount * sprintMultiplier;
        float xBob = Mathf.Cos(bobTimer * 0.5f) * walkBobAmount * 0.45f;
        return new Vector3(xBob, yBob, 0f);
    }

    private void SetThirdPersonObjects(bool showThirdPerson)
    {
        if (weaponVisual != null)
        {
            weaponVisual.gameObject.SetActive(!showThirdPerson);
        }

        if (handsVisual != null)
        {
            handsVisual.gameObject.SetActive(!showThirdPerson);
        }

        if (bodyVisual != null)
        {
            bodyVisual.gameObject.SetActive(showThirdPerson);
        }

        if (playerRenderers == null)
        {
            return;
        }

        foreach (Renderer playerRenderer in playerRenderers)
        {
            if (playerRenderer == null)
            {
                continue;
            }

            if (weaponVisual != null && playerRenderer.transform.IsChildOf(weaponVisual))
            {
                continue;
            }

            if (handsVisual != null && playerRenderer.transform.IsChildOf(handsVisual))
            {
                continue;
            }

            if (bodyVisual != null && playerRenderer.transform.IsChildOf(bodyVisual))
            {
                continue;
            }

            playerRenderer.enabled = false;
        }
    }

    public void PlayBodyShootAnimation()
    {
        if (bodyAnimationDriver != null)
        {
            bodyAnimationDriver.PlayShoot();
        }
    }

    private void AddBodyAnimationDriver()
    {
        if (bodyVisual == null)
        {
            bodyVisual = transform.Find("ThirdPersonBody");
        }

        if (bodyVisual == null || bodyIdleClip == null || bodyRunClip == null)
        {
            return;
        }

        bodyAnimationDriver = GetComponent<SoldierAnimationDriver>();

        if (bodyAnimationDriver == null)
        {
            bodyAnimationDriver = gameObject.AddComponent<SoldierAnimationDriver>();
        }

        bodyAnimationDriver.visualRoot = bodyVisual;
        bodyAnimationDriver.idleClip = bodyIdleClip;
        bodyAnimationDriver.runClip = bodyRunClip;
        bodyAnimationDriver.shootClip = bodyShootClip;
    }
}
