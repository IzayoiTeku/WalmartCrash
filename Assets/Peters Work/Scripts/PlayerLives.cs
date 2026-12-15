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
        currentLives--;
        if(currentLives <= 0)
        {
            currentLives = 0;
            isDead = true;
            gameManager.Lose();
        }
        else
        {
            isDead = true;
            playerRespawn.Respawn();
            isDead = false;
        }
    }
    void GameOver()
    {
        
    }
}
