
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(KnightController))]
public class PlayerHealth : MonoBehaviour
{
    [Header("Health")]
    public int maxHealth = 100;

    [SerializeField] private int currentHealth;

    [Header("HUD")]
    [SerializeField] private Image healthFill;
    [SerializeField] private Text healthText;

    [Header("Damage Effect")]
    public Color damageColor = new Color(1f, 0.15f, 0.15f);
    public float flashDuration = 0.12f;

    [Header("Revive Artifact")]
    [SerializeField] private int reviveHealth = 50;

    [Header("Resurrection Visual")]
    [SerializeField] private ParticleSystem reviveGlow;
    [SerializeField] private float reviveDuration = 1.2f;
    [SerializeField] private float invisibleDuration = 0.45f;

    private bool reviveUsed;

    [Header("Level Manager")]
    [SerializeField] private VikingsLevelManager levelManager;

    private KnightController controller;
    private SpriteRenderer sr;

    private Coroutine flashRoutine;
    private Coroutine reviveRoutine;

    private bool dead;

    public bool IsDead => dead;
    public int CurrentHealth => currentHealth;

    private void Awake()
    {
        controller = GetComponent<KnightController>();
        sr = GetComponent<SpriteRenderer>();

        currentHealth = maxHealth;

        if (levelManager == null)
        {
            levelManager =
                FindFirstObjectByType<VikingsLevelManager>();
        }
    }

    private void Start()
    {
        UpdateHUD();
    }

    // ---------- TAKE DAMAGE ----------

    public void TakeDamage(int amount)
    {
        if (dead || amount <= 0)
            return;

        if (levelManager != null &&
            !levelManager.IsPlaying)
            return;

        currentHealth = Mathf.Max(
            0,
            currentHealth - amount
        );

        UpdateHUD();

        Debug.Log(
            "Knight received " + amount +
            " damage. HP: " + currentHealth +
            "/" + maxHealth
        );

        if (currentHealth <= 0)
        {
            Die();
            return;
        }

        if (sr != null)
        {
            if (flashRoutine != null)
                StopCoroutine(flashRoutine);

            flashRoutine = StartCoroutine(DamageFlash());
        }
    }

    // ---------- DAMAGE FLASH ----------

    private IEnumerator DamageFlash()
    {
        // Remember the color currently used by Knight.
        // This preserves the Eye of Horus aura.
        Color previousColor = sr.color;

        sr.color = damageColor;

        yield return new WaitForSeconds(flashDuration);

        if (sr != null)
            sr.color = previousColor;

        flashRoutine = null;
    }

    // ---------- HEAL ----------

    public void Heal(int amount)
    {
        if (dead || amount <= 0)
            return;

        currentHealth = Mathf.Min(
            maxHealth,
            currentHealth + amount
        );

        UpdateHUD();
    }

    // ---------- HUD ----------

    private void UpdateHUD()
    {
        if (healthFill != null)
        {
            healthFill.fillAmount =
                (float)currentHealth /
                Mathf.Max(1, maxHealth);
        }

        if (healthText != null)
        {
            healthText.text =
                currentHealth + " / " + maxHealth;
        }
    }

    // ---------- DEATH AND REVIVE ----------

    private void Die()
    {
        if (dead)
            return;

        bool hasEyeOfHorus =
            GameProgressManager.Instance != null &&
            GameProgressManager.Instance.EgyptChoice ==
            EgyptArtifactChoice.EyeOfHorus;

        // Eye of Horus allows ONE resurrection.
        if (hasEyeOfHorus && !reviveUsed)
        {
            reviveUsed = true;

            currentHealth = Mathf.Min(
                reviveHealth,
                maxHealth
            );

            UpdateHUD();

            if (flashRoutine != null)
            {
                StopCoroutine(flashRoutine);
                flashRoutine = null;
            }

            reviveRoutine =
                StartCoroutine(ResurrectionEffect());

            Debug.Log(
                "EYE OF HORUS ACTIVATED! Knight revived with " +
                currentHealth + " HP!"
            );

            return;
        }

        // Normal Game Over
        dead = true;

        if (flashRoutine != null)
        {
            StopCoroutine(flashRoutine);
            flashRoutine = null;
        }

        if (sr != null)
            sr.color = damageColor;

        controller.Die();

        Debug.Log("Player Game Over!");

        if (levelManager != null)
            levelManager.GameOver();
    }

    // ---------- RESURRECTION EFFECT ----------

    private IEnumerator ResurrectionEffect()
    {
        Debug.Log("Golden resurrection started!");

        // Hide Knight briefly.
        if (sr != null)
            sr.enabled = false;

        // Start golden particles.
        if (reviveGlow != null)
        {
            reviveGlow.Stop(
                true,
                ParticleSystemStopBehavior.StopEmittingAndClear
            );

            reviveGlow.Play();
        }

        // Short magical disappearance.
        yield return new WaitForSeconds(invisibleDuration);

        // Knight appears again with 50 HP.
        if (sr != null)
            sr.enabled = true;

        // Do NOT change sr.color here.
        // This preserves the Eye of Horus red aura.

        Debug.Log("Knight returned with " + currentHealth + " HP!");

        // Particles continue and fade naturally.
        // Do not stop them immediately.
        reviveRoutine = null;
    }

    // ---------- TESTS ----------

    [ContextMenu("Test Damage 10")]
    private void TestDamage()
    {
        if (Application.isPlaying)
            TakeDamage(10);
    }

    [ContextMenu("Test Heal 10")]
    private void TestHeal()
    {
        if (Application.isPlaying)
            Heal(10);
    }
}
