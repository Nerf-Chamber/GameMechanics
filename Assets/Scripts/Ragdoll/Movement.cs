using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour, InputSystem_Actions.IPlayerActions
{
    private InputSystem_Actions inputActions;

    [SerializeField] private GameObject leftLeg;
    [SerializeField] private GameObject rightLeg;
    [SerializeField] private Transform playerTransform;
    [SerializeField] private Rigidbody2D ragdollRb;
    [SerializeField] private Animator anim;

    [SerializeField] private LayerMask groundMask;

    [SerializeField] private float speed;
    [SerializeField] private float stepWait;
    [SerializeField] private float jumpForce;
    [SerializeField] private float raycastDistance;

    private Rigidbody2D leftLegRb;
    private Rigidbody2D rightLegRb;
    private float moveDirection;

    private void Awake()
    {
        inputActions = new InputSystem_Actions();
        inputActions.Player.SetCallbacks(this);

        leftLegRb = leftLeg.GetComponent<Rigidbody2D>();
        rightLegRb = rightLeg.GetComponent<Rigidbody2D>();

        moveDirection = 0f;
    }

    private void OnEnable() => inputActions.Enable();
    private void OnDisable() => inputActions.Disable();

    private void FixedUpdate()
    {
        switch (ManagePlayerState())
        {
            case PlayerState.Walking:
                if (moveDirection > 0)
                {
                    anim.Play("WalkRight");
                    StartCoroutine(MoveRight(stepWait));
                }
                else if (moveDirection < 0)
                {
                    anim.Play("WalkLeft");
                    StartCoroutine(MoveLeft(stepWait));
                }
                break;

            case PlayerState.Jumping:
                anim.Play("Jump");
                break;

            case PlayerState.Idle:
                anim.Play("Idle");
                break;
        }
    }

    private IEnumerator MoveRight(float seconds)
    {
        leftLegRb.AddForce(Vector2.right * (speed * 1000) * Time.fixedDeltaTime);
        yield return new WaitForSeconds(seconds);
        rightLegRb.AddForce(Vector2.right * (speed * 1000) * Time.fixedDeltaTime);
    }
    private IEnumerator MoveLeft(float seconds)
    {
        rightLegRb.AddForce(Vector2.left * (speed * 1000) * Time.fixedDeltaTime);
        yield return new WaitForSeconds(seconds);
        leftLegRb.AddForce(Vector2.left * (speed * 1000) * Time.fixedDeltaTime);
    }

    // ---------------- INTERFACE IMPLEMENTATION ----------------
    public void OnMove(InputAction.CallbackContext context)
    {
        if (context.performed) moveDirection = context.ReadValue<Vector2>().x;
        else moveDirection = 0;
    }
    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.performed && IsGrounded())
            ragdollRb.AddForce(Vector2.up * jumpForce);
    }

    // ---------------- MANAGE METHODS ----------------
    private PlayerState ManagePlayerState()
    {
        if (!IsGrounded()) return PlayerState.Jumping;
        else if (moveDirection != 0) return PlayerState.Walking;
        else return PlayerState.Idle;
    }

    // ---------------- HELPER METHODS ----------------
    private bool IsGrounded() { return Physics2D.Raycast(playerTransform.position, Vector2.down, raycastDistance, groundMask); }
}

public enum PlayerState
{
    Walking,
    Jumping,
    Idle,
}