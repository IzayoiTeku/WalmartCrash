using UnityEngine;

public class EnemyCollision : MonoBehaviour
{
    public float bounceForce = 7f;
    public GameObject deathEffect;

    private bool isDead = false;

    private void OnCollisionEnter(Collision collision)
    {
        if (isDead) return;

        PlayerMovement player =
            collision.gameObject.GetComponentInParent<PlayerMovement>();

        if (player == null) return;

        Rigidbody playerRb = player.GetComponent<Rigidbody>();

        // Player spins into the enemy
        if (player.IsSpinning)
        {
            Die();
            return;
        }

        // Player lands on the enemy's head
        foreach (ContactPoint contact in collision.contacts)
        {
            if (contact.normal.y < -0.6f)
            {
                if (playerRb != null)
                {
                    playerRb.linearVelocity = new Vector3(
                        playerRb.linearVelocity.x,
                        bounceForce,
                        playerRb.linearVelocity.z
                    );
                }

                Die();
                return;
            }
        }

        //Player touches enemy normally
        //  PlayerRespawn respawn =
        //      player.GetComponent<PlayerRespawn>();
        

        // if (respawn != null)
        // {
        //     respawn.Respawn();
        // }
        PlayerLives lives =
        collision.gameObject.GetComponent<PlayerLives>();

        if (lives != null)
        {
            lives.LoseLife();
        }
    }

    private void Die()
    {
    isDead = true;

    if (deathEffect != null)
        {
        GameObject effect = Instantiate(
            deathEffect,
            transform.position,
            deathEffect.transform.rotation
        );

        Destroy(effect, 2f);
        }

    Destroy(gameObject);
    }
}