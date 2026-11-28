
using UnityEngine;

[RequireComponent(typeof(UniversalHealthBar))]
public class BossHealthBarUI : MonoBehaviour
{
    private UniversalHealthBar healthBar;
    private DarkSorcererAI boss;

    private int lastHealth = -1;
    private int lastMaxHealth = -1;

    private void Awake()
    {
        healthBar = GetComponent<UniversalHealthBar>();
    }

    private void Start()
    {
        FindBoss();
        UpdateHealthBar();
    }

    private void Update()
    {
        if (boss == null)
        {
            FindBoss();
            return;
        }

        if (boss.currentHealth != lastHealth ||
            boss.maxHealth != lastMaxHealth)
        {
            UpdateHealthBar();
        }
    }

    private void FindBoss()
    {
        boss = FindAnyObjectByType<DarkSorcererAI>();

        if (boss != null)
        {
            Debug.Log("Boss Health Bar connected successfully!");
            UpdateHealthBar();
        }
    }

    private void UpdateHealthBar()
    {
        if (boss == null || healthBar == null)
            return;

        int max = Mathf.Max(1, boss.maxHealth);

        int current = Mathf.Clamp(
            boss.currentHealth,
            0,
            max
        );

        healthBar.SetHealth(current, max);

        lastHealth = current;
        lastMaxHealth = max;
    }
}

