using UnityEngine;

public class GoalPost : MonoBehaviour
{
    public LevelProgress levelProgress;
    public GameManager gameManager;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Award green gem and activate win screen
            gameManager.Win();

            // Calculate final results
            levelProgress.CompleteLevel();
        }
    }
}