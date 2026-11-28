
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(KnightController))]
public class KnightHealth : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private int currentHealth = 100;

    [Header("References")]
    [SerializeField] private UniversalHealthBar healthBar;
    [SerializeField] private SpriteRenderer playerSprite;

    [Header("Damage Effect")]
    [SerializeField] private Color damageEffectColor = Color.red;
    [SerializeField] private float flashDuration = 0.15f;

    [Header("Damage Artifact")]
    [SerializeField] private bool damageArtifactActive = false;
    [SerializeField] private float damageMultiplier = 1.1f;

    [Header("Death Event")]
    [SerializeField] private UnityEvent onDeath;

    [Header("Level Manager")]
    [SerializeField] private MedievalLevelManager levelManager;

    private KnightController knightController;
    private Color originalColor;
    private Coroutine flashCoroutine;
    private bool isDead;

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;
    public bool IsDead => isDead;

    private void Awake()
    {
        knightController = GetComponent<KnightController>();

        maxHealth = Mathf.Max(1, maxHealth);

        currentHealth = Mathf.Clamp(
            currentHealth, 0, maxHealth
        );

        if (playerSprite == null)
            playerSprite = GetComponent<SpriteRenderer>();

        if (playerSprite != null)
            originalColor = playerSprite.color;

        if (levelManager == null)
        {
            levelManager =
                FindFirstObjectByType<MedievalLevelManager>();
        }
    }

    private void Start()
    {
        UpdateHealthBar();
    }

    // ---------- DAMAGE ----------

    public void TakeDamage(int amount)
    {
        if (isDead || amount <= 0)
            return;

        if (GameAudioManager.Instance != null)
        {
            GameAudioManager.Instance.PlayKnightGrunt();
        }

        float finalDamage = amount;

        if (damageArtifactActive)
            finalDamage *= damageMultiplier;

        int damage = Mathf.CeilToInt(finalDamage);

        currentHealth = Mathf.Max(
            0,
            currentHealth - damage
        );

        UpdateHealthBar();
        PlayDamageFlash();

        Debug.Log(
            "Knight received " + damage +
            " damage. HP: " +
            currentHealth + "/" + maxHealth
        );

        if (currentHealth <= 0)
            Die();
    }

    // ---------- HEAL ----------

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
            "Knight healed. HP: " +
            currentHealth + "/" + maxHealth
        );
    }

    // ---------- HEALTH BAR ----------

    private void UpdateHealthBar()
    {
        if (healthBar != null)
        {
            healthBar.SetHealth(
                currentHealth,
                maxHealth
            );
        }
    }

    // ---------- DAMAGE FLASH ----------

    private void PlayDamageFlash()
    {
        if (playerSprite == null)
            return;

        if (flashCoroutine != null)
            StopCoroutine(flashCoroutine);

        flashCoroutine = StartCoroutine(DamageFlash());
    }

    private IEnumerator DamageFlash()
    {
        playerSprite.color = damageEffectColor;

        yield return new WaitForSeconds(flashDuration);

        if (playerSprite != null && !isDead)
            playerSprite.color = originalColor;

        flashCoroutine = null;
    }

    // ---------- DAMAGE ARTIFACT ----------

    public void SetDamageArtifactActive(bool active)
    {
        damageArtifactActive = active;
    }

    // ---------- DEATH ----------

    private void Die()
    {
        if (isDead)
            return;

        isDead = true;

        if (flashCoroutine != null)
        {
            StopCoroutine(flashCoroutine);
            flashCoroutine = null;
        }

        knightController.Die();

        Debug.Log("KNIGHT DEFEATED!");

        // Trigger Medieval Game Over
        if (levelManager != null)
        {
            levelManager.GameOver();
        }
        else
        {
            Debug.LogError(
                "MedievalLevelManager not found!"
            );
        }

        onDeath?.Invoke();
    }


public void IncreaseMaxHealth(int amount, bool fillAddedHealth = true)
{
    if (amount <= 0 || isDead)
        return;

    maxHealth += amount;

    if (fillAddedHealth)
        currentHealth += amount;

    currentHealth = Mathf.Clamp(
        currentHealth,
        0,
        maxHealth
    );

    UpdateHealthBar();

    Debug.Log(
        "MAX HEALTH INCREASED! HP: " +
        currentHealth + "/" + maxHealth
    );
}


    // ---------- TESTING ----------

    [ContextMenu("Test: Take 10 Damage")]
    private void TestDamage()
    {
        if (Application.isPlaying)
            TakeDamage(10);
    }

    [ContextMenu("Test: Heal 20 HP")]
    private void TestHeal()
    {
        if (Application.isPlaying)
            Heal(20);
    }
}
