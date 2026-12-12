using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    public float fallHeight = -10f;

    private Rigidbody rb;
    private Vector3 spawnPosition;
    private Quaternion spawnRotation;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        spawnPosition = rb.position;
        spawnRotation = rb.rotation;
    }

    void FixedUpdate()
    {
        if (rb.position.y < fallHeight)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.position = spawnPosition;
            rb.rotation = spawnRotation;
        }
    }
}