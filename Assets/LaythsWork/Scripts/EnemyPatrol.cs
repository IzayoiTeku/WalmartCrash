using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    public float speed = 2f;
    public float patrolDistance = 3f;

    private Vector3 startPosition;
    private Rigidbody rb;
    private int direction = 1;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        startPosition = rb.position;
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
    }
}