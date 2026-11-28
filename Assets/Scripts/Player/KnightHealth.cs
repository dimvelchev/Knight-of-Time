using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

// Живот на рицаря. Сложи го на Knight (до KnightController).
// Враговете викат TakeDamage. След удар мига в червено и за кратко е неуязвим.
public class KnightHealth : MonoBehaviour
{
    public int maxHp = 5;
    public float invincibleTime = 0.8f;     // колко време след удар не може да бъде ударен пак

    [Header("Смърт")]
    public bool reloadOnDeath = true;       // рестартира нивото
    public float reloadDelay = 2f;

    [Header("Събития")]
    public UnityEvent<int> onHpChanged;     // напр. за сърчицата в UI
    public UnityEvent onDeath;

    public int Hp { get; private set; }
    public bool IsDead => dead;

    SpriteRenderer sr;
    KnightController ctrl;
    float invincibleUntil;
    bool dead;

    void Awake()
    {
        Hp = maxHp;
        sr = GetComponent<SpriteRenderer>();
        ctrl = GetComponent<KnightController>();
    }

    public void TakeDamage(int dmg)
    {
        if (dead || Time.time < invincibleUntil) return;

        Hp = Mathf.Max(0, Hp - dmg);
        invincibleUntil = Time.time + invincibleTime;
        onHpChanged?.Invoke(Hp);

        if (Hp == 0) Die();
        else StartCoroutine(Flash());
    }

    public void Heal(int amount)
    {
        if (dead) return;
        Hp = Mathf.Min(maxHp, Hp + amount);
        onHpChanged?.Invoke(Hp);
    }

    IEnumerator Flash()
    {
        for (int i = 0; i < 4; i++)
        {
            sr.color = new Color(1f, 0.35f, 0.35f);
            yield return new WaitForSeconds(0.08f);
            sr.color = Color.white;
            yield return new WaitForSeconds(0.08f);
        }
    }

    void Die()
    {
        dead = true;
        StopAllCoroutines();
        sr.color = new Color(1f, 0.4f, 0.4f);
        if (ctrl != null)
        {
            ctrl.CanControl = false;
            ctrl.enabled = false;
        }
        var rb = GetComponent<Rigidbody2D>();
        if (rb != null) rb.linearVelocity = Vector2.zero;

        onDeath?.Invoke();
        if (reloadOnDeath) Invoke(nameof(Reload), reloadDelay);
    }

    void Reload()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}