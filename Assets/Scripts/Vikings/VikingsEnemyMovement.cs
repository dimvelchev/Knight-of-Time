
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class VikingEnemyMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 1.2f;

    private Transform target;
    private Rigidbody2D rb;
    private bool canMove = true;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        if (target == null || !canMove)
            return;

        Vector2 newPosition = Vector2.MoveTowards(
            rb.position,
            (Vector2)target.position,
            moveSpeed * Time.fixedDeltaTime
        );

        rb.MovePosition(newPosition);
    }

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }

    public void StopMovement()
    {
        canMove = false;
    }

    public void ResumeMovement()
    {
        canMove = true;
    }
}
