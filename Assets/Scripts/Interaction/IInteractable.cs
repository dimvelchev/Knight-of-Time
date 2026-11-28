// Всеки обект, с който рицарят може да взаимодейства с E,
// имплементира този интерфейс и има Collider2D.
public interface IInteractable
{
    void Interact(KnightController knight);
}
