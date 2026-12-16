using UnityEngine;

public class PlayerLives : MonoBehaviour
{
    public int maxLives = 3;
    public int currentLives;

    private PlayerRespawn playerRespawn;
    private GameManager gameManager;

    private bool isDead = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentLives = maxLives;

        playerRespawn = GetComponent<PlayerRespawn>();
        gameManager = FindAnyObjectByType<GameManager>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void LoseLife()
    {
        if(isDead)
        {
            return;
        }
        isDead = true;
        currentLives--;
        Debug.Log("Lives: " + currentLives);
        if(currentLives <= 0)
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
