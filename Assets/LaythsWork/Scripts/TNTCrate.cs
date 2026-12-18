using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class TNTCrate : MonoBehaviour
{
    public TMP_Text countdownText;
    public Material flashMaterial;
    public GameObject explosionEffect;

    [Header("Sound Effects")]
    public AudioClip explosionSound;

    [Range(0f, 1f)]
    public float explosionVolume = 1f;

    [Header("TNT Settings")]
    public float explosionRadius = 4f;
    public float bounceForce = 6f;
    public int countdownSeconds = 3;

    private bool activated = false;
    private bool exploded = false;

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

                // Bounce the player upward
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

            // Flash faster during the final second
            int flashes = i == 1 ? 5 : 2;
            float interval = 1f / (flashes * 2);

            for (int j = 0; j < flashes; j++)
            {
                if (flashMaterial != null)
                {
                    crateRenderer.sharedMaterial = flashMaterial;
                }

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

        // Prevent multiple life deductions from chain explosions
        HashSet<PlayerLives> affectedPlayers =
            new HashSet<PlayerLives>();

        ExplodeChain(affectedPlayers);

        foreach (PlayerLives player in affectedPlayers)
        {
            if (player != null)
            {
                player.LoseLife();
            }
        }
    }

    private void ExplodeChain(HashSet<PlayerLives> affectedPlayers)
    {
        if (exploded) return;

        exploded = true;

        StopAllCoroutines();

        // Play explosion sound
        PlayExplosionSound();

        Vector3 center = GetComponent<Collider>().bounds.center;

        // Spawn explosion particles
        if (explosionEffect != null)
        {
            GameObject effect = Instantiate(
                explosionEffect,
                center,
                Quaternion.identity
            );

            Destroy(effect, 3f);
        }

        Collider[] nearbyObjects = Physics.OverlapSphere(
            center,
            explosionRadius,
            ~0,
            QueryTriggerInteraction.Collide
        );

        foreach (Collider nearby in nearbyObjects)
        {
            // Destroy nearby floating fruit
            CollectibleFruit fruit =
                nearby.GetComponentInParent<CollectibleFruit>();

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
                otherTNT.ExplodeChain(affectedPlayers);
            }

            // Detect players inside the explosion
            PlayerLives player =
                nearby.GetComponentInParent<PlayerLives>();

            if (player != null)
            {
                affectedPlayers.Add(player);
            }
        }

        Destroy(gameObject);
    }

    private void PlayExplosionSound()
    {
        if (explosionSound == null)
        {
            Debug.LogWarning("TNT explosion sound is not assigned!");
            return;
        }

        // Create a temporary sound object
        GameObject soundObject = new GameObject("TNT Explosion Sound");

        AudioSource audioSource =
            soundObject.AddComponent<AudioSource>();

        audioSource.clip = explosionSound;
        audioSource.volume = explosionVolume;
        audioSource.spatialBlend = 0f;
        audioSource.playOnAwake = false;
        audioSource.loop = false;

        audioSource.Play();

        // Remove the sound object after playback
        Destroy(soundObject, explosionSound.length + 0.1f);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}