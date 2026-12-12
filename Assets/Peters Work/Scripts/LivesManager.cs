using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class LivesManager : MonoBehaviour
{
    public static LivesManager Instance;

    public int startLives = 3;
    public int currentLives;

    public TMP_Text livesText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentLives = startLives;
        UpdateLivesUI();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void LoseLife()
    {
        if(currentLives <= 0)
        {
            return;
        }
        currentLives--;

        UpdateLivesUI();

        Debug.Log("Lives: " + currentLives);

        if(currentLives <= 0)
        {
            FindFirstObjectByType<GameManager>().Lose();
        }
    }
    public void AddLife() 
    {
        currentLives++;
        UpdateLivesUI();
    }
    private void UpdateLivesUI() 
    {
        if(livesText != null)
        {
            livesText.text = "x " + currentLives;
        }
    }
}
