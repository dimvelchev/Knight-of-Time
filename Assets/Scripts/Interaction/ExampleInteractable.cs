using UnityEngine;

// Пример: сложи го на сандък, врата, лост, феята и т.н.
// Обектът трябва да има Collider2D (може и Is Trigger).
public class ExampleInteractable : MonoBehaviour, IInteractable
{
    public string message = "Натисна E!";
    public bool onlyOnce = false;

    bool used;

    public void Interact(KnightController knight)
    {
        if (onlyOnce && used) return;
        used = true;

        Debug.Log(message);
        // тук сложи каквото трябва: отвори врата, пусни диалог, дай предмет...
    }
}
