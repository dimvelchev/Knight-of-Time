
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class BossMagicProjectile : MonoBehaviour
{
    [Header("Projectile Settings")]
    public float lifetime = 5f;
    public GameObject impactEffect;
    public LayerMask obstacleLayers;

    private Rigidbody2D rb;
    private Transform target;
    private int damage;
    private bool hasHit;

    private string damageMethod = "TakeDamage";

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;

        GetComponent<Collider2D>().isTrigger = true;
    }

    private void Start()
    {
        Destroy(gameObject, lifetime);
    }

    public void Initialize(
        Vector2 direction,
        float speed,
        int projectileDamage,
        Transform player,
        string playerDamageMethod)
    {
        target = player;
        damage = projectileDamage;
        damageMethod = playerDamageMethod;

        rb.linearVelocity = direction.normalized * speed;

        float angle = Mathf.Atan2(
            direction.y,
            direction.x
        ) * Mathf.Rad2Deg;

        transform.rotation =
            Quaternion.Euler(0f, 0f, angle);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasHit)
            return;

        bool hitPlayer =
            target != null &&
            (other.transform == target ||
             other.transform.IsChildOf(target));

        if (hitPlayer)
        {
            hasHit = true;

            target.SendMessage(
                damageMethod,
                damage,
                SendMessageOptions.DontRequireReceiver
            );

            Hit();
            return;
        }

        bool hitObstacle =
            (obstacleLayers.value &
            (1 << other.gameObject.layer)) != 0;

        if (hitObstacle)
        {
            hasHit = true;
            Hit();
        }
    }

    private void Hit()
    {
        rb.linearVelocity = Vector2.zero;

        if (impactEffect != null)
        {
            GameObject effect = Instantiate(
                impactEffect,
                transform.position,
                Quaternion.identity
            );

            Destroy(effect, 2f);
        }

        Destroy(gameObject);
    }
}

