
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer),
                  typeof(Rigidbody2D),
                  typeof(BoxCollider2D))]
public class VikingEnemyReady : MonoBehaviour
{
    [Header("Health")]
    public int maxHealth = 2;
    private int currentHealth;

    [Header("Movement")]
    public float walkSpeed = 1.6f;
    public float detectionRange = 4f;
    public float chaseRange = 6f;

    [Header("Combat")]
    public float attackRange = 0.8f;
    public float attackCooldown = 1f;
    public float attackDuration = 0.7f;
    public float damageDelay = 0.3f;
    public int minDamage = 5;
    public int maxDamage = 10;

    [Header("Artifact Bonus")]
    public bool hasDamageArtifact = false;
    public float damageArtifactBonus = 0.1f;

    [Header("Targets")]
    public Transform gate;
    public Transform player;

    [Header("Animations")]
    public Sprite[] idle;
    public Sprite[] walk;
    public Sprite[] attack;
    public Sprite[] death;
    public float fps = 8f;

    [Header("Damage Effect")]
    public Color damageColor =
        new Color(1f, 0.35f, 0.35f);

    private Rigidbody2D rb;
    private SpriteRenderer sr;

    private bool attacking;
    private bool dead;
    private bool chasingPlayer;

    private float cooldown;

    private Coroutine attackCoroutine;
    private Coroutine animationCoroutine;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();

        currentHealth = maxHealth;

        rb.freezeRotation = true;

        Play(idle);
    }


    public void SetTargets(Transform gateTarget, Transform playerTarget)
    {
        gate = gateTarget;
        player = playerTarget;
    }


    private void Start()
    {
        if (player == null)
        {
            GameObject knight =
                GameObject.FindGameObjectWithTag("Player");

            if (knight != null)
                player = knight.transform;
        }
    }



    private void Update()
    {
        if (dead)
            return;

        cooldown -= Time.deltaTime;

        SelectTarget();

        if (attacking)
        {
            if (player != null &&
                chasingPlayer &&
                Vector2.Distance(transform.position,
                    player.position) > attackRange + 0.1f)
            {
                CancelAttack();
            }

            return;
        }

        if (chasingPlayer && player != null)
        {
            float distance = Vector2.Distance(
                transform.position,
                player.position
            );

            Face(player.position);

            if (distance <= attackRange && cooldown <= 0f)
            {
                attackCoroutine =
                    StartCoroutine(AttackRoutine());
            }
            else if (distance > attackRange)
            {
                Play(walk);
            }
        }
        else if (gate != null)
        {
            Play(walk);
            Face(gate.position);
        }
        else
        {
            Play(idle);
        }
    }

    private void FixedUpdate()
    {
        if (dead || attacking || !GameplayActive)
        {
            StopMovement();
            return;
        }

        SelectTarget();

        Transform target = chasingPlayer ? player : gate;

        if (target == null)
        {
            StopMovement();
            return;
        }

        float distance = Vector2.Distance(
            rb.position,
            target.position
        );

        float stopDistance =
            chasingPlayer ? attackRange : 0.05f;

        if (distance <= stopDistance)
        {
            StopMovement();
            return;
        }

        Vector2 direction =
            ((Vector2)target.position - rb.position).normalized;

        float movement = Mathf.Min(
            walkSpeed * Time.fixedDeltaTime,
            distance - stopDistance
        );

        rb.MovePosition(
            rb.position + direction * movement
        );
    }

    private void SelectTarget()
    {
        if (player != null &&
            player.gameObject.activeInHierarchy)
        {
            float distance = Vector2.Distance(
                transform.position,
                player.position
            );

            if (distance <= detectionRange)
                chasingPlayer = true;
            else if (distance > chaseRange)
                chasingPlayer = false;
        }
        else
        {
            chasingPlayer = false;
        }
    }

    private IEnumerator AttackRoutine()
    {
        attacking = true;
        StopMovement();

        Face(player.position);
        Play(attack);

        yield return new WaitForSeconds(damageDelay);

        if (!dead && player != null &&
            Vector2.Distance(transform.position,
                player.position) <= attackRange + 0.2f)
        {
            int damage = hasDamageArtifact ? 10 : 5;

            // Uses the existing PlayerHealth script.
            PlayerHealth health =
                player.GetComponent<PlayerHealth>();

            if (health == null)
            {
                health = player.GetComponentInParent<PlayerHealth>();
            }

            if (health != null)
            {
                health.TakeDamage(damage);
                Debug.Log("Viking hit Knight for " + damage + " damage!");
            }
            else
            {
                Debug.LogError("PlayerHealth not found on Knight!");
            }
        }

        yield return new WaitForSeconds(
            Mathf.Max(0f, attackDuration - damageDelay)
        );

        attacking = false;
        cooldown = attackCooldown;
        attackCoroutine = null;

        if (!dead)
            Play(idle);
    }

    private void CancelAttack()
    {
        if (attackCoroutine != null)
            StopCoroutine(attackCoroutine);

        attackCoroutine = null;
        attacking = false;
        cooldown = 0.2f;

        Play(walk);
    }

    private void StopMovement()
    {
        rb.linearVelocity = Vector2.zero;
    }

    private void Face(Vector3 position)
    {
        sr.flipX = position.x < transform.position.x;
    }

    private void Play(Sprite[] frames)
    {
        if (frames == null || frames.Length == 0)
            return;

        if (animationCoroutine != null)
            StopCoroutine(animationCoroutine);

        animationCoroutine =
            StartCoroutine(Animate(frames));
    }

    private IEnumerator Animate(Sprite[] frames)
    {
        int index = 0;

        while (true)
        {
            sr.sprite = frames[index];

            yield return new WaitForSeconds(
                1f / Mathf.Max(fps, 1f)
            );

            index = (index + 1) % frames.Length;
        }
    }

    public void TakeDamage(int damage)
    {
        if (dead)
            return;

        currentHealth -= damage;

        if (currentHealth <= 0)
            Die();
    }

    private void Die()
    {
        dead = true;
        attacking = false;

        StopMovement();

        if (attackCoroutine != null)
            StopCoroutine(attackCoroutine);

        if (animationCoroutine != null)
            StopCoroutine(animationCoroutine);

        Play(death);

        Destroy(gameObject, 1f);
    }

    private bool GameplayActive
    {
        get
        {
            return gameObject.activeInHierarchy;
        }
    }
}
