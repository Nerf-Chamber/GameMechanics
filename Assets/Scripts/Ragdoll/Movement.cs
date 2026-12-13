using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour, InputSystem_Actions.IPlayerActions
{
    private InputSystem_Actions inputActions;

    [SerializeField] private GameObject leftLeg;
    [SerializeField] private GameObject rightLeg;
    [SerializeField] private Animator anim;
    [SerializeField] private float speed = 1.5f;
    [SerializeField] private float stepWait = 0.5f;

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
        if (moveDirection > 0) 
        {
            Debug.Log("RIGHT");
            anim.Play("WalkRight");
            StartCoroutine(MoveRight(stepWait));
        }
        else if (moveDirection < 0) 
        {
            Debug.Log("LEFT");
            anim.Play("WalkLeft");
            StartCoroutine(MoveLeft(stepWait));
        }
        else { Debug.Log("IDLE"); anim.Play("Idle"); }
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
}