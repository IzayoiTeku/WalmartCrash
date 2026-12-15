using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    public Vector3 moveDirection = Vector3.right;
    public float moveDistance = 4f;
    public float moveSpeed = 1f;

    private Vector3 startPosition;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        startPosition = rb.position;
    }

    void FixedUpdate()
    {
        float movement = Mathf.Sin(Time.fixedTime * moveSpeed);

        Vector3 targetPosition = startPosition +
            moveDirection.normalized * movement * moveDistance;

        rb.MovePosition(targetPosition);
    }
}