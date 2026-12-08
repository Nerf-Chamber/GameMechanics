using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : Character, InputSystem_Actions.IPlayerActions
{
    private InputSystem_Actions inputActions;

    [SerializeField] private float walkSpeed;
    [SerializeField] private float runSpeed;

    private PlayerState playerState = PlayerState.Idle;

    private float direction;
    private bool isPreparedForRun;
    private bool jumpRequested;

    public static event Action OnInteractPressed;

    protected override void Awake()
    {
        base.Awake();
        inputActions = new InputSystem_Actions();
        inputActions.Player.SetCallbacks(this);
    }

    private void OnEnable() => inputActions.Enable();
    private void OnDisable() => inputActions.Disable();

    private void FixedUpdate()
    {
        if (DialogManager.GetInstance().dialogIsPlaying) return;

        bool isGrounded = _jump.IsGrounded(transform.position);

        if (jumpRequested && isGrounded)
        {
            _jump.Jump();
            isGrounded = false;
        }
        jumpRequested = false;

        UpdateState(isGrounded);
        ApplyMovement();
    }

    private void UpdateState(bool isGrounded)
    {
        if (!isGrounded)
        {
            playerState = PlayerState.InTheAir;
            return;
        }

        if (direction == 0) playerState = PlayerState.Idle;
        else playerState = isPreparedForRun ? PlayerState.Run : PlayerState.Walk;
    }

    private void ApplyMovement()
    {
        switch (playerState)
        {
            case PlayerState.Walk:
                _move.Move(direction, walkSpeed);
                break;

            case PlayerState.Run:
                _move.Move(direction, runSpeed);
                break;

            case PlayerState.InTheAir:
                _move.Move(direction, isPreparedForRun ? runSpeed : walkSpeed);
                break;

            case PlayerState.Idle:
                break;
        }
    }

    // ----------------------------------------- INTERFACE IMPLEMENTATION
    public void OnMove(InputAction.CallbackContext context)
    {
        direction = Mathf.Round(context.ReadValue<Vector2>().x);
    }

    public void OnPrepareRun(InputAction.CallbackContext context)
    {
        if (context.performed) isPreparedForRun = true;
        else if (context.canceled) isPreparedForRun = false;
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.performed) jumpRequested = true;
    }

    public void OnInteract(InputAction.CallbackContext context)
    {
        if (context.performed) OnInteractPressed?.Invoke();
    }
}