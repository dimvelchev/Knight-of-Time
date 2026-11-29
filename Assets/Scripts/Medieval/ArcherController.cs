
using UnityEngine;

[RequireComponent(typeof(Animator))]
public class ArcherController : MonoBehaviour
{
    [Header("Player Settings")]
    [SerializeField] private Transform player;
    [SerializeField] private float detectionRange = 10f;

    [Header("Attack Settings")]
    [SerializeField] private float attackInterval = 4f;
    [SerializeField] private float initialDelay = 0f;

    [Header("Arrow Settings")]
    [SerializeField] private ArrowProjectile arrowPrefab;
    [SerializeField] private Transform arrowSpawnPoint;

    [Header("Shoot Sound")]
    [SerializeField] private AudioClip rangedAttackSound;
    [Range(0f, 1f)]
    [SerializeField] private float rangedAttackVolume = 0.3f;

    private Animator animator;
    private AudioSource audioSource;
    private float timer;

    private void Awake()
    {
        animator = GetComponent<Animator>();

        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSource.spatialBlend = 0f;
    }

    private void Start()
    {
        timer = -initialDelay;
    }

    private void Update()
    {
        if (player == null)
        {
            GameObject target =
                GameObject.FindGameObjectWithTag("Player");

            if (target != null)
                player = target.transform;
        }

        if (player == null)
            return;

        float distance = Vector2.Distance(
            transform.position,
            player.position
        );

        if (distance > detectionRange)
            return;

        timer += Time.deltaTime;

        if (timer >= attackInterval)
        {
            animator.SetTrigger("Shoot");
            timer = 0f;
        }
    }

    public void ShootArrow()
    {
        if (player == null ||
            arrowPrefab == null ||
            arrowSpawnPoint == null)
            return;

        float distance = Vector2.Distance(
            transform.position,
            player.position
        );

        if (distance > detectionRange)
            return;

        ArrowProjectile arrow = Instantiate(
            arrowPrefab,
            arrowSpawnPoint.position,
            Quaternion.identity
        );

        arrow.LaunchAt(player);

        // Play shooting sound
        if (rangedAttackSound != null)
        {
            audioSource.PlayOneShot(
                rangedAttackSound,
                rangedAttackVolume
            );
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;

        Gizmos.DrawWireSphere(
            transform.position,
            detectionRange
        );
    }
}
