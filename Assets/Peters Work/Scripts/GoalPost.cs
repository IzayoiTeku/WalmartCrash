using UnityEngine;

public class GoalPost : MonoBehaviour
{
    public LevelProgress levelProgress;
    public GameManager gameManager;

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            levelProgress.CompleteLevel();
            gameManager.Win();
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
