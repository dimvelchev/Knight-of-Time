
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(SpriteRenderer))]
public class DarkSorcererAI : MonoBehaviour
{
    [Header("Target")]
    public Transform player;
    public float detectionRange = 10f;

    [Header("Health")]
    public int maxHealth = 500;
    public int currentHealth;

    [Header("Boss Health Bar")]
    [SerializeField] private UniversalHealthBar bossHealthBar;

    [Header("Movement")]
    public bool chasePlayer = true;
    public float moveSpeed = 1.2f;
    public float stoppingDistance = 0.8f;
    public LayerMask movementObstacleLayers;

    [Header("Phase Settings")]
    [Range(0f, 1f)]
    public float phase2Threshold = 0.7f;

    [Range(0f, 1f)]
    public float phase3Threshold = 0.3f;

    public float phase3SpeedMultiplier = 1.5f;

    [Range(0.1f, 1f)]
    public float phase3CooldownMultiplier = 0.55f;

    public float globalCooldown = 0.3f;

    [Header("Magic Projectile")]
    public GameObject magicProjectilePrefab;
    public Transform firePoint;

    public float castRange = 8f;
    public float projectileSpeed = 5f;
    public int projectileDamage = 2;

    public float castCooldown = 2.5f;
    public float castDelay = 0.3f;
    public float castDuration = 1f;

    [Header("Boss Audio")]
    [SerializeField] private AudioSource attackAudioSource;
    [SerializeField] private AudioClip magicShotSound;

    [Range(0f, 1f)]
    [SerializeField] private float magicShotVolume = 1f;

    [Header("Summoning - Phase 3")]
    public GameObject blackKnightPrefab;
    public Transform[] summonPoints;

    public int summonCount = 3;
    public float summonDelay = 0.4f;
    public float summonDuration = 1f;

    [Header("Player Damage")]
    public string damageMethod = "TakeDamage";

    [Header("Damage Flash")]
    [SerializeField] private Color damageFlashColor =
        new Color(1f, 0.2f, 0.2f);

    [SerializeField] private float damageFlashDuration = 0.12f;

    [Header("Death")]
    public GameObject deathEffect;
    public float destroyDelay = 1f;
    public bool destroySummonedKnightsOnDeath = true;
    public UnityEvent onDeath;

    [Header("Runtime Status")]
    public int currentPhase = 1;
    public bool isAttacking;
    public bool isDead;
    public bool hasSummonedKnights;

    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private Rigidbody2D body;

    private float nextCastTime;
    private float nextActionTime;
    private float nextPlayerSearchTime;

    private bool healthBarWarningShown;

    private Color originalSpriteColor;
    private Coroutine damageFlashCoroutine;

    private readonly List<GameObject> summonedKnights =
        new List<GameObject>();

    // INITIALIZATION

    private void Awake()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        body = GetComponent<Rigidbody2D>();

        originalSpriteColor = spriteRenderer.color;

        if (attackAudioSource == null)
        {
            attackAudioSource = GetComponent<AudioSource>();
        }

        if (attackAudioSource == null)
        {
            attackAudioSource = gameObject.AddComponent<AudioSource>();
            attackAudioSource.playOnAwake = false;
            attackAudioSource.loop = false;
        }

        maxHealth = Mathf.Max(1, maxHealth);
        currentHealth = maxHealth;

        currentPhase = 1;
        isDead = false;
        isAttacking = false;
        hasSummonedKnights = false;

        animator.applyRootMotion = false;
        animator.SetBool("IsMoving", false);
    }

    private void Start()
    {
        UpdateHealthBar();
    }

    // MAIN UPDATE

    private void Update()
    {
        if (isDead)
            return;

        FindPlayer();
        UpdatePhase();

        if (isAttacking)
            return;

        if (player == null ||
            !player.gameObject.activeInHierarchy)
        {
            animator.SetBool("IsMoving", false);
            return;
        }

        float distance = Vector2.Distance(
            transform.position,
            player.position
        );

        if (distance > detectionRange)
        {
            animator.SetBool("IsMoving", false);
            return;
        }

        FacePlayer();

        if (Time.time >= nextActionTime)
        {
            if (currentPhase == 3 &&
                !hasSummonedKnights &&
                blackKnightPrefab != null &&
                HasValidSummonPoints() &&
                summonCount > 0)
            {
                hasSummonedKnights = true;
                StartCoroutine(SummonKnights());
                return;
            }

            if (distance <= castRange &&
                magicProjectilePrefab != null &&
                Time.time >= nextCastTime)
            {
                StartCoroutine(CastMagic());
                return;
            }
        }

        if (!chasePlayer ||
            distance <= stoppingDistance ||
            Time.time < nextActionTime)
        {
            animator.SetBool("IsMoving", false);
        }
    }

    // MOVEMENT

    private void FixedUpdate()
    {
        if (isDead ||
            isAttacking ||
            !chasePlayer ||
            player == null ||
            !player.gameObject.activeInHierarchy ||
            Time.time < nextActionTime)
            return;

        Vector2 delta =
            (Vector2)player.position - bodyPosition();

        float distance = delta.magnitude;

        if (distance > detectionRange ||
            distance <= stoppingDistance)
            return;

        float speed = moveSpeed *
            (currentPhase == 3 ? phase3SpeedMultiplier : 1f);

        float step = Mathf.Min(
            distance - stoppingDistance,
            Mathf.Max(0f, speed) * Time.fixedDeltaTime
        );

        Vector2 direction = delta.normalized;

        if (body != null &&
            movementObstacleLayers.value != 0)
        {
            ContactFilter2D filter = new ContactFilter2D();
            filter.SetLayerMask(movementObstacleLayers);
            filter.useTriggers = false;

            RaycastHit2D[] hits = new RaycastHit2D[8];

            int count = body.Cast(
                direction,
                filter,
                hits,
                step + 0.02f
            );

            for (int i = 0; i < count; i++)
            {
                step = Mathf.Min(
                    step,
                    Mathf.Max(0f, hits[i].distance - 0.02f)
                );
            }
        }

        animator.SetBool("IsMoving", step > 0.0001f);

        if (body != null)
            body.MovePosition(body.position + direction * step);
        else
            transform.position += (Vector3)(direction * step);
    }

    private Vector2 bodyPosition()
    {
        return body != null
            ? body.position
            : (Vector2)transform.position;
    }

    private void OnDisable()
    {
        StopAllCoroutines();

        isAttacking = false;

        if (animator != null && animator.isActiveAndEnabled)
            animator.SetBool("IsMoving", false);

        if (body != null)
            body.linearVelocity = Vector2.zero;

        if (spriteRenderer != null && !isDead)
            spriteRenderer.color = originalSpriteColor;

        damageFlashCoroutine = null;
    }

    // PLAYER DETECTION

    private void FindPlayer()
    {
        if (player != null)
            return;

        if (Time.time < nextPlayerSearchTime)
            return;

        nextPlayerSearchTime = Time.time + 1f;

        GameObject target =
            GameObject.FindGameObjectWithTag("Player");

        if (target != null)
            player = target.transform;
    }

    private void FacePlayer()
    {
        if (player == null)
            return;

        spriteRenderer.flipX =
            player.position.x < transform.position.x;
    }

    // PHASES

    private void UpdatePhase()
    {
        float healthPercent = GetHealthPercent();

        int newPhase = 1;

        if (healthPercent <= phase3Threshold)
            newPhase = 3;
        else if (healthPercent < phase2Threshold)
            newPhase = 2;

        if (newPhase != currentPhase)
        {
            currentPhase = newPhase;

            Debug.Log(
                "Dark Sorcerer Phase: " + currentPhase
            );
        }
    }

    private float GetCooldownMultiplier()
    {
        return currentPhase == 3
            ? phase3CooldownMultiplier
            : 1f;
    }

    // ABILITY ANIMATION

    private void BeginAbility(string triggerName)
    {
        isAttacking = true;

        animator.SetBool("IsMoving", false);

        animator.ResetTrigger("Cast");
        animator.ResetTrigger("Summon");

        if (body != null)
            body.linearVelocity = Vector2.zero;

        animator.SetTrigger(triggerName);
    }

    private void EndAbility()
    {
        isAttacking = false;

        nextActionTime = Time.time +
            globalCooldown * GetCooldownMultiplier();
    }

    // MAGIC PROJECTILE

    private IEnumerator CastMagic()
    {
        BeginAbility("Cast");

        nextCastTime = Time.time +
            castCooldown * GetCooldownMultiplier();

        yield return new WaitForSeconds(castDelay);

        if (player != null &&
            player.gameObject.activeInHierarchy &&
            magicProjectilePrefab != null)
        {
            Vector3 spawnPosition = transform.position;

            if (firePoint != null)
            {
                spawnPosition = firePoint.position;

                if (spriteRenderer.flipX)
                {
                    spawnPosition.x =
                        2f * transform.position.x -
                        spawnPosition.x;
                }
            }

            Vector2 direction =
                ((Vector2)player.position -
                (Vector2)spawnPosition).normalized;

            GameObject projectile = Instantiate(
                magicProjectilePrefab,
                spawnPosition,
                Quaternion.identity
            );

            BossMagicProjectile magic =
                projectile.GetComponent<BossMagicProjectile>();

            if (magic != null)
            {
                magic.Initialize(
                    direction,
                    projectileSpeed,
                    projectileDamage,
                    player,
                    damageMethod
                );

                // BOSS SHOOT SOUND
                if (attackAudioSource != null &&
                    magicShotSound != null)
                {
                    attackAudioSource.PlayOneShot(
                        magicShotSound,
                        magicShotVolume
                    );
                }
            }
            else
            {
                Debug.LogWarning(
                    "Missing BossMagicProjectile component!"
                );

                Destroy(projectile);
            }
        }

        yield return new WaitForSeconds(
            Mathf.Max(0f, castDuration - castDelay)
        );

        EndAbility();
    }

    // SUMMON BLACK KNIGHTS

    private bool HasValidSummonPoints()
    {
        if (summonPoints == null)
            return false;

        foreach (Transform point in summonPoints)
        {
            if (point != null)
                return true;
        }

        return false;
    }

    private IEnumerator SummonKnights()
    {
        BeginAbility("Summon");

        yield return new WaitForSeconds(summonDelay);

        int spawned = 0;

        foreach (Transform point in summonPoints)
        {
            if (point == null)
                continue;

            if (spawned >= summonCount)
                break;

            GameObject knight = Instantiate(
                blackKnightPrefab,
                point.position,
                Quaternion.identity
            );

            summonedKnights.Add(knight);
            spawned++;
        }

        yield return new WaitForSeconds(
            Mathf.Max(0f, summonDuration - summonDelay)
        );

        EndAbility();
    }

    // HEALTH BAR

    private void UpdateHealthBar()
    {
        if (bossHealthBar == null)
        {
            if (!healthBarWarningShown)
            {
                Debug.LogError(
                    "Dark Sorcerer: Boss Health Bar is not assigned! " +
                    "Assign HealthBarBoss in the Inspector.",
                    this
                );

                healthBarWarningShown = true;
            }

            return;
        }

        bossHealthBar.SetHealth(
            currentHealth,
            maxHealth
        );
    }

    // DAMAGE

    public void TakeDamage(int damage)
    {
        if (!isActiveAndEnabled ||
            isDead ||
            damage <= 0)
            return;

        currentHealth = Mathf.Max(
            0,
            currentHealth - damage
        );

        if (spriteRenderer != null)
        {
            if (damageFlashCoroutine != null)
                StopCoroutine(damageFlashCoroutine);

            damageFlashCoroutine = StartCoroutine(DamageFlash());
        }

        UpdateHealthBar();

        Debug.Log(
            "BOSS HIT! Damage: " + damage +
            " | HP: " + currentHealth + "/" + maxHealth
        );

        if (currentHealth <= 0)
        {
            Die();
            return;
        }

        UpdatePhase();
    }

    // RED HIT EFFECT

    private IEnumerator DamageFlash()
    {
        if (spriteRenderer == null)
            yield break;

        spriteRenderer.color = damageFlashColor;

        yield return new WaitForSeconds(damageFlashDuration);

        if (spriteRenderer != null && !isDead)
            spriteRenderer.color = originalSpriteColor;

        damageFlashCoroutine = null;
    }

    // HEAL

    public void Heal(int amount)
    {
        if (isDead || amount <= 0)
            return;

        currentHealth = Mathf.Min(
            maxHealth,
            currentHealth + amount
        );

        UpdateHealthBar();

        Debug.Log(
            "Boss healed. HP: " +
            currentHealth + "/" + maxHealth
        );

        UpdatePhase();
    }

    // VIKING ARMOR BONUS

    public void IncreaseMaxHealth(int amount)
    {
        if (isDead || amount <= 0)
            return;

        maxHealth += amount;

        currentHealth += amount;

        currentHealth = Mathf.Clamp(
            currentHealth,
            0,
            maxHealth
        );

        UpdateHealthBar();
        UpdatePhase();

        Debug.Log(
            "BOSS ARMOR BONUS! +" + amount +
            " HP. Current HP: " +
            currentHealth + "/" + maxHealth
        );
    }

    public float GetHealthPercent()
    {
        return Mathf.Clamp01(
            (float)currentHealth /
            Mathf.Max(1, maxHealth)
        );
    }

    // DEATH

    private void Die()
    {
        if (isDead)
            return;

        isDead = true;
        isAttacking = false;

        StopAllCoroutines();

        damageFlashCoroutine = null;

        UpdateHealthBar();

        animator.SetBool("IsMoving", false);
        animator.enabled = false;

        foreach (Collider2D col in
            GetComponentsInChildren<Collider2D>())
        {
            col.enabled = false;
        }

        if (destroySummonedKnightsOnDeath)
        {
            foreach (GameObject knight in summonedKnights)
            {
                if (knight != null)
                    Destroy(knight);
            }
        }

        summonedKnights.Clear();

        if (deathEffect != null)
        {
            GameObject effect = Instantiate(
                deathEffect,
                transform.position,
                Quaternion.identity
            );

            Destroy(effect, 3f);
        }

        spriteRenderer.enabled = false;

        if (body != null)
            body.linearVelocity = Vector2.zero;

        Debug.Log("DARK SORCERER DEFEATED!");

        onDeath?.Invoke();

        Destroy(gameObject, destroyDelay);
    }

    // DEBUG TESTING

    [ContextMenu("TEST - Phase 1")]
    private void TestPhase1()
    {
        if (!Application.isPlaying || isDead)
            return;

        currentHealth = maxHealth;
        UpdateHealthBar();
        UpdatePhase();
    }

    [ContextMenu("TEST - Phase 2")]
    private void TestPhase2()
    {
        if (!Application.isPlaying || isDead)
            return;

        currentHealth = Mathf.Max(
            1,
            Mathf.CeilToInt(
                maxHealth *
                (phase2Threshold + phase3Threshold) / 2f
            )
        );

        UpdateHealthBar();
        UpdatePhase();
    }

    [ContextMenu("TEST - Phase 3")]
    private void TestPhase3()
    {
        if (!Application.isPlaying || isDead)
            return;

        currentHealth = Mathf.Max(
            1,
            Mathf.FloorToInt(
                maxHealth * phase3Threshold
            )
        );

        UpdateHealthBar();
        UpdatePhase();
    }

    [ContextMenu("TEST - Kill Boss")]
    private void TestDeath()
    {
        if (Application.isPlaying)
            TakeDamage(currentHealth);
    }

    // GIZMOS

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;

        Gizmos.DrawWireSphere(
            transform.position,
            detectionRange
        );

        Gizmos.color = Color.magenta;

        Gizmos.DrawWireSphere(
            transform.position,
            castRange
        );
    }
}
