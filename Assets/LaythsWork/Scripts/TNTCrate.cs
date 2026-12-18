using UnityEngine;
using TMPro;
using System.Collections;

public class TNTCrate : MonoBehaviour
{
    public TMP_Text countdownText;
    public Material flashMaterial;
    public GameObject explosionEffect;

    public float explosionRadius = 4f;
    public float bounceForce = 6f;
    public int countdownSeconds = 3;

    private bool activated;
    private bool exploded;

    private Renderer crateRenderer;
    private Material originalMaterial;

    private void Awake()
    {
        crateRenderer = GetComponent<Renderer>();
        originalMaterial = crateRenderer.sharedMaterial;
    }

    private void OnCollisionEnter(Collision collision)
    {
        CheckCollision(collision);
    }

    private void OnCollisionStay(Collision collision)
    {
        CheckCollision(collision);
    }

    private void CheckCollision(Collision collision)
    {
        if (exploded) return;

        PlayerMovement player =
            collision.gameObject.GetComponentInParent<PlayerMovement>();

        if (player == null) return;

        // Spinning causes an immediate explosion
        if (player.IsSpinning)
        {
            Explode();
            return;
        }

        if (activated) return;

        CapsuleCollider body =
            player.GetComponent<CapsuleCollider>();

        Collider crate = GetComponent<Collider>();

        foreach (ContactPoint contact in collision.contacts)
        {
            if (body != null &&
                contact.otherCollider == body &&
                contact.normal.y < -0.8f &&
                body.bounds.min.y >= crate.bounds.max.y - 0.15f)
            {
                activated = true;

                Rigidbody rb = player.GetComponent<Rigidbody>();

                if (rb != null)
                {
                    rb.linearVelocity = new Vector3(
                        rb.linearVelocity.x,
                        bounceForce,
                        rb.linearVelocity.z
                    );
                }

                StartCoroutine(Countdown());
                break;
            }
        }
    }

    private IEnumerator Countdown()
    {
        for (int i = countdownSeconds; i > 0; i--)
        {
            if (countdownText != null)
            {
                countdownText.text = i.ToString();
                countdownText.fontSize = 50;
            }

            // Flash faster as the countdown approaches zero
            int flashes = i == 1 ? 5 : 2;
            float interval = 1f / (flashes * 2);

            for (int j = 0; j < flashes; j++)
            {
                if (flashMaterial != null)
                    crateRenderer.sharedMaterial = flashMaterial;

                yield return new WaitForSeconds(interval);

                crateRenderer.sharedMaterial = originalMaterial;

                yield return new WaitForSeconds(interval);
            }
        }

        Explode();
    }

    public void Explode()
    {
        if (exploded) return;

        exploded = true;
        StopAllCoroutines();

        Vector3 center = GetComponent<Collider>().bounds.center;

        if (explosionEffect != null)
        {
            GameObject effect = Instantiate(
                explosionEffect,
                center,
                Quaternion.identity
            );

            Destroy(effect, 3f);
        }

        Collider[] nearbyObjects =
            Physics.OverlapSphere(center, explosionRadius);

        PlayerRespawn playerToRespawn = null;

        foreach (Collider nearby in nearbyObjects)
        {
            // Destroy nearby collectible fruit
            CollectibleFruit fruit = nearby.GetComponentInParent<CollectibleFruit>();
            if (fruit != null)
            {
                Destroy(fruit.gameObject);
                continue;
            }
            // Break nearby wooden crates
            BreakableCrate crate =
                nearby.GetComponentInParent<BreakableCrate>();

            if (crate != null)
            {
                crate.BreakFromExplosion();
            }

            // Trigger nearby TNT crates
            TNTCrate otherTNT =
                nearby.GetComponentInParent<TNTCrate>();

            if (otherTNT != null && otherTNT != this)
            {
                otherTNT.Explode();
            }

            // Detect the player
            PlayerRespawn player =
                nearby.GetComponentInParent<PlayerRespawn>();

            if (player != null)
            {
                playerToRespawn = player;
            }
        }

        if (playerToRespawn != null)
        {
            playerToRespawn.Respawn();
        }

        Destroy(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}