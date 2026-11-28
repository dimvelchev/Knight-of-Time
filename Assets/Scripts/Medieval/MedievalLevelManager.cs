using UnityEngine;
using UnityEngine.Events;

public class MedievalLevelManager : MonoBehaviour
{
    [Header("Main Character")]
    [SerializeField] private KnightController knight;

    [Header("Enemies")]
    [SerializeField] private ArcherController[] archers;
    [SerializeField] private DarkSorcererAI boss;

    [Header("Level Settings")]
    [SerializeField] private bool startWithIntro = true;

    [Header("Events")]
    public UnityEvent onIntroStarted;
    public UnityEvent onLevelStarted;

    [Header("Runtime Status")]
    [SerializeField] private bool levelStarted;
    [SerializeField] private bool introActive;

    public bool LevelStarted => levelStarted;
    public bool IntroActive => introActive;

    private void Awake()
    {
        LockLevel();
    }

    private void Start()
    {
        if (startWithIntro)
        {
            StartIntro();
        }
        else
        {
            StartLevel();
        }
    }

    public void LockLevel()
    {
        levelStarted = false;

        if (knight != null)
        {
            knight.CanControl = false;

            Rigidbody2D rb =
                knight.GetComponent<Rigidbody2D>();

            if (rb != null)
                rb.linearVelocity = Vector2.zero;
        }

        SetEnemiesActive(false);
    }

    public void StartIntro()
    {
        LockLevel();

        introActive = true;

        onIntroStarted?.Invoke();
    }

    public void StartLevel()
    {
        if (levelStarted)
            return;

        introActive = false;
        levelStarted = true;

        if (knight != null)
            knight.CanControl = true;

        SetEnemiesActive(true);

        onLevelStarted?.Invoke();

        Debug.Log("Medieval level started!");
    }

    private void SetEnemiesActive(bool active)
    {
        if (archers != null)
        {
            foreach (ArcherController archer in archers)
            {
                if (archer != null)
                    archer.enabled = active;
            }
        }

        if (boss != null)
            boss.enabled = active;
    }

    [ContextMenu("TEST - Start Level")]
    private void TestStartLevel()
    {
        if (Application.isPlaying)
            StartLevel();
    }
}