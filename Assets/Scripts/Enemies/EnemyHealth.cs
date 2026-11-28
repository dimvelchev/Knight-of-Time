using UnityEngine;

// Сложи на всеки враг. Врагът трябва да има Collider2D и да е на Layer "Enemy".
public class EnemyHealth : MonoBehaviour
{
    public int hp = 3;

    public void TakeDamage(int dmg)
    {
        hp -= dmg;
        if (hp <= 0) Destroy(gameObject);
    }
}
