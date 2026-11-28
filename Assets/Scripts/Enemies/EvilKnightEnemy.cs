using System.Collections;
using UnityEngine;
using UnityEngine.Events;

// Зъл (черен) рицар - враг. Стои, докато рицарят не се приближи, после го гони и удря с меча.
// При удар мига в червено и отскача назад, при 0 живот пада.
//
// На обекта трябват: SpriteRenderer, Animator (EvilKnight_Idle, EvilKnight_Walk, EvilKnight_Attack,
// EvilKnight_Death), Rigidbody2D, Collider2D, Layer "Enemy". Prefab-ът от
// Tools -> Knight of Time -> Build Evil Knight ги има всичките.
[RequireComponent(typeof(Rigidbody2D))]
public class EvilKnightEnemy : MonoBehaviour
{
    [Header("Живот")]
    public int hp = 3;

    [Header("Движение")]
    public float moveSpeed = 1.6f;
    public float detectRange = 5f;          // от какво разстояние забелязва рицаря

    [Header("Атака")]
    public int damage = 1;
    public float attackRange = 0.9f;        // от какво разстояние започва да удря
    public float attackCooldown = 1.2f;     // пауза между ударите
    public float hitDelay = 0.2f;           // кадърът на удара (3-ти) при 10 fps
    public float attackDuration = 0.6f;     // цялата анимация: 6 кадъра при 10 fps
    public Vector2 hitOffset = new Vector2(0.6f, 0.3f);
    public float hitRadius = 0.5f;

    [Header("Когато го ударят")]
    public float knockback = 3f;
    public float stunTime = 0.25f;
    public Color hitColor = new Color(1f, 0.4f, 0.4f);

    [Header("Смърт")]
    public float corpseTime = 3f;
    public UnityEvent onDeath;

    [Header("Имена на анимациите")]
    public string idleState = "EvilKnight_Idle";
    public string walkState = "EvilKnight_Walk";
    public string attackState = "EvilKnight_Attack";
    public string deathState = "EvilKnight_Death";

    public bool IsDead => dead;

    Rigidbody2D rb;
    SpriteRenderer sr;
    Animator anim;
    Transform knight;
    bool busy, dead;
    float nextAttack;
    string current = "";

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
    }

    void Start()
    {
        var k = FindAnyObjectByType<KnightController>();
        if (k != null) knight = k.transform;
    }

    void FixedUpdate()
    {
        if (dead || busy) return;

        if (knight == null)
        {
            Stop();
            return;
        }

        Vector2 toKnight = knight.position - transform.position;
        float dist = toKnight.magnitude;

        if (dist > detectRange)
        {
            Stop();
            return;
        }

        sr.flipX = toKnight.x < 0;          // кадрите гледат надясно

        if (dist <= attackRange)
        {
            Stop();
            if (Time.time >= nextAttack) StartCoroutine(Attack());
        }
        else
        {
            rb.linearVelocity = toKnight.normalized * moveSpeed;
            Play(walkState);
        }
    }

    void Stop()
    {
        rb.linearVelocity = Vector2.zero;
        Play(idleState);
    }

    IEnumerator Attack()
    {
        busy = true;
        Play(attackState, true);

        yield return new WaitForSeconds(hitDelay);
        foreach (var hit in Physics2D.OverlapCircleAll(HitPoint(), hitRadius))
        {
            var health = hit.GetComponent<KnightHealth>();
            if (health != null)
            {
                health.TakeDamage(damage);
                break;
            }
        }

        yield return new WaitForSeconds(attackDuration - hitDelay);
        nextAttack = Time.time + attackCooldown;
        busy = false;
    }

    // Вика се от KnightController при удар с меча
    public void TakeDamage(int dmg)
    {
        if (dead) return;
        hp -= dmg;
        StopAllCoroutines();
        sr.color = Color.white;
        if (hp <= 0) Die();
        else StartCoroutine(Stagger());
    }

    IEnumerator Stagger()
    {
        busy = true;
        Play(idleState);
        sr.color = hitColor;
        if (knight != null)
            rb.linearVelocity = ((Vector2)(transform.position - knight.position)).normalized * knockback;

        yield return new WaitForSeconds(stunTime);
        rb.linearVelocity = Vector2.zero;
        sr.color = Color.white;
        nextAttack = Time.time + 0.4f;
        busy = false;
    }

    void Die()
    {
        dead = true;
        busy = true;
        rb.linearVelocity = Vector2.zero;
        rb.simulated = false;
        Play(deathState, true);
        onDeath?.Invoke();
        Destroy(gameObject, corpseTime);
    }

    void Play(string state, bool restart = false)
    {
        if (anim == null || (!restart && current == state)) return;
        current = state;
        anim.Play(state, 0, 0f);
    }

    Vector2 HitPoint()
    {
        var off = hitOffset;
        if (sr != null && sr.flipX) off.x = -off.x;
        return (Vector2)transform.position + off;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectRange);
        Gizmos.color = Color.red;
        if (sr == null) sr = GetComponent<SpriteRenderer>();
        Gizmos.DrawWireSphere(HitPoint(), hitRadius);
    }
}