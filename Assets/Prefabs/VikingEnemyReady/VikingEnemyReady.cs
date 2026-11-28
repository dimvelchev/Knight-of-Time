using System.Collections;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer),
                  typeof(Rigidbody2D),
                  typeof(BoxCollider2D))]
public class VikingEnemyReady : MonoBehaviour
{
    [Header("Health")]
    public int maxHealth = 2;

    [Header("Movement")]
    public float walkSpeed = 1.6f;
    public float detectionRange = 4f;
    public float chaseRange = 6f;
    private bool chasingPlayer;

    [Header("Runtime Debug (read only during gameplay)")]
    [SerializeField] private string aiState;
    [SerializeField] private float playerDistance;
    [SerializeField] private Vector2 requestedVelocity;

    [Header("Combat")]
    public float attackRange = 0.8f;
    public float attackCooldown = 1f;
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

    public float flashDuration = 0.12f;

    private int hp;
    private int frame;
    private float elapsed;
    private float cooldown;

    private bool dead;
    private bool attacking;
    private bool hitApplied;

    private Sprite[] current;
    private SpriteRenderer sr;
    private Rigidbody2D rb;
    private Collider2D col;

    private Color originalColor;
    private Coroutine flashRoutine;
    private Transform target;

    private PlayerHealth playerHealth;
    private VikingsLevelManager levelManager;

    public bool IsDead => dead;

    private bool GameplayActive =>
        levelManager == null || levelManager.IsPlaying;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();

        hp = maxHealth;
        originalColor = sr.color;

        rb.gravityScale = 0f;
        rb.freezeRotation = true;

        int enemyLayer = LayerMask.NameToLayer("Enemy");

        if (enemyLayer >= 0)
            gameObject.layer = enemyLayer;

        sr.sortingLayerName = "WorldObjects";

        levelManager =
            FindFirstObjectByType<VikingsLevelManager>();

        Play(idle);
    }

    private void Start()
    {
        FindTargets();
    }

    // ---------- Targets ----------

    private void FindTargets()
    {
        if (player != null)
        {
            playerHealth =
                player.GetComponentInParent<PlayerHealth>();
        }

        if (playerHealth == null)
        {
            playerHealth =
                FindFirstObjectByType<PlayerHealth>();
        }

        if (playerHealth != null)
            player = playerHealth.transform;

        if (gate == null)
        {
            GameObject gateObject =
                GameObject.Find("GateTarget");

            if (gateObject != null)
                gate = gateObject.transform;
        }
    }

    public void SetTargets(
        Transform gateTarget,
        Transform playerTarget)
    {
        gate = gateTarget;
        player = playerTarget;

        FindTargets();
    }

    public void SetDamageArtifact(bool hasArtifact)
    {
        hasDamageArtifact = hasArtifact;
    }

    // ---------- Main Update ----------

    private void Update()
    {
        if (dead)
        {
            UpdateAnimation();
            return;
        }

        if (!GameplayActive)
        {
            attacking = false;
            target = null;

            Play(idle);
            UpdateAnimation();

            return;
        }

        cooldown -= Time.deltaTime;

        SelectTarget();

        if (attacking && (target != player || player == null ||
            Vector2.Distance(transform.position, player.position) > attackRange + 0.02f))
        {
            attacking = false;
            cooldown = attackCooldown;
            Play(idle);
        }

        if (!attacking)
        {

            if (target != null)
            {
                Face(target.position);

                float distance = Vector2.Distance(
                    transform.position,
                    target.position
                );

                if (target == player &&
                    distance <= attackRange + 0.02f)
                {
                    if (cooldown <= 0f)
                        StartAttack();
                    else
                        Play(idle);
                }
                else if (distance > 0.05f)
                {
                    Play(walk);
                }
                else
                {
                    Play(idle);
                }
            }
            else
            {
                Play(idle);
            }
        }

        UpdateAnimation();
    }

    // ---------- Enemy AI ----------

    private void SelectTarget()
    {
        if (player == null || playerHealth == null ||
            playerHealth.IsDead || !player.gameObject.activeInHierarchy)
        {
            chasingPlayer = false;
            target = gate;
            return;
        }

        float distance = Vector2.Distance(transform.position, player.position);
        if (distance <= detectionRange)
            chasingPlayer = true;
        else if (distance > Mathf.Max(detectionRange, chaseRange))
            chasingPlayer = false;

        target = chasingPlayer ? player : gate;
    }

    private void FixedUpdate()
    {
        if (dead) return;

        if (!GameplayActive)
        {
            StopMovement("Waiting");
            return;
        }

        SelectTarget();
        playerDistance = player != null
            ? Vector2.Distance(rb.position, player.position) : -1f;

        if (target == null)
        {
            StopMovement("No target");
            return;
        }

        Vector2 delta = (Vector2)target.position - rb.position;
        float distance = delta.magnitude;
        bool pursuing = target == player;
        float stopDistance = pursuing ? attackRange : 0.05f;

        if (attacking && (!pursuing || distance > attackRange + 0.02f))
        {
            attacking = false;
            cooldown = attackCooldown;
            Play(idle);
        }

        if (attacking || distance <= stopDistance + 0.02f)
        {
            StopMovement(pursuing ? "Attack / cooldown" : "At gate");
            return;
        }

        aiState = pursuing ? "Chasing Knight" : "Walking to gate";
        float speed = Mathf.Min(walkSpeed,
            Mathf.Max(0f, distance - stopDistance) / Time.fixedDeltaTime);
        requestedVelocity = delta.normalized * speed;
        rb.linearVelocity = requestedVelocity;
    }

    private void StopMovement(string state)
    {
        aiState = state;
        requestedVelocity = Vector2.zero;
        rb.linearVelocity = Vector2.zero;
    }

    // ---------- Combat ----------

    private void StartAttack()
    {
        if (dead || attacking || !GameplayActive)
            return;

        attacking = true;
        hitApplied = false;

        rb.linearVelocity = Vector2.zero;

        if (attack == null || attack.Length == 0)
        {
            ApplyAttackDamage();

            attacking = false;
            cooldown = attackCooldown;

            Play(idle);
            return;
        }

        Play(attack);

        if (attack.Length == 1)
            ApplyAttackDamage();
    }

    private void ApplyAttackDamage()
    {
        if (hitApplied || dead || !GameplayActive)
            return;

        hitApplied = true;

        if (player == null ||
            playerHealth == null ||
            playerHealth.IsDead)
            return;

        float distance = Vector2.Distance(
            transform.position,
            player.position
        );

        if (distance > attackRange + 0.05f)
            return;

        int finalDamage = Random.Range(
            minDamage,
            maxDamage + 1
        );

        if (hasDamageArtifact)
        {
            finalDamage = Mathf.FloorToInt(
                finalDamage *
                (1f + damageArtifactBonus) + 0.5f
            );
        }

        playerHealth.TakeDamage(finalDamage);

        Debug.Log(
            "Viking attacked Knight for " +
            finalDamage + " HP"
        );
    }

    // ---------- Direction ----------

    private void Face(Vector3 position)
    {
        float dx = position.x - transform.position.x;

        if (Mathf.Abs(dx) > 0.01f)
            sr.flipX = dx < 0f;
    }

    // ---------- Animations ----------

    private void Play(Sprite[] sprites)
    {
        if (current == sprites)
            return;

        current = sprites;
        frame = 0;
        elapsed = 0f;

        if (current != null && current.Length > 0)
            sr.sprite = current[0];
    }

    private void UpdateAnimation()
    {
        if (current == null || current.Length == 0)
            return;

        elapsed += Time.deltaTime;

        float frameDuration =
            1f / Mathf.Max(1f, fps);

        if (elapsed < frameDuration)
            return;

        elapsed -= frameDuration;

        if (dead && frame == current.Length - 1)
            return;

        frame++;

        if (frame >= current.Length)
        {
            if (attacking)
            {
                attacking = false;
                cooldown = attackCooldown;

                Play(idle);
                return;
            }

            frame = 0;
        }

        sr.sprite = current[frame];

        if (attacking &&
            frame == Mathf.Max(1, current.Length / 2))
        {
            ApplyAttackDamage();
        }
    }

    // ---------- Enemy Health ----------

    public void TakeDamage(int amount)
    {
        if (dead || amount <= 0 || !GameplayActive)
            return;

        hp -= amount;

        if (hp <= 0)
        {
            Die();
            return;
        }

        if (flashRoutine != null)
            StopCoroutine(flashRoutine);

        flashRoutine =
            StartCoroutine(DamageFlash());
    }

    private IEnumerator DamageFlash()
    {
        sr.color = damageColor;

        yield return new WaitForSeconds(
            flashDuration
        );

        sr.color = originalColor;
        flashRoutine = null;
    }

    private void Die()
    {
        if (dead)
            return;

        dead = true;
        attacking = false;
        target = null;

        if (flashRoutine != null)
            StopCoroutine(flashRoutine);

        sr.color = originalColor;

        rb.linearVelocity = Vector2.zero;

        col.enabled = false;
        rb.simulated = false;

        Play(death);

        Destroy(gameObject, 3f);
    }

    // ---------- Sorting ----------

    private void LateUpdate()
    {
        sr.sortingOrder =
            Mathf.RoundToInt(
                -transform.position.y * 100
            );
    }

    public void PreviewAttack()
    {
        if (!dead && !attacking)
            StartAttack();
    }

    // ---------- Gizmos ----------

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;

        Gizmos.DrawWireSphere(
            transform.position,
            detectionRange
        );

        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(
            transform.position,
            attackRange
        );
    }
}
