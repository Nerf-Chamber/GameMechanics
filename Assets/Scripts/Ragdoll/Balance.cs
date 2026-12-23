using UnityEngine;

public class Balance : MonoBehaviour
{
    public float targetRotation;
    public float force;

    private Rigidbody2D rb;

    private void Awake() { rb = gameObject.GetComponent<Rigidbody2D>(); }
    private void FixedUpdate() { rb.MoveRotation(Mathf.LerpAngle(rb.rotation, targetRotation, force * Time.fixedDeltaTime)); }
}