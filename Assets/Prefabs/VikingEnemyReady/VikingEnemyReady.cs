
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
    public int minDamage = 5;
    public int maxDamage = 10;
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

    [Header("Hit Effect")]
    public Color damageColor = new Color(1f, 0.1f, 0.1f);
    public float flashDuration = 0.12f;

    [Header("Artifact Visual")]
    [SerializeField] private Color sunAmuletEnemyColor =
        new Color(1f, 0.75f, 0.15f);

    [SerializeField] private Color eyeOfHorusEnemyColor =
        new Color(1f, 0.2f, 0.2f);

    [Header("Death Effect")]
    public Color deathColor = Color.red;
    public float deathFallDuration = 0.45f;
    public float deathRotation = 90f;
    public float deathDestroyDelay = 0.8f;

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private BoxCollider2D box;

    private SpriteRenderer[] allSpriteRenderers;
    private Color[] defaultColors;

    private bool attacking;
    private bool dead;
    private bool chasingPlayer;

    private bool hasEyeOfHorus;
    private bool hasSunAmulet;

    private float cooldown;

    private Coroutine attackCoroutine;
    private Coroutine animationCoroutine;
    private Coroutine flashCoroutine;
    private Coroutine deathCoroutine;

    private Sprite[] currentAnimation;

    private Color artifactColor = Color.white;
    private bool hasArtifactColor;

    // ---------- INITIALIZATION ----------

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        box = GetComponent<BoxCollider2D>();

        currentHealth = maxHealth;

        rb.freezeRotation = true;

        // Save original colors of THIS enemy only.
        allSpriteRenderers =
            GetComponentsInChildren<SpriteRenderer>(true);

        defaultColors =
            new Color[allSpriteRenderers.Length];

        for (int i = 0; i < allSpriteRenderers.Length; i++)
        {
            defaultColors[i] = allSpriteRenderers[i].color;
        }

        // Do not read GameProgressManager here.
        // EnemySpawner will send the artifact choice.

        Play(idle);

        Debug.Log("Viking created. HP: " + currentHealth);
    }

    // ---------- ARTIFACT CHOICE ----------

    public void SetArtifactChoice(EgyptArtifactChoice choice)
    {
        hasEyeOfHorus =
            choice == EgyptArtifactChoice.EyeOfHorus;

        hasSunAmulet =
            choice == EgyptArtifactChoice.SunAmuletOfRa;

        if (hasSunAmulet)
        {
            // Sun Amulet = GOLDEN enemies.
            artifactColor = sunAmuletEnemyColor;
            hasArtifactColor = true;

            Debug.Log("SUN AMULET: GOLDEN ENEMIES!");
        }
        else if (hasEyeOfHorus)
        {
            // Eye of Horus = RED enemies.
            artifactColor = eyeOfHorusEnemyColor;
            hasArtifactColor = true;

            Debug.Log("EYE OF HORUS: RED ENEMIES!");
        }
        else
        {
            hasArtifactColor = false;

            Debug.Log("NO ARTIFACT: ORIGINAL ENEMY COLORS.");
        }

        ApplyArtifactColor();
    }

    // ---------- APPLY ENEMY COLOR ----------

    private void ApplyArtifactColor()
    {
        if (allSpriteRenderers == null)
            return;

        for (int i = 0; i < allSpriteRenderers.Length; i++)
        {
            if (allSpriteRenderers[i] == null)
                continue;

            if (hasArtifactColor)
            {
                allSpriteRenderers[i].color = artifactColor;
            }
            else
            {
                allSpriteRenderers[i].color = defaultColors[i];
            }
        }
    }

    // ---------- TARGETS ----------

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

    // ---------- AI ----------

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
                Vector2.Distance(
                    transform.position,
                    player.position
                ) > attackRange + 0.1f)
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

    // ---------- VIKING ATTACK ----------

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
            int damage;

            // Eye of Horus: 15-20 damage.
            if (hasEyeOfHorus)
            {
                damage = Random.Range(15, 21);
            }
            else
            {
                damage = Random.Range(5, 11);
            }

            PlayerHealth health =
                player.GetComponent<PlayerHealth>();

            if (health == null)
                health = player.GetComponentInParent<PlayerHealth>();

            if (health == null)
                health = player.GetComponentInChildren<PlayerHealth>();

            if (health != null)
            {
                health.TakeDamage(damage);

                Debug.Log(
                    "Viking hit Knight for " +
                    damage + " damage!"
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

    // ---------- RECEIVE DAMAGE ----------

    public void TakeDamage(int damage)
    {
        if (dead || damage <= 0)
            return;

        if (GameAudioManager.Instance != null)
            GameAudioManager.Instance.PlayVikingGrunt();

        currentHealth = Mathf.Max(
            0,
            currentHealth - damage
        );

        Debug.Log(
            "VIKING HIT! Damage: " + damage +
            " | HP: " + currentHealth +
            "/" + maxHealth
        );

        if (currentHealth <= 0)
        {
            Die();
            return;
        }

        if (flashCoroutine != null)
            StopCoroutine(flashCoroutine);

        flashCoroutine = StartCoroutine(DamageFlash());
    }

    private IEnumerator DamageFlash()
    {
        foreach (SpriteRenderer renderer in allSpriteRenderers)
        {
            if (renderer != null)
                renderer.color = damageColor;
        }

        yield return new WaitForSeconds(flashDuration);

        if (!dead)
            ApplyArtifactColor();

        flashCoroutine = null;
    }

    // ---------- DEATH ----------

    private void Die()
    {
        if (dead)
            return;

        dead = true;
        attacking = false;

        StopMovement();

        if (attackCoroutine != null)
        {
            StopCoroutine(attackCoroutine);
            attackCoroutine = null;
        }

        if (animationCoroutine != null)
        {
            StopCoroutine(animationCoroutine);
            animationCoroutine = null;
        }

        if (flashCoroutine != null)
        {
            StopCoroutine(flashCoroutine);
            flashCoroutine = null;
        }

        Collider2D[] colliders =
            GetComponentsInChildren<Collider2D>();

        foreach (Collider2D col in colliders)
            col.enabled = false;

        deathCoroutine = StartCoroutine(DeathRoutine());

        Debug.Log("Viking died! Playing death animation.");
    }

    private IEnumerator DeathRoutine()
    {
        if (death == null || death.Length == 0)
        {
            Debug.LogWarning("Death animation is missing!");
            Destroy(gameObject, deathDestroyDelay);
            yield break;
        }

        float frameTime = 1f / Mathf.Max(fps, 1f);

        foreach (Sprite frame in death)
        {
            if (frame != null)
                sr.sprite = frame;

            yield return new WaitForSeconds(frameTime);
        }

        if (death[death.Length - 1] != null)
            sr.sprite = death[death.Length - 1];

        yield return new WaitForSeconds(deathDestroyDelay);

        Destroy(gameObject);
    }

    // ---------- MOVEMENT ----------

    private void StopMovement()
    {
        if (rb != null)
            rb.linearVelocity = Vector2.zero;
    }

    private void Face(Vector3 position)
    {
        sr.flipX = position.x < transform.position.x;
    }

    // ---------- ANIMATION ----------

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
            if (frames[index] != null)
                sr.sprite = frames[index];

            yield return new WaitForSeconds(
                1f / Mathf.Max(fps, 1f)
            );

            index = (index + 1) % frames.Length;
        }
    }

    // ---------- GAMEPLAY STATE ----------

    private bool GameplayActive
    {
        get
        {
            return gameObject.activeInHierarchy;
        }
    }
}
