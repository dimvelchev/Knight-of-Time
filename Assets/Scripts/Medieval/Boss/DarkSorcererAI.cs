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
    public int maxHealth = 30;

    [Header("Movement")]
    public bool chasePlayer = true;
    public float moveSpeed = 1.2f;
    public float stoppingDistance = 0.8f;
    public LayerMask movementObstacleLayers;

    [Header("Melee Attack")]
    public float meleeRange = 1.2f;
    public int meleeDamage = 2;
    public float meleeCooldown = 1.6f;
    public float meleeDelay = 0.4f;
    public float meleeDuration = 0.8f;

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
    public float castDuration = 0.6f;

    [Header("Area Attack")]
    public GameObject areaAttackEffect;

    public float areaAttackRadius = 2.5f;
    public int areaAttackDamage = 3;

    public float areaAttackCooldown = 6f;
    public float areaAttackDelay = 0.4f;
    public float areaAttackDuration = 0.75f;

    [Header("Summoning - Once in Phase 3")]
    public GameObject blackKnightPrefab;
    public Transform[] summonPoints;

    public int summonCount = 3;
    public float summonDelay = 0.4f;
    public float summonDuration = 0.75f;

    [Header("Teleport")]
    public Transform[] teleportPoints;

    public float teleportTriggerDistance = 1.5f;
    public float teleportCooldown = 8f;
    public float teleportDelay = 0.3f;
    public float teleportDuration = 0.6f;

    [Header("Player Damage")]
    public string damageMethod = "TakeDamage";

    [Header("Death")]
    public GameObject deathEffect;
    public float destroyDelay = 1f;
    public bool destroySummonedKnightsOnDeath = true;
    public UnityEvent onDeath;

    [Header("Runtime Status")]
    public int currentHealth;
    public int currentPhase = 1;

    public bool isAttacking;
    public bool isDead;
    public bool hasSummonedKnights;

    private Animator animator;
    private SpriteRenderer spriteRenderer;

    private float nextMeleeTime;
    private Rigidbody2D body;
    private float nextCastTime;
    private float nextAreaAttackTime;
    private float nextTeleportTime;
    private float nextActionTime;
    private float nextPlayerSearchTime;

    private readonly List<GameObject> summonedKnights =
        new List<GameObject>();

    private void Awake()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        body = GetComponent<Rigidbody2D>();

        currentHealth = Mathf.Max(1, maxHealth);
        currentPhase = 1;

        isDead = false;
        isAttacking = false;
        hasSummonedKnights = false;

        animator.applyRootMotion = false;
        animator.SetBool("IsMoving", false);
    }

    private void Update()
    {
        if (isDead) return;
        FindPlayer();
        UpdatePhase();
        if (isAttacking) return;
        if (player == null || !player.gameObject.activeInHierarchy)
        {
            animator.SetBool("IsMoving", false);
            return;
        }
        float distance = Vector2.Distance(transform.position, player.position);
        if (distance > detectionRange)
        {
            animator.SetBool("IsMoving", false);
            return;
        }
        FacePlayer();
        if (Time.time >= nextActionTime)
        {
            if (currentPhase == 3 && !hasSummonedKnights &&
                blackKnightPrefab != null && summonPoints != null &&
                System.Array.Exists(summonPoints, p => p != null) && summonCount > 0)
            {
                hasSummonedKnights = true;
                StartCoroutine(SummonKnights());
                return;
            }
            if (TryUseAbility(distance)) return;
        }
        if (!chasePlayer || distance <= stoppingDistance || Time.time < nextActionTime)
            animator.SetBool("IsMoving", false);
    }

    private void FixedUpdate()
    {
        if (isDead || isAttacking || !chasePlayer || player == null ||
            !player.gameObject.activeInHierarchy || Time.time < nextActionTime) return;
        Vector2 delta = (Vector2)player.position - (Vector2)transform.position;
        float distance = delta.magnitude;
        if (distance > detectionRange || distance <= stoppingDistance) return;
        float step = Mathf.Min(distance - stoppingDistance,
            Mathf.Max(0f, moveSpeed) * (currentPhase == 3 ? phase3SpeedMultiplier : 1f) * Time.fixedDeltaTime);
        Vector2 direction = delta.normalized;
        if (body != null && movementObstacleLayers.value != 0)
        {
            ContactFilter2D filter = new ContactFilter2D();
            filter.SetLayerMask(movementObstacleLayers);
            filter.useTriggers = false;
            RaycastHit2D[] hits = new RaycastHit2D[8];
            int count = body.Cast(direction, filter, hits, step + 0.02f);
            for (int i = 0; i < count; i++)
                step = Mathf.Min(step, Mathf.Max(0f, hits[i].distance - 0.02f));
        }
        animator.SetBool("IsMoving", step > 0.0001f);
        if (body != null) body.MovePosition(body.position + direction * step);
        else transform.position += (Vector3)(direction * step);
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        isAttacking = false;
        if (animator != null && animator.isActiveAndEnabled)
            animator.SetBool("IsMoving", false);
        if (body != null) body.linearVelocity = Vector2.zero;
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

    // BOSS PHASES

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

    // ABILITY SELECTION

    private bool TryUseAbility(float distance)
    {
        // Close-range priority: area attack, then staff strike.
        if (currentPhase >= 2 && distance <= areaAttackRadius && Time.time >= nextAreaAttackTime)
        {
            StartCoroutine(AreaAttack());
            return true;
        }
        if (distance <= meleeRange && Time.time >= nextMeleeTime)
        {
            StartCoroutine(MeleeAttack());
            return true;
        }
        if (currentPhase >= 2 && distance <= teleportTriggerDistance &&
            teleportPoints != null && System.Array.Exists(teleportPoints, p => p != null) &&
            Time.time >= nextTeleportTime)
        {
            StartCoroutine(TeleportAbility());
            return true;
        }
        if (distance <= castRange && magicProjectilePrefab != null && Time.time >= nextCastTime)
        {
            StartCoroutine(CastMagic());
            return true;
        }
        return false;
    }

    private IEnumerator MeleeAttack()
    {
        BeginAbility("MeleeAttack");
        nextMeleeTime = Time.time + meleeCooldown * GetCooldownMultiplier();
        yield return new WaitForSeconds(Mathf.Max(0f, meleeDelay));
        if (player != null && player.gameObject.activeInHierarchy &&
            Vector2.Distance(transform.position, player.position) <= meleeRange)
        {
            player.SendMessage(damageMethod, meleeDamage, SendMessageOptions.RequireReceiver);
        }
        yield return new WaitForSeconds(Mathf.Max(0f, meleeDuration - meleeDelay));
        EndAbility();
    }

    private void BeginAbility(string triggerName)
    {
        isAttacking = true;

        animator.SetBool("IsMoving", false);

        animator.ResetTrigger("Cast");
        animator.ResetTrigger("AreaAttack");
        animator.ResetTrigger("Summon");
        animator.ResetTrigger("Teleport");
        animator.ResetTrigger("MeleeAttack");
        if (body != null) body.linearVelocity = Vector2.zero;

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
                (player.position - spawnPosition).normalized;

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

    // AREA ATTACK

    private IEnumerator AreaAttack()
    {
        BeginAbility("AreaAttack");

        nextAreaAttackTime = Time.time +
            areaAttackCooldown * GetCooldownMultiplier();

        yield return new WaitForSeconds(areaAttackDelay);

        if (areaAttackEffect != null)
        {
            GameObject effect = Instantiate(
                areaAttackEffect,
                transform.position,
                Quaternion.identity
            );

            Destroy(effect, 2f);
        }

        if (player != null)
        {
            float distance = Vector2.Distance(
                transform.position,
                player.position
            );

            if (distance <= areaAttackRadius)
            {
                player.SendMessage(
                    damageMethod,
                    areaAttackDamage,
                    SendMessageOptions.RequireReceiver
                );
            }
        }

        yield return new WaitForSeconds(
            Mathf.Max(
                0f,
                areaAttackDuration - areaAttackDelay
            )
        );

        EndAbility();
    }

    // SUMMON BLACK KNIGHTS - ONLY ONCE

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
            Mathf.Max(
                0f,
                summonDuration - summonDelay
            )
        );

        EndAbility();
    }

    // TELEPORT

    private IEnumerator TeleportAbility()
    {
        BeginAbility("Teleport");

        nextTeleportTime = Time.time +
            teleportCooldown * GetCooldownMultiplier();

        yield return new WaitForSeconds(teleportDelay);

        Transform bestPoint = null;
        float bestDistance = -1f;

        if (player != null)
        {
            foreach (Transform point in teleportPoints)
            {
                if (point == null)
                    continue;

                float distance = Vector2.Distance(
                    point.position,
                    player.position
                );

                if (distance > bestDistance)
                {
                    bestDistance = distance;
                    bestPoint = point;
                }
            }
        }

        if (bestPoint != null)
        {
            if (body != null) body.position = bestPoint.position;
            else transform.position = new Vector3(bestPoint.position.x, bestPoint.position.y, transform.position.z);
        }

        FacePlayer();

        yield return new WaitForSeconds(
            Mathf.Max(
                0f,
                teleportDuration - teleportDelay
            )
        );

        EndAbility();
    }

    // HEALTH

    public void TakeDamage(int damage)
    {
        if (!isActiveAndEnabled || isDead || damage <= 0)
            return;

        currentHealth = Mathf.Max(
            0,
            currentHealth - damage
        );
        Debug.Log($"Boss took {damage} damage. HP: {currentHealth}/{maxHealth}");

        if (currentHealth <= 0)
        {
            Die();
            return;
        }

        UpdatePhase();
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

        Debug.Log("Dark Sorcerer defeated!");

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

        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(
            transform.position,
            areaAttackRadius
        );

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, meleeRange);

        Gizmos.color = Color.cyan;

        Gizmos.DrawWireSphere(
            transform.position,
            teleportTriggerDistance
        );
    }
}

