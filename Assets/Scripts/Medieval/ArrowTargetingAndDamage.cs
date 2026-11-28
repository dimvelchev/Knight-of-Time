
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class ArrowTargetingAndDamage : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform target;

    [Header("Damage")]
    [SerializeField] private bool enableDamage = true;
    [SerializeField] private int damage = 5;

    [Header("Movement")]
    [SerializeField] private float fallbackSpeed = 5f;

    [Header("Obstacles")]
    [SerializeField] private LayerMask obstacleLayers;

    private Rigidbody2D rb;
    private bool hasHit;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        // Find Knight automatically if no target is assigned.
        if (target == null)
        {
            KnightHealth player =
                FindObjectOfType<KnightHealth>();

            if (player != null)
                target = player.transform;
        }

        if (target == null)
        {
            Debug.LogWarning(
                "Arrow: Knight target not found!"
            );
            return;
        }

        // Preserve the speed assigned by ArrowProjectile.
        float speed = rb.linearVelocity.magnitude;

        if (speed <= 0.01f)
            speed = fallbackSpeed;

        // Calculate direction towards Knight.
        Vector2 direction =
            ((Vector2)target.position - rb.position).normalized;

        if (direction == Vector2.zero)
            return;

        rb.linearVelocity = direction * speed;

        float angle = Mathf.Atan2(
            direction.y,
            direction.x
        ) * Mathf.Rad2Deg;

        rb.rotation = angle;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        HandleHit(other);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        HandleHit(collision.collider);
    }

    private void HandleHit(Collider2D other)
    {
        if (hasHit || other == null)
            return;

        // Ignore the archer who fired the arrow.
        if (other.GetComponentInParent<ArcherController>() != null)
            return;

        // Check if the arrow hit Knight.
        KnightHealth playerHealth =
            other.GetComponentInParent<KnightHealth>();

        if (playerHealth != null)
        {
            hasHit = true;

            // Optional damage.
            if (enableDamage)
            {
                playerHealth.TakeDamage(damage);

                Debug.Log(
                    "Arrow hit Knight for " + damage + " damage!"
                );
            }
            else
            {
                Debug.Log(
                    "Arrow hit Knight - Damage Disabled!"
                );
            }

            Destroy(gameObject);
            return;
        }

        // Check obstacle collision.
        bool hitObstacle =
            (obstacleLayers.value &
            (1 << other.gameObject.layer)) != 0;

        if (hitObstacle)
        {
            hasHit = true;
            Destroy(gameObject);
        }
    }
}
