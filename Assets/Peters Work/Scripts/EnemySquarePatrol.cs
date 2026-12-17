using UnityEngine;

public class EnemySquarePatrol : MonoBehaviour
{
    public Transform[] patrolPoints;
    public float speed = 7f;
    public float turnSpeed = 14f;
    private Animator animator;

    private Rigidbody rb;
    private int currentPoint = 0;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }
    }

    void FixedUpdate()
    {
        if (patrolPoints.Length == 0)
            return;

        Vector3 target = patrolPoints[currentPoint].position;

        Vector3 direction = target - rb.position;
        direction.y = 0f;

        if (direction.magnitude < 0.2f)
        {
            currentPoint = (currentPoint + 1) % patrolPoints.Length;
            return;
        }

        Vector3 moveDirection = direction.normalized;

        
        rb.MovePosition(
            rb.position + moveDirection * speed * Time.fixedDeltaTime
        );

        Quaternion targetRotation =
                Quaternion.LookRotation(moveDirection) *
                Quaternion.Euler(0f, 180f, 0f);

        rb.MoveRotation(
            Quaternion.Slerp(
                rb.rotation,
                targetRotation,
                turnSpeed * Time.fixedDeltaTime
            )
        );

        
        if (animator != null)
        {
            animator.SetBool("isWalking", true);
        }
    }
}
