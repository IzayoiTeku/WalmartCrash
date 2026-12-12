using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    public float fallHeight = -10f;

    private Rigidbody rb;
    private Vector3 spawnPosition;
    private Quaternion spawnRotation;

    private LivesManager livesManager;
    private bool isRespawning = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        spawnPosition = rb.position;
        spawnRotation = rb.rotation;

        livesManager = FindFirstObjectByType<LivesManager>();
    }

    void FixedUpdate()
    {
        if(isRespawning)
        {
            return;
        }
        if (rb.position.y < fallHeight)
        {
            Die();
        }
    }
    public void Die()
    {
        if(isRespawning)
        {
            return;
        }
        isRespawning = true;
        livesManager.LoseLife();
        if(livesManager.currentLives > 0)
        {
            Respawn();
        }

    }

    private void Respawn()
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.position = spawnPosition;
        rb.rotation = spawnRotation;

        isRespawning = false;
    }
    
}