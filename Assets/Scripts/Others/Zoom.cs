using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class Zoom : MonoBehaviour, InputSystem_Actions.IPlayerActions
{
    private InputSystem_Actions inputActions;

    [SerializeField] private CinemachineCamera closeCamera;
    [SerializeField] private CinemachineCamera farCamera;

    private bool isClose;

    private void Awake()
    {
        inputActions = new InputSystem_Actions();
        inputActions.Player.SetCallbacks(this);

        isClose = closeCamera.Priority > farCamera.Priority;
    }

    private void OnEnable() => inputActions.Enable();
    private void OnDisable() => inputActions.Disable();

    public void OnZoom(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            closeCamera.Priority = isClose ? closeCamera.Priority - 1 : closeCamera.Priority + 1;
            farCamera.Priority = isClose ? farCamera.Priority + 1 : farCamera.Priority - 1;

            isClose = closeCamera.Priority > farCamera.Priority;
        }
    }
}
