
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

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

    [Header("Level Manager")]
    [SerializeField] private VikingsLevelManager levelManager;

    private KnightController controller;
    private SpriteRenderer sr;

    private Color originalColor;
    private Coroutine flashRoutine;

    private bool dead;

    public bool IsDead => dead;
    public int CurrentHealth => currentHealth;

    private void Awake()
    {
        controller = GetComponent<KnightController>();
        sr = GetComponent<SpriteRenderer>();

        currentHealth = maxHealth;

        if (sr != null)
            originalColor = sr.color;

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

            flashRoutine =
                StartCoroutine(DamageFlash());
        }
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

    private void Die()
    {
        if (dead)
            return;

        dead = true;

        if (flashRoutine != null)
            StopCoroutine(flashRoutine);

        if (sr != null)
            sr.color = damageColor;

        controller.Die();

        Debug.Log("Player Game Over!");

        if (levelManager != null)
            levelManager.GameOver();
    }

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
