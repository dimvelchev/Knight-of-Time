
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

    public int CurrentHealth => currentHealth;

    [Header("Movement")]
    public float walkSpeed = 1.6f;
    public float detectionRange = 4f;
    public float chaseRange = 6f;

    [Header("Combat")]
    public float attackRange = 0.8f;
    public float attackCooldown = 0.5f;
    public int minDamage = 1;
    public int maxDamage = 2;
    public float attackDuration = 0.7f;
    public float damageDelay = 0.3f;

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

    public float flashDuration = 0.12f;

    private Rigidbody2D rb;
    private SpriteRenderer sr;

    private bool attacking;
    private bool dead;
    private bool chasingPlayer;

    private float cooldown;

    private Coroutine attackCoroutine;
    private Coroutine animationCoroutine;
    private Coroutine flashCoroutine;

    private Sprite[] currentAnimation;
    private Color originalColor;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();

        currentHealth = maxHealth;
        originalColor = sr.color;

        rb.freezeRotation = true;

        Play(idle);

        Debug.Log("Viking created. HP: " + currentHealth);
    }

    public void SetTargets(
        Transform gateTarget,
        Transform playerTarget)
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

    // ---------- Viking Attack ----------

    private IEnumerator AttackRoutine()
    {
        attacking = true;
        StopMovement();

        if (player != null)
            Face(player.position);

        Play(attack);

        yield return new WaitForSeconds(damageDelay);

        if (!dead && player != null &&
            Vector2.Distance(
                transform.position,
                player.position
            ) <= attackRange + 0.2f)
        {
            int damage = Random.Range(
                minDamage,
                maxDamage + 1
            );

            if (hasDamageArtifact)
            {
                damage = Mathf.RoundToInt(
                    damage * (1f + damageArtifactBonus)
                );
            }

            PlayerHealth health =
                player.GetComponent<PlayerHealth>();

            if (health == null)
                health = player.GetComponentInParent<PlayerHealth>();

            if (health != null)
            {
                health.TakeDamage(damage);

                Debug.Log(
                    "Viking hit Knight for " + damage +
                    " damage!"
                );
            }
            else
            {
                Debug.LogError(
                    "PlayerHealth not found on Knight!"
                );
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

    // ---------- Receive Damage ----------

    public void TakeDamage(int damage)
    {
        if (dead || damage <= 0)
            return;

        currentHealth = Mathf.Max(
            0,
            currentHealth - damage
        );

        Debug.Log(
            "VIKING RECEIVED DAMAGE: " + damage +
            " | HP LEFT: " + currentHealth +
            "/" + maxHealth
        );

        if (flashCoroutine != null)
            StopCoroutine(flashCoroutine);

        flashCoroutine = StartCoroutine(DamageFlash());

        if (currentHealth <= 0)
            Die();
    }

    private IEnumerator DamageFlash()
    {
        sr.color = damageColor;

        yield return new WaitForSeconds(flashDuration);

        if (!dead)
            sr.color = originalColor;

        flashCoroutine = null;
    }

    // ---------- Death ----------

    private void Die()
    {
        if (dead)
            return;

        dead = true;
        attacking = false;

        StopMovement();

        if (attackCoroutine != null)
            StopCoroutine(attackCoroutine);

        if (flashCoroutine != null)
            StopCoroutine(flashCoroutine);

        sr.color = originalColor;

        Play(death);

        Debug.Log("VIKING DIED!");

        Destroy(gameObject, 1f);
    }

    // ---------- Movement ----------

    private void StopMovement()
    {
        rb.linearVelocity = Vector2.zero;
    }

    private void Face(Vector3 position)
    {
        sr.flipX = position.x < transform.position.x;
    }

    // ---------- Animation ----------

    private void Play(Sprite[] frames)
    {
        if (frames == null || frames.Length == 0)
            return;

        if (currentAnimation == frames &&
            animationCoroutine != null)
            return;

        if (animationCoroutine != null)
            StopCoroutine(animationCoroutine);

        currentAnimation = frames;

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

    private bool GameplayActive
    {
        get
        {
            return gameObject.activeInHierarchy;
        }
    }
}
