using UnityEngine;

public class ThirdPersonFollow : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0f, 4f, -7f);
    public float smoothTime = 0.15f;

    private Vector3 velocity;

    void Start()
    {
        if (target == null) return;

        transform.position = target.position + offset;
        AimAtPlayer();
    }

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 desiredPosition = target.position + offset;

        transform.position = Vector3.SmoothDamp(
            transform.position,
            desiredPosition,
            ref velocity,
            smoothTime
        );

        AimAtPlayer();
    }

    void AimAtPlayer()
    {
        transform.LookAt(target.position + Vector3.up * 0.5f);
    }
}