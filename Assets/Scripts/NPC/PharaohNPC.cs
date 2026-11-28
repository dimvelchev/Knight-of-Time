using System.Collections;
using UnityEngine;
using UnityEngine.Events;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

// Фараонът - NPC без балончета.
// Когато рицарят натисне E до него, фараонът "говори" (анимация Talk).
// Всяко следващо E (или Space) минава на следващата реплика; след последната спира.
// Репликите се подават към вашия UI чрез събитието On Line (ако имате такъв).
//
// На обекта трябват: SpriteRenderer, Animator (състояния Pharaoh_Idle и Pharaoh_Talk), Collider2D.
public class PharaohNPC : MonoBehaviour, IInteractable
{
    [TextArea(2, 4)]
    public string[] lines = { "Добре дошъл в моето царство, рицарю." };

    public bool freezeKnight = true;

    [Header("Анимации")]
    public string idleState = "Pharaoh_Idle";
    public string talkState = "Pharaoh_Talk";

    [Header("Събития")]
    public UnityEvent<string> onLine;           // всяка реплика - за вашия UI
    public UnityEvent onFinished;               // след разговора

    Animator anim;
    bool talking;

    void Awake()
    {
        anim = GetComponent<Animator>();
    }

    // Вика се от KnightController, когато рицарят натисне E до фараона
    public void Interact(KnightController k)
    {
        if (!talking) StartCoroutine(Talk(k));
    }

    IEnumerator Talk(KnightController k)
    {
        talking = true;
        if (freezeKnight && k != null) k.CanControl = false;

        foreach (var line in lines)
        {
            onLine?.Invoke(line);
            PlayAnim(talkState);
            yield return null;                          // да не хване същото натискане
            while (!NextPressed()) yield return null;
        }

        PlayAnim(idleState);
        if (freezeKnight && k != null) k.CanControl = true;
        onFinished?.Invoke();
        yield return null;
        talking = false;
    }

    void PlayAnim(string state)
    {
        if (anim != null) anim.Play(state);
    }

    bool NextPressed()
    {
#if ENABLE_INPUT_SYSTEM
        var kb = Keyboard.current;
        return kb != null && (kb.eKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame);
#else
        return Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Space);
#endif
    }
}
