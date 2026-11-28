
using UnityEngine;

[RequireComponent(typeof(DarkSorcererAI))]
public class BossHealthBarConnector : MonoBehaviour
{
    [Header("Health Bar Reference")]
    [SerializeField] private UniversalHealthBar bossHealthBar;

    [Header("Settings")]
    [SerializeField] private bool hideBarWhenDead = false;

    private DarkSorcererAI boss;

    private void Awake()
    {
        boss = GetComponent<DarkSorcererAI>();
    }

    private void Start()
    {
        if (bossHealthBar == null)
        {
            Debug.LogError(
                "Boss Health Bar is not assigned!",
                this
            );

            enabled = false;
            return;
        }

        UpdateHealthBar();
    }

    private void Update()
    {
        if (boss == null || bossHealthBar == null)
            return;

        UpdateHealthBar();

        if (boss.isDead && hideBarWhenDead)
        {
            bossHealthBar.gameObject.SetActive(false);
            enabled = false;
        }
    }

    private void UpdateHealthBar()
    {
        int current = Mathf.Clamp(
            boss.currentHealth,
            0,
            boss.maxHealth
        );

        int maximum = Mathf.Max(1, boss.maxHealth);

        bossHealthBar.SetHealth(current, maximum);
    }
}
