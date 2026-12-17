using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    public float speed = 2f;
    public float patrolDistance = 3f;
    public float turnSpeed = 5f;

    private Vector3 startPosition;
    private Rigidbody rb;
    private int direction = 1;

    private Animator animator;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();
        startPosition = rb.position;

        animator.SetBool("isWalking", true);
    }

    void FixedUpdate()
    {
        float targetX = startPosition.x +
            patrolDistance * direction;

        Vector3 targetPosition = new Vector3(
            targetX,
            startPosition.y,
            startPosition.z
        );

        rb.MovePosition(Vector3.MoveTowards(
            rb.position,
            targetPosition,
            speed * Time.fixedDeltaTime
        ));

        if (Mathf.Abs(rb.position.x - targetX) < 0.05f)
        {
            direction *= -1;
        }
                Vector3 movementDirection = Vector3.right * direction;

        Quaternion targetRotation =
            Quaternion.LookRotation(movementDirection);

        rb.MoveRotation(Quaternion.Slerp(
            rb.rotation,
            targetRotation,
            turnSpeed * Time.fixedDeltaTime
        ));
    }
}