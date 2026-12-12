using UnityEngine;

public class Grenade : MonoBehaviour
{
    [SerializeField] private GameObject explosionPrefab;
    [SerializeField] private LayerMask interactLayer;
    [SerializeField] private float radius;
    [SerializeField] private float explosionTime;
    [SerializeField] private int explosionForce;

    private float explosionTimer;

    private void FixedUpdate()
    {
        explosionTimer += Time.fixedDeltaTime;

        if (explosionTimer >= explosionTime)
        {
            Collider2D[] collisions = Physics2D.OverlapCircleAll(transform.position, radius, interactLayer); 
            foreach(Collider2D collider in collisions)
            {
                if (collider.TryGetComponent<Rigidbody2D>(out Rigidbody2D rb))
                {
                    Vector2 direction = rb.transform.position - transform.position;
                    rb.AddForce(direction.normalized * explosionForce);
                }
            }

            //explosion effect
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            Destroy(gameObject);
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}