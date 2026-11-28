using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

// Феята-разказвач. Скрита е, докато някой не я извика:
//   FairyNarrator.Instance.Say(new[] { "Ред 1", "Ред 2" });
// Появява се до рицаря, говори в балонче над главата си и изчезва.
// E или Space прескачат реплика.
//
// На обекта Fairy трябват: SpriteRenderer, Animator
// (със състояния Fairy_Idle и Fairy_Talk) и този скрипт.
public class FairyNarrator : MonoBehaviour
{
    public static FairyNarrator Instance { get; private set; }

    [Header("Позиция")]
    public Vector2 offsetFromKnight = new Vector2(0.9f, 0.9f);   // до рицаря, малко над него
    public bool followKnight = true;
    public float followSmooth = 5f;

    [Header("Реплики")]
    public float secondsPerChar = 0.05f;      // колко време стои текстът
    public float minSecondsPerLine = 2f;
    public bool freezeKnight = true;          // рицарят не може да мърда, докато тя говори

    [Header("Балонче")]
    public float bubbleWidth = 260f;
    public int fontSize = 20;
    public Vector2 bubbleOffset = new Vector2(0f, 0.45f);
    public float bubbleScale = 0.01f;

    [Header("Имена на анимациите")]
    public string idleState = "Fairy_Idle";
    public string talkState = "Fairy_Talk";

    public bool IsBusy => busy;

    SpriteRenderer sr;
    Animator anim;
    KnightController knight;

    GameObject bubble;
    RectTransform bubbleRect;
    Text text;

    readonly Queue<(string[] lines, Action done)> queue = new Queue<(string[], Action)>();
    bool busy;

    void Awake()
    {
        Instance = this;
        sr = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
        BuildBubble();
        SetAlpha(0f);
        sr.enabled = false;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    // ---------- извикване ----------

    public void Say(string[] lines, Action onDone = null)
    {
        if (lines == null || lines.Length == 0) { onDone?.Invoke(); return; }
        queue.Enqueue((lines, onDone));
        if (!busy) StartCoroutine(Run());
    }

    public void Say(string line) => Say(new[] { line });

    IEnumerator Run()
    {
        busy = true;
        if (knight == null) knight = FindFirstObjectByType<KnightController>();
        if (freezeKnight && knight != null) knight.CanControl = false;

        transform.position = TargetPos();
        sr.enabled = true;
        PlayAnim(idleState);
        yield return Fade(0f, 1f, 0.3f);

        while (queue.Count > 0)
        {
            var (lines, done) = queue.Dequeue();
            foreach (var line in lines)
            {
                ShowLine(line);
                PlayAnim(talkState);

                float time = Mathf.Max(minSecondsPerLine, line.Length * secondsPerChar);
                yield return null;                       // да не хване същото натискане
                for (float t = 0; t < time; t += Time.deltaTime)
                {
                    if (SkipPressed()) break;
                    yield return null;
                }

                bubble.SetActive(false);
                PlayAnim(idleState);
                yield return new WaitForSeconds(0.15f);
            }
            done?.Invoke();
        }

        yield return Fade(1f, 0f, 0.3f);
        sr.enabled = false;
        if (freezeKnight && knight != null) knight.CanControl = true;
        busy = false;
    }

    void LateUpdate()
    {
        if (!busy || knight == null) return;

        if (followKnight)
            transform.position = Vector3.Lerp(transform.position, TargetPos(), followSmooth * Time.deltaTime);

        // гледа към рицаря (кадрите гледат надясно)
        sr.flipX = transform.position.x > knight.transform.position.x;
    }

    Vector3 TargetPos()
    {
        if (knight == null) return transform.position;
        return knight.transform.position + (Vector3)offsetFromKnight;
    }

    // ---------- помощни ----------

    void PlayAnim(string state)
    {
        if (anim != null) anim.Play(state);
    }

    IEnumerator Fade(float from, float to, float duration)
    {
        for (float t = 0; t < duration; t += Time.deltaTime)
        {
            SetAlpha(Mathf.Lerp(from, to, t / duration));
            yield return null;
        }
        SetAlpha(to);
    }

    void SetAlpha(float a)
    {
        var c = sr.color;
        c.a = a;
        sr.color = c;
    }

    bool SkipPressed()
    {
#if ENABLE_INPUT_SYSTEM
        var kb = Keyboard.current;
        return kb != null && (kb.eKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame);
#else
        return Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Space);
#endif
    }

    // ---------- балончето (създава се само, нищо не трябва да се настройва) ----------

    void BuildBubble()
    {
        bubble = new GameObject("SpeechBubble", typeof(RectTransform));
        bubble.transform.SetParent(transform, false);

        var canvas = bubble.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.sortingOrder = 100;
        var scaler = bubble.AddComponent<CanvasScaler>();
        scaler.dynamicPixelsPerUnit = 4f;                // по-остър текст

        bubbleRect = bubble.GetComponent<RectTransform>();
        bubbleRect.pivot = new Vector2(0.5f, 0f);
        bubbleRect.localScale = Vector3.one * bubbleScale;
        bubbleRect.localPosition = bubbleOffset;

        // опашка на балончето (отдолу)
        var tailBorder = NewImage("TailBorder", bubble.transform, Color.black);
        PlaceTail(tailBorder.rectTransform, 20f);

        // черна рамка + бял фон
        var border = NewImage("Border", bubble.transform, Color.black);
        Stretch(border.rectTransform, 0f);
        var fill = NewImage("Fill", border.transform, Color.white);
        Stretch(fill.rectTransform, 3f);

        var tailFill = NewImage("TailFill", bubble.transform, Color.white);
        PlaceTail(tailFill.rectTransform, 13f);

        var textGo = new GameObject("Text", typeof(RectTransform));
        textGo.transform.SetParent(fill.transform, false);
        text = textGo.AddComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = fontSize;
        text.color = Color.black;
        text.alignment = TextAnchor.MiddleCenter;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        Stretch(text.rectTransform, 8f);

        bubble.SetActive(false);
    }

    void ShowLine(string line)
    {
        text.text = line;
        float innerWidth = bubbleWidth - 2 * (3f + 8f);
        var settings = text.GetGenerationSettings(new Vector2(innerWidth, 0f));
        float h = text.cachedTextGeneratorForLayout.GetPreferredHeight(line, settings) / text.pixelsPerUnit;
        bubbleRect.sizeDelta = new Vector2(bubbleWidth, h + 2 * (3f + 8f));
        bubble.SetActive(true);
    }

    static Image NewImage(string name, Transform parent, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var img = go.AddComponent<Image>();
        img.color = color;
        return img;
    }

    static void Stretch(RectTransform rt, float inset)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(inset, inset);
        rt.offsetMax = new Vector2(-inset, -inset);
    }

    static void PlaceTail(RectTransform rt, float size)
    {
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(size, size);
        rt.anchoredPosition = new Vector2(0f, 2f);
        rt.localRotation = Quaternion.Euler(0, 0, 45f);
    }
}
