using UnityEngine;

public class CheckpointCrate : MonoBehaviour
{
    public GameObject breakEffectPrefab;
    public float bounceForce = 6f;

    private bool activated = false;

    private void OnCollisionEnter(Collision collision)
    {
        TryActivate(collision);
    }

    private void OnCollisionStay(Collision collision)
    {
        TryActivate(collision);
    }

    private void TryActivate(Collision collision)
    {
        if (activated) return;

        PlayerMovement player =
            collision.gameObject.GetComponentInParent<PlayerMovement>();

        if (player == null) return;

        bool jumpedOn = false;

        foreach (ContactPoint contact in collision.contacts)
        {
            if (contact.normal.y < -0.6f)
            {
                jumpedOn = true;
                break;
            }
        }

        if (!player.IsSpinning && !jumpedOn) return;

        PlayerRespawn respawn =
            player.GetComponent<PlayerRespawn>();

        if (respawn == null) return;

        activated = true;

        Vector3 checkpointPosition =
            transform.position + Vector3.up * 0.6f;

        respawn.SetCheckpoint(checkpointPosition);

        if (jumpedOn)
        {
            Rigidbody rb = player.GetComponent<Rigidbody>();

            rb.linearVelocity = new Vector3(
                rb.linearVelocity.x,
                bounceForce,
                rb.linearVelocity.z
            );
        }

        if (breakEffectPrefab != null)
        {
            Instantiate(breakEffectPrefab,
                transform.position,
                breakEffectPrefab.transform.rotation);
        }

        Destroy(gameObject);
    }
}