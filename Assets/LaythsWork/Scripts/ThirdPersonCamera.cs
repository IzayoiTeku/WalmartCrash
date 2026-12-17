using UnityEngine;
using UnityEngine.InputSystem;

public class ThirdPersonFollow : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0f, 4f, -7f);
    public float smoothTime = 0.15f;

    private Vector3 velocity;

    public float sensitivity = 0.2f;
    public float minPitch = -20f;
    public float maxPitch = 60f;

    private float yaw;
    private float pitch;

    void Start()
    {
        if (target == null) return;

        Vector3 angles = transform.eulerAngles;
        yaw = angles.y;
        pitch = angles.x;


        transform.position = target.position + offset;
        AimAtPlayer();
    }

    void LateUpdate()
    {
        if (target == null) return;

        if(Mouse.current != null && Mouse.current.rightButton.isPressed)
        {
            Vector2 mouseDelta = Mouse.current.delta.ReadValue();
            yaw += mouseDelta.x * sensitivity;
            pitch -= mouseDelta.y * sensitivity;

            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
        }
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);

        Vector3 desiredPosition = target.position + rotation * offset;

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