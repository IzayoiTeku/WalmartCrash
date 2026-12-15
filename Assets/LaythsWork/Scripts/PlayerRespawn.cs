using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    public float fallHeight = -10f;

    private Rigidbody rb;
    private Vector3 spawnPosition;
    private Quaternion spawnRotation;

    private PlayerLives playerLives;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        playerLives = GetComponent<PlayerLives>();
        spawnPosition = rb.position;
        spawnRotation = rb.rotation;
    }

    void FixedUpdate()
    {
        if (rb.position.y < fallHeight)
        {
            //Respawn();
            if(playerLives != null)
            {
                playerLives.LoseLife();
            }
            else
            {  
                Respawn();
            }
        }
    }

    public void SetCheckpoint(Vector3 newPosition)
    {
        spawnPosition = newPosition;
        Debug.Log("Checkpoint reached!");
    }

    public void Respawn()
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        rb.position = spawnPosition;
        rb.rotation = spawnRotation;
    }
}