using System.Collections;
using UnityEngine;

public class Grenade : MonoBehaviour
{
    [SerializeField] private ParticleSystem explosionEffect;
    [SerializeField] private LayerMask interactLayer;
    [SerializeField] private float radius;
    [SerializeField] private float explosionTime;
    [SerializeField] private int explosionForce;

    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rb;
    private float explosionTimer;
    private bool exploded;

    private Pool<Grenade> pool;

    private void Awake()
    {
        spriteRenderer = gameObject.GetComponent<SpriteRenderer>();
        rb = gameObject.GetComponent<Rigidbody2D>();
    }
    public void SetPool(Pool<Grenade> pool) { this.pool = pool; }

    private void OnEnable()
    {
        explosionTimer = 0f;
        exploded = false;

        spriteRenderer.enabled = true;
        rb.simulated = true;
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;

        explosionEffect.Clear();
    }

    private void FixedUpdate()
    {
        if (exploded) return;

        explosionTimer += Time.fixedDeltaTime;
        if (explosionTimer >= explosionTime) Explode();
    }

    private void Explode()
    {
        exploded = true;

        Collider2D[] collisions = Physics2D.OverlapCircleAll(transform.position, radius, interactLayer);
        foreach (Collider2D collider in collisions)
        {
            if (collider.TryGetComponent<Rigidbody2D>(out Rigidbody2D targetRb))
            {
                Vector2 direction = targetRb.transform.position - transform.position;
                targetRb.AddForce(direction.normalized * explosionForce);
            }
        }

        spriteRenderer.enabled = false;
        rb.simulated = false;

        explosionEffect.Play();
        StartCoroutine(DisableWhenExplosionEnds());
    }

    private IEnumerator DisableWhenExplosionEnds ()
    {
        yield return new WaitWhile(() => explosionEffect.IsAlive());
        if (pool != null) { pool.Push(this); }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}