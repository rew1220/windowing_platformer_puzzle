using UnityEngine;

public class PlayerAnim : MonoBehaviour
{
    private Animator anim;
    private Rigidbody2D rb;
    private Vector2 lastMoveDir = Vector2.down; // 기본 정면(하)

    void Awake()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        Vector2 vel = rb.linearVelocity;
        bool isMoving = vel.sqrMagnitude > 0.01f;

        anim.SetBool("IsMoving", isMoving);

        if (isMoving)
            lastMoveDir = vel.normalized;

        anim.SetFloat("moveX", lastMoveDir.x);
        anim.SetFloat("moveY", lastMoveDir.y);
    }
}