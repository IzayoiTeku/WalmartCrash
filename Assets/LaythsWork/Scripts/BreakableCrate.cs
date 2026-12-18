using UnityEngine;

public class BreakableCrate : MonoBehaviour
{
    public GameObject breakEffectPrefab;
    public GameObject fruitPrefab;
    public float bounceForce = 6f;

    private bool isBroken;

    private void OnCollisionEnter(Collision collision)
    {
        TryBreak(collision);
    }

    private void OnCollisionStay(Collision collision)
    {
        TryBreak(collision);
    }

    private void TryBreak(Collision collision)
    {
        if (isBroken) return;

        PlayerMovement player =
            collision.gameObject.GetComponentInParent<PlayerMovement>();

        if (player == null) return;

        Rigidbody rb = player.GetComponent<Rigidbody>();

        CapsuleCollider body =
            player.GetComponent<CapsuleCollider>();

        Collider crate = GetComponent<Collider>();

        bool jumpedOn = false;

        // Check whether the player landed on top
        foreach (ContactPoint contact in collision.contacts)
        {
            if (body != null &&
                contact.otherCollider == body &&
                contact.normal.y < -0.8f &&
                body.bounds.min.y >= crate.bounds.max.y - 0.15f)
            {
                jumpedOn = true;
                break;
            }
        }

        // Only break when spinning or landing on top
        if (!player.IsSpinning && !jumpedOn) return;

        isBroken = true;

        // Bounce the player upward
        if (jumpedOn && rb != null)
        {
            rb.linearVelocity = new Vector3(
                rb.linearVelocity.x,
                bounceForce,
                rb.linearVelocity.z
            );
        }

        BreakCrate();
    }

    // Called when TNT explodes nearby
    public void BreakFromExplosion()
    {
        if (isBroken) return;

        isBroken = true;

        BreakCrate();
    }

    private void BreakCrate()
    {
        Collider crate = GetComponent<Collider>();

        Vector3 spawnPosition = crate.bounds.center;

        // Play crate breaking sound
        if (FruitCounter.Instance != null)
        {
            FruitCounter.Instance.PlayCrateSound();
        }

        // Spawn wooden debris
        if (breakEffectPrefab != null)
        {
            Instantiate(
                breakEffectPrefab,
                spawnPosition,
                breakEffectPrefab.transform.rotation
            );
        }

        // Spawn fruit
        if (fruitPrefab != null)
        {
            GameObject fruit = Instantiate(
                fruitPrefab,
                spawnPosition + Vector3.up * 0.5f
                    + Vector3.forward * 1.5f,
                fruitPrefab.transform.rotation
            );

            fruit.GetComponent<CollectibleFruit>()?.PopOut();
        }

        // Destroy the crate
        Destroy(gameObject);
    }
}