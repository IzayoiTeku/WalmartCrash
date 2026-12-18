using UnityEngine;

public class PlayerLives : MonoBehaviour
{
    public int maxLives = 3;
    public int currentLives;

    [Header("Sound Effects")]
    public AudioClip deathSound;

    [Range(0f, 1f)]
    public float deathVolume = 0.8f;

    private AudioSource audioSource;
    private PlayerRespawn playerRespawn;
    private GameManager gameManager;

    private bool isDead = false;

    void Start()
    {
        currentLives = maxLives;

        playerRespawn = GetComponent<PlayerRespawn>();
        gameManager = FindAnyObjectByType<GameManager>();

        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;
        audioSource.loop = false;
    }

    public void LoseLife()
    {
        if (isDead)
        {
            return;
        }

        isDead = true;

        // Play death sound
        if (deathSound != null)
        {
            audioSource.PlayOneShot(deathSound, deathVolume);
        }

        currentLives--;

        Debug.Log("Lives: " + currentLives);

        if (currentLives <= 0)
        {
            currentLives = 0;
            gameManager.Lose();
        }
        else
        {
            playerRespawn.Respawn();
            isDead = false;
        }
    }
}