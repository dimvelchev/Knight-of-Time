
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

[RequireComponent(typeof(Rigidbody2D))]
public class KnightController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 1f;

    [Header("Attack")]
    public float hitDelay = 0.17f;
    public float attackCooldown = 0.5f;
    public float attackRange = 0.8f;
    public Vector2 hitOffset = new Vector2(0.6f, 0.6f);
    public int damage = 1;
    public LayerMask enemyLayers;

    [Header("Interact")]
    public float interactRange = 1f;

    [Header("Artifact Visual")]
    [SerializeField] private Color horusAuraColor =
        new Color(1f, 0.2f, 0.2f);

    private Color originalColor;

    [Header("Spawn")]
    [SerializeField] private Transform playerSpawnPoint;

    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer sr;

    private Vector2 input;
    private Vector2 facingDirection = Vector2.right;
    private Vector2 attackDirection = Vector2.right;

    private bool attacking;
    private bool dead;
    private bool canControl = true;

    public bool IsDead => dead;

    public bool CanControl
    {
        get => canControl && !dead;
        set
        {
            canControl = value;

            if (!value)
                StopMovement();
        }
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();

        if (sr != null)
            originalColor = sr.color;

        rb.gravityScale = 0f;
        rb.freezeRotation = true;
    }

    private void Start()
    {
        // SPAWN

        if (playerSpawnPoint != null)
        {
            transform.position = playerSpawnPoint.position;
            rb.position = playerSpawnPoint.position;
            rb.linearVelocity = Vector2.zero;

            Debug.Log("Knight spawned at PlayerSpawnPoint!");
        }
        else
        {
            Debug.LogError("PlayerSpawnPoint is not assigned!");
        }

        // ALWAYS START WITH ORIGINAL COLOR

        if (sr != null)
            sr.color = originalColor;

        // ARTIFACT BONUSES

        if (GameProgressManager.Instance != null)
        {
            if (GameProgressManager.Instance.EgyptChoice ==
                EgyptArtifactChoice.SunAmuletOfRa)
            {
                damage *= 2;

                Debug.Log(
                    "AMULET OF RA ACTIVE! Damage: " + damage
                );
            }
            else if (GameProgressManager.Instance.EgyptChoice ==
                     EgyptArtifactChoice.EyeOfHorus)
            {
                Debug.Log(
                    "EYE OF HORUS ACTIVE! Waiting for battle."
                );
            }
            else
            {
                Debug.Log("No artifact selected.");
            }
        }
    }

    // ACTIVATE EYE OF HORUS VISUAL WHEN BATTLE STARTS

    public void ActivateArtifactVisual()
    {
        if (sr == null ||
            GameProgressManager.Instance == null)
            return;

        if (GameProgressManager.Instance.EgyptChoice ==
            EgyptArtifactChoice.EyeOfHorus)
        {
            sr.color = horusAuraColor;

            Debug.Log(
                "EYE OF HORUS RED AURA ACTIVATED!"
            );
        }
        else
        {
            sr.color = originalColor;
        }
    }

    private void Update()
    {
        input = Vector2.zero;

        if (CanControl)
        {
            input = ReadMove();

            if (input != Vector2.zero)
                UpdateFacingDirection();

            if (AttackPressed() && !attacking)
                StartCoroutine(Attack());

            if (InteractPressed() && !attacking)
                Interact();
        }

        if (anim != null)
            anim.SetFloat("Speed", input.sqrMagnitude);
    }

    private void FixedUpdate()
    {
        rb.linearVelocity =
            !CanControl
            ? Vector2.zero
            : input * moveSpeed;
    }

    private void UpdateFacingDirection()
    {
        if (Mathf.Abs(input.x) >= Mathf.Abs(input.y))
        {
            facingDirection = input.x > 0
                ? Vector2.right
                : Vector2.left;

            if (sr != null)
                sr.flipX = input.x < 0;
        }
        else
        {
            facingDirection = input.y > 0
                ? Vector2.up
                : Vector2.down;
        }
    }

    // MOVEMENT INPUT

    private Vector2 ReadMove()
    {
        Vector2 v = Vector2.zero;

#if ENABLE_INPUT_SYSTEM
        var kb = Keyboard.current;

        if (kb == null)
            return v;

        if (kb.wKey.isPressed || kb.upArrowKey.isPressed)
            v.y += 1;

        if (kb.sKey.isPressed || kb.downArrowKey.isPressed)
            v.y -= 1;

        if (kb.dKey.isPressed || kb.rightArrowKey.isPressed)
            v.x += 1;

        if (kb.aKey.isPressed || kb.leftArrowKey.isPressed)
            v.x -= 1;
#else
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
            v.y += 1;

        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
            v.y -= 1;

        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
            v.x += 1;

        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
            v.x -= 1;
#endif

        return v.normalized;
    }

    private bool AttackPressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null &&
            Keyboard.current.spaceKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.Space);
#endif
    }

    private bool InteractPressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.E);
#endif
    }

    // ATTACK - VIKING ENEMIES AND DARK SORCERER

    private IEnumerator Attack()
    {
        attacking = true;
        attackDirection = facingDirection;

        if (anim != null)
            anim.SetTrigger("Attack");

        yield return new WaitForSeconds(hitDelay);

        if (CanControl)
        {
            Collider2D[] hits =
                Physics2D.OverlapCircleAll(
                    HitPoint(),
                    attackRange
                );

            HashSet<VikingEnemyReady> damagedEnemies =
                new HashSet<VikingEnemyReady>();

            HashSet<DarkSorcererAI> damagedBosses =
                new HashSet<DarkSorcererAI>();

            bool hitAnyEnemy = false;

            foreach (Collider2D hit in hits)
            {
                if (hit == null)
                    continue;

                // CHECK VIKING ENEMIES

                VikingEnemyReady enemy =
                    hit.GetComponentInParent<VikingEnemyReady>();

                if (enemy == null)
                    enemy = hit.GetComponentInChildren<VikingEnemyReady>();

                if (enemy != null &&
                    enemy.transform != transform &&
                    !enemy.transform.IsChildOf(transform) &&
                    !transform.IsChildOf(enemy.transform))
                {
                    if (damagedEnemies.Add(enemy))
                    {
                        enemy.TakeDamage(damage);

                        hitAnyEnemy = true;

                        Debug.Log(
                            "KNIGHT HIT VIKING! Damage: " + damage
                        );
                    }
                }

                // CHECK DARK SORCERER BOSS

                DarkSorcererAI boss =
                    hit.GetComponentInParent<DarkSorcererAI>();

                if (boss == null)
                    boss = hit.GetComponentInChildren<DarkSorcererAI>();

                if (boss != null &&
                    boss.transform != transform &&
                    !boss.transform.IsChildOf(transform) &&
                    !transform.IsChildOf(boss.transform))
                {
                    if (damagedBosses.Add(boss))
                    {
                        boss.TakeDamage(damage);

                        hitAnyEnemy = true;

                        Debug.Log(
                            "KNIGHT HIT DARK SORCERER! Damage: " +
                            damage
                        );
                    }
                }
            }

            // SOUND

            if (GameAudioManager.Instance != null)
            {
                if (hitAnyEnemy)
                    GameAudioManager.Instance.PlayHit();
                else
                    GameAudioManager.Instance.PlayMiss();
            }
        }

        yield return new WaitForSeconds(
            Mathf.Max(0f, attackCooldown - hitDelay)
        );

        attacking = false;
    }

    private Vector2 HitPoint()
    {
        Vector2 direction = attacking
            ? attackDirection
            : facingDirection;

        Vector2 offset = new Vector2(
            direction.x * Mathf.Abs(hitOffset.x),
            direction.y * Mathf.Abs(hitOffset.y)
        );

        return (Vector2)transform.position + offset;
    }

    // INTERACTION

    private void Interact()
    {
        IInteractable nearest = null;
        float best = float.MaxValue;

        foreach (var col in Physics2D.OverlapCircleAll(
            transform.position,
            interactRange))
        {
            var target = col.GetComponent<IInteractable>();

            if (target == null)
                continue;

            float d = Vector2.Distance(
                transform.position,
                col.transform.position
            );

            if (d < best)
            {
                best = d;
                nearest = target;
            }
        }

        nearest?.Interact(this);
    }

    // PLAYER STATE

    public void StopMovement()
    {
        StopAllCoroutines();

        attacking = false;
        input = Vector2.zero;

        if (rb != null)
            rb.linearVelocity = Vector2.zero;

        if (anim != null)
        {
            anim.SetFloat("Speed", 0f);
            anim.ResetTrigger("Attack");
        }
    }

    public void Die()
    {
        if (dead)
            return;

        dead = true;
        CanControl = false;

        Debug.Log("Knight died!");
    }

    private void OnDisable()
    {
        StopMovement();
    }

    // GIZMOS

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(
            HitPoint(),
            attackRange
        );

        Gizmos.color = Color.yellow;

        Gizmos.DrawLine(
            transform.position,
            HitPoint()
        );

        Gizmos.color = Color.cyan;

        Gizmos.DrawWireSphere(
            transform.position,
            interactRange
        );
    }
}
