
using UnityEngine;

public class PharaohNPC : MonoBehaviour, IInteractable
{
    [Header("Dialogue")]
    [SerializeField] private DialogueManager dialogueManager;

    private bool dialogueStarted;

    public void Interact(KnightController knight)
    {
        if (dialogueStarted)
            return;

        if (dialogueManager == null)
        {
            Debug.LogError(
                "Pharaoh Dialogue Manager is not assigned!"
            );
            return;
        }

        dialogueStarted = true;

        dialogueManager.StartDialogue();

        Debug.Log("Pharaoh dialogue started!");
    }
}
