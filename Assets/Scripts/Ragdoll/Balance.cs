using UnityEngine;

public class Balance : MonoBehaviour
{
    [SerializeField] private float targetRotation;
    [SerializeField] private float force;

    private Rigidbody2D rb;

    private void Awake() { rb = gameObject.GetComponent<Rigidbody2D>(); }
    private void FixedUpdate() { rb.MoveRotation(Mathf.LerpAngle(rb.rotation, targetRotation, force * Time.fixedDeltaTime)); }
}