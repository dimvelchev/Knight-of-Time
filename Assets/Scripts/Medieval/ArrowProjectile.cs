using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class ArrowProjectile : MonoBehaviour
{
    [Header("Arrow Settings")]
    [SerializeField] private float speed = 3.5f;
    [SerializeField] private float lifeTime = 5f;
    [SerializeField] private int damage = 1;
    [SerializeField] private float extraDistance = 0.5f;

    [Header("Collision Settings")]
    [SerializeField] private LayerMask obstacleLayers;

    private Rigidbody2D rb;
    private Transform target;
    private bool hasHit;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;

        GetComponent<Collider2D>().isTrigger = true;
    }

    public void LaunchAt(Transform player)
    {
        if (player == null)
        {
            Destroy(gameObject);
            return;
        }

        target = player;

        Vector2 direction =
            (Vector2)player.position - rb.position;

        float distance = direction.magnitude;
        float actualSpeed = Mathf.Max(0.01f, speed);

        float dynamicLifeTime =
            (distance + Mathf.Max(0f, extraDistance))
            / actualSpeed;

        SetMovement(direction);

        Destroy(gameObject, dynamicLifeTime);
    }

    public void Launch(Vector2 direction)
    {
        SetMovement(direction);
        Destroy(gameObject, lifeTime);
    }

    private void SetMovement(Vector2 direction)
    {
        direction = direction.normalized;

        float angle = Mathf.Atan2(
            direction.y,
            direction.x
        ) * Mathf.Rad2Deg;

        rb.rotation = angle;

        rb.linearVelocity =
            direction * Mathf.Max(0.01f, speed);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasHit)
            return;

        GameObject hitObject =
            other.attachedRigidbody != null
            ? other.attachedRigidbody.gameObject
            : other.gameObject;

        bool hitPlayer =
            hitObject.CompareTag("Player") ||
            (target != null &&
             (hitObject.transform == target ||
              other.transform.IsChildOf(target)));

        if (hitPlayer)
        {
            hasHit = true;

            GameObject damageTarget =
                target != null
                ? target.gameObject
                : hitObject;

            damageTarget.SendMessage(
                "TakeDamage",
                damage,
                SendMessageOptions.DontRequireReceiver
            );

            Debug.Log("Arrow hit player. Damage: " + damage);

            rb.linearVelocity = Vector2.zero;

            Destroy(gameObject);
            return;
        }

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