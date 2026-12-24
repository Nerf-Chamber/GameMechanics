using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using UnityEngine;
using UnityEngine.InputSystem;

public enum PlayerState
{
    Walking,
    Jumping,
    Idle,
}

public class Movement : MonoBehaviour, InputSystem_Actions.IPlayerActions
{
    private const float ForceMultiplier = 1000f;

    [Header("References")]
    [SerializeField] private Rigidbody2D ragdollRb;
    [SerializeField] private Rigidbody2D leftLegRb;
    [SerializeField] private Rigidbody2D rightLegRb;
    [SerializeField] private Transform playerTransform;
    [SerializeField] private Animator anim;

    [Header("Arms Movement")]
    [SerializeField] private Dictionary<Transform, Balance> armsDictionary;
    [SerializeField] private int armsForce;

    [Header("Ground Check")]
    [SerializeField] private LayerMask groundMask;
    [SerializeField] private float raycastDistance;

    [Header("Movement")]
    [SerializeField] private float speed;
    [SerializeField] private float stepWait;
    [SerializeField] private float jumpForce;

    [Header("Grenades")]
    [SerializeField] private Grenade grenadePrefab;
    [SerializeField] private GameObject originForGrenades;
    [SerializeField] private Rigidbody2D originHandRB;

    private Pool<Grenade> pool;
    private Grenade heldGrenade;

    private InputSystem_Actions inputActions;
    private WaitForSeconds stepDelay;
    private Coroutine stepRoutine;

    private Vector2 aimingPoint;
    private bool isAiming;

    private float moveDirection;
    private string currentAnimation;

    private void Awake()
    {
        inputActions = new InputSystem_Actions();
        inputActions.Player.SetCallbacks(this);

        stepDelay = new WaitForSeconds(stepWait);
        pool = new Pool<Grenade>(grenadePrefab, null);
    }

    private void OnEnable() => inputActions.Enable();
    private void OnDisable() => inputActions.Disable();

    private void FixedUpdate()
    {
        PlayerState state = GetPlayerState();
        UpdateAnimation(state);

        if (state == PlayerState.Walking && stepRoutine == null)
            stepRoutine = StartCoroutine(StepRoutine(moveDirection));
    }
    private void LateUpdate()
    {
        if (!isAiming) return;

        SetArmsForce(armsForce);
        SetArmsTargetRotation(aimingPoint);
    }

    // ---------------- INTERFACE IMPLEMENTATION ----------------
    public void OnMove(InputAction.CallbackContext context) { moveDirection = context.performed ? context.ReadValue<Vector2>().x : 0f; }
    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.performed && IsGrounded())
            ragdollRb.AddForce(Vector2.up * jumpForce);
    }
    public void OnActivateArms(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            isAiming = true;
            aimingPoint = Camera.main.ScreenToWorldPoint(context.ReadValue<Vector2>());
        }
        else 
        {
            isAiming = false;
            SetArmsForce(0); 
        }
    }
    public void OnSpawnGrenade(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            if (heldGrenade != null) return;

            Transform hand = originForGrenades.transform;

            heldGrenade = pool.Get(hand.position, hand.rotation);
            heldGrenade.SetPool(pool);

            // Temporarily unable grenade phyisics
            Rigidbody2D rb = heldGrenade.GetComponent<Rigidbody2D>();
            rb.simulated = false;

            heldGrenade.transform.SetParent(hand);
            heldGrenade.transform.localPosition = Vector3.zero;
        }
        else if (context.canceled)
        {
            if (heldGrenade == null) return;

            heldGrenade.transform.SetParent(null);

            Rigidbody2D rb = heldGrenade.GetComponent<Rigidbody2D>();
            rb.simulated = true;

            // Take velocity of hand for the grenade throw
            rb.linearVelocity = originHandRB.GetPointVelocity(heldGrenade.transform.position);
            rb.angularVelocity = originHandRB.angularVelocity;

            heldGrenade = null;
        }
    }

    // ---------------- MOVEMENT ----------------
    private IEnumerator StepRoutine(float direction)
    {
        // Moving right: left leg first, then right. Moving left: the opposite.
        Rigidbody2D firstLeg = direction > 0 ? leftLegRb : rightLegRb;
        Rigidbody2D secondLeg = direction > 0 ? rightLegRb : leftLegRb;

        ApplyStepForce(firstLeg, direction);
        yield return stepDelay;
        ApplyStepForce(secondLeg, direction);

        stepRoutine = null;
    }
    private void ApplyStepForce(Rigidbody2D leg, float direction) { leg.AddForce(Vector2.right * (direction * speed * ForceMultiplier * Time.fixedDeltaTime)); }

    // ---------------- STATE ----------------
    private PlayerState GetPlayerState()
    {
        if (!IsGrounded()) return PlayerState.Jumping;
        if (moveDirection != 0f) return PlayerState.Walking;
        return PlayerState.Idle;
    }
    private void UpdateAnimation(PlayerState state)
    {
        string animation = state switch
        {
            PlayerState.Jumping => "Jump",
            PlayerState.Walking => moveDirection > 0 ? "WalkRight" : "WalkLeft",
            _ => "Idle"
        };

        if (animation == currentAnimation) return;

        currentAnimation = animation;
        anim.Play(currentAnimation);
    }

    // ---------------- HELPER METHODS ----------------
    private bool IsGrounded() { return Physics2D.Raycast(playerTransform.position, Vector2.down, raycastDistance, groundMask); }
    private float calculateArmRotation(Vector2 clickPoint, Transform transform)
    {
        Vector2 direction = (clickPoint - (Vector2)transform.position).normalized;

        float radians = Mathf.Atan2(direction.y, direction.x);
        return radians * (180f / Mathf.PI) + 90; //degrees
    }
    private void SetArmsTargetRotation(Vector2 clickPoint)
    {
        foreach (var component in armsDictionary)
            component.Value.targetRotation = calculateArmRotation(clickPoint, component.Key);
    }
    private void SetArmsForce(int force)
    {
        foreach (var component in armsDictionary)
            component.Value.force = force;
    }
}