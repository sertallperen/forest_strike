using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerZoom : MonoBehaviour
{
    public Camera playerCamera;
    public float normalFieldOfView = 60f;
    public float zoomFieldOfView = 32f;
    public float zoomSpeed = 12f;

    private void Start()
    {
        if (playerCamera == null)
        {
            playerCamera = GetComponentInChildren<Camera>();
        }

        if (playerCamera != null)
        {
            normalFieldOfView = playerCamera.fieldOfView;
        }
    }

    private void Update()
    {
        if (playerCamera == null || Mouse.current == null)
        {
            return;
        }

        float targetFieldOfView = Mouse.current.rightButton.isPressed ? zoomFieldOfView : normalFieldOfView;
        playerCamera.fieldOfView = Mathf.Lerp(playerCamera.fieldOfView, targetFieldOfView, zoomSpeed * Time.deltaTime);
    }
}
