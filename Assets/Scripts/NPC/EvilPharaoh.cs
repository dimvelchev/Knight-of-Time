
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

// Злият фараон (ниво 3).
// Появява се само ако пъзелът в ниво 1 не е решен от първия път.
// Появява се само веднъж.

public class EvilPharaoh : MonoBehaviour
{
    public enum When
    {
        LevelStart,
        KnightNear,
        Manual
    }

    [Header("Условие")]
    public bool onlyIfPuzzleFailed = true;
    public bool testAlwaysAppear = false;

    [Header("Наказание")]
    public int hpToTake = 2;
    public bool canKill = false;

    [Header("Кога се появява")]
    public When appearWhen = When.KnightNear;
    public float nearDistance = 3f;
    public float delay = 0.3f;

    [Header("Съобщение")]
    public string speakerName = "Злият фараон";

    [TextArea(2, 4)]
    public string[] lines =
    {
        "Глупав рицарю... времето принадлежи на мен!"
    };

    public float charsPerSecond = 40f;
    public float autoNextAfter = 0f;
    public bool freezeKnight = true;

    [Header("Появяване / изчезване")]
    public bool disappearAfter = true;
    public float fadeTime = 0.6f;
    public Color appearTint = new Color(0.7f, 0.4f, 1f);

    [Header("Кутията с текста")]
    public int fontSize = 32;
    public Color boxColor = new Color(0.08f, 0.03f, 0.12f, 0.92f);
    public Color nameColor = new Color(1f, 0.78f, 0.25f);

    [Header("Анимации")]
    public string idleState = "EvilPharaoh_Idle";
    public string talkState = "EvilPharaoh_Talk";

    [Header("Събития")]
    public UnityEvent onFinished;

    private SpriteRenderer sr;
    private Animator anim;
    private KnightController knight;

    private GameObject ui;
    private Text nameText;
    private Text lineText;

    private bool appeared;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();

        if (sr != null)
            sr.enabled = false;

        BuildUI();
    }

    private void Start()
    {
        bool shouldCome =
            testAlwaysAppear ||
            (
                (!onlyIfPuzzleFailed ||
                 GameProgress.PuzzleFailedFirstTry)
                && !GameProgress.EvilPharaohDone
            );

        if (!shouldCome)
        {
            Destroy(gameObject);
            return;
        }

        knight = FindAnyObjectByType<KnightController>();

        if (appearWhen == When.LevelStart)
            Invoke(nameof(Appear), delay);
    }

    private void Update()
    {
        if (appeared ||
            appearWhen != When.KnightNear ||
            knight == null)
            return;

        if (Vector2.Distance(
            knight.transform.position,
            transform.position) <= nearDistance)
        {
            Appear();
        }
    }

    private void OnDestroy()
    {
        if (ui != null)
            Destroy(ui);
    }

    public void Appear()
    {
        if (appeared)
            return;

        appeared = true;

        GameProgress.EvilPharaohDone = true;

        StartCoroutine(Run());
    }

    private IEnumerator Run()
    {
        if (freezeKnight && knight != null)
            knight.CanControl = false;

        // Поява
        sr.enabled = true;

        PlayAnim(idleState);

        for (float t = 0; t < fadeTime; t += Time.deltaTime)
        {
            float k = t / fadeTime;

            sr.color = Color.Lerp(
                new Color(
                    appearTint.r,
                    appearTint.g,
                    appearTint.b,
                    0f
                ),
                Color.white,
                k
            );

            yield return null;
        }

        sr.color = Color.white;

        nameText.text = speakerName;

        ui.SetActive(true);

        // Диалог
        foreach (var line in lines)
        {
            PlayAnim(talkState);

            yield return Type(line);

            PlayAnim(idleState);

            yield return null;

            if (autoNextAfter > 0f)
            {
                for (
                    float t = 0;
                    t < autoNextAfter && !NextPressed();
                    t += Time.deltaTime
                )
                {
                    yield return null;
                }
            }
            else
            {
                while (!NextPressed())
                    yield return null;
            }
        }

        ui.SetActive(false);

        // ---------- ВЗИМА ЖИВОТ ОТ РИЦАРЯ ----------

        var health = knight != null
            ? knight.GetComponent<KnightHealth>()
            : null;

        if (health != null && hpToTake > 0)
        {
            // ПОПРАВКА: използваме CurrentHealth,
            // защото това е правилното име в KnightHealth.

            int amount = canKill
                ? hpToTake
                : Mathf.Min(
                    hpToTake,
                    health.CurrentHealth - 1
                );

            if (amount > 0)
                health.TakeDamage(amount);

            yield return new WaitForSeconds(0.4f);
        }

        // ---------- ИЗЧЕЗВАНЕ ----------

        if (disappearAfter)
        {
            for (float t = 0; t < fadeTime; t += Time.deltaTime)
            {
                sr.color = Color.Lerp(
                    Color.white,
                    new Color(
                        appearTint.r,
                        appearTint.g,
                        appearTint.b,
                        0f
                    ),
                    t / fadeTime
                );

                yield return null;
            }

            sr.enabled = false;
        }

        if (freezeKnight && knight != null)
            knight.CanControl = true;

        onFinished?.Invoke();
    }

    // ---------- ДИАЛОГ ----------

    private IEnumerator Type(string line)
    {
        lineText.text = "";

        yield return null;

        float shown = 0f;

        while (shown < line.Length)
        {
            if (NextPressed())
                break;

            shown += charsPerSecond * Time.deltaTime;

            lineText.text = line.Substring(
                0,
                Mathf.Min(line.Length, (int)shown)
            );

            yield return null;
        }

        lineText.text = line;
    }

    private void PlayAnim(string state)
    {
        if (anim != null)
            anim.Play(state);
    }

    private bool NextPressed()
    {
#if ENABLE_INPUT_SYSTEM

        var kb = Keyboard.current;

        return kb != null &&
            (
                kb.eKey.wasPressedThisFrame ||
                kb.spaceKey.wasPressedThisFrame
            );

#else

        return Input.GetKeyDown(KeyCode.E) ||
               Input.GetKeyDown(KeyCode.Space);

#endif
    }

    // ---------- ИНТЕРФЕЙС ----------

    private void BuildUI()
    {
        ui = new GameObject("EvilPharaoh_Dialogue");

        var canvas = ui.AddComponent<Canvas>();

        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 200;

        var scaler = ui.AddComponent<CanvasScaler>();

        scaler.uiScaleMode =
            CanvasScaler.ScaleMode.ScaleWithScreenSize;

        scaler.referenceResolution =
            new Vector2(1920, 1080);

        scaler.matchWidthOrHeight = 0.5f;

        var border = NewImage(
            "Box",
            ui.transform,
            Color.black
        );

        var brt = border.rectTransform;

        brt.anchorMin = new Vector2(0.15f, 0.04f);
        brt.anchorMax = new Vector2(0.85f, 0.26f);

        brt.offsetMin = brt.offsetMax = Vector2.zero;

        var fill = NewImage(
            "Fill",
            border.transform,
            boxColor
        );

        Stretch(
            fill.rectTransform,
            6f, 6f, 6f, 6f
        );

        nameText = NewText(
            "Name",
            fill.transform,
            nameColor,
            fontSize + 2,
            TextAnchor.UpperLeft
        );

        Stretch(
            nameText.rectTransform,
            28f, 28f, 14f, 0f
        );

        lineText = NewText(
            "Line",
            fill.transform,
            Color.white,
            fontSize,
            TextAnchor.UpperLeft
        );

        Stretch(
            lineText.rectTransform,
            28f, 28f, 64f, 20f
        );

        var hint = NewText(
            "Hint",
            fill.transform,
            new Color(1f, 1f, 1f, 0.6f),
            fontSize - 8,
            TextAnchor.LowerRight
        );

        hint.text = "[E]";

        Stretch(
            hint.rectTransform,
            16f, 16f, 10f, 10f
        );

        ui.SetActive(false);
    }

    private static Image NewImage(
        string name,
        Transform parent,
        Color color)
    {
        var go = new GameObject(
            name,
            typeof(RectTransform)
        );

        go.transform.SetParent(parent, false);

        var img = go.AddComponent<Image>();

        img.color = color;

        return img;
    }

    private static Text NewText(
        string name,
        Transform parent,
        Color color,
        int size,
        TextAnchor anchor)
    {
        var go = new GameObject(
            name,
            typeof(RectTransform)
        );

        go.transform.SetParent(parent, false);

        var t = go.AddComponent<Text>();

        t.font = Resources.GetBuiltinResource<Font>(
            "LegacyRuntime.ttf"
        );

        t.fontSize = size;
        t.color = color;
        t.alignment = anchor;

        t.horizontalOverflow = HorizontalWrapMode.Wrap;
        t.verticalOverflow = VerticalWrapMode.Overflow;

        return t;
    }

    // left, right, top, bottom
    private static void Stretch(
        RectTransform rt,
        float l,
        float r,
        float t,
        float b)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;

        rt.offsetMin = new Vector2(l, b);
        rt.offsetMax = new Vector2(-r, -t);
    }
}
