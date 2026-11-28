using UnityEngine;
using UnityEngine.Events;

// Казва кога феята да се появи и какво да каже.
// Сложи го на празен обект в сцената и напиши репликите в Inspector.
//
//   Level Start         - в началото на нивото (след Delay секунди)
//   Knight Enters Zone  - когато рицарят влезе в зона
//                         (трябва Collider2D с отметка Is Trigger на същия обект)
//   Manual              - само когато го извикаш от код: GetComponent<FairyMessage>().Play();
public class FairyMessage : MonoBehaviour
{
    public enum When { LevelStart, KnightEntersZone, Manual }

    public When when = When.LevelStart;
    public float delay = 0.5f;
    public bool onlyOnce = true;

    [TextArea(2, 4)]
    public string[] lines;

    [Tooltip("Какво да стане, след като феята свърши (напр. да започне мисия)")]
    public UnityEvent onFinished;

    bool played;

    void Start()
    {
        if (when == When.LevelStart)
            Invoke(nameof(Play), delay);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (when == When.KnightEntersZone && other.GetComponent<KnightController>() != null)
            Play();
    }

    public void Play()
    {
        if (onlyOnce && played) return;
        played = true;

        if (FairyNarrator.Instance == null)
        {
            Debug.LogWarning("FairyMessage: в сцената няма обект с FairyNarrator.");
            return;
        }

        FairyNarrator.Instance.Say(lines, () => onFinished?.Invoke());
    }
}
