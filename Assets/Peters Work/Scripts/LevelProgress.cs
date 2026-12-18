using UnityEngine;
using TMPro;

public class LevelProgress : MonoBehaviour
{
    public int totalFruit;
    public int gemsEarned;

    [Header("Win Screen UI")]
    public TMP_Text fruitResultText;
    public TMP_Text gemResultText;

    private bool levelCompleted = false;

    public void CompleteLevel()
    {
        if (levelCompleted)
            return;

        GemTracker gemTracker =
            FindAnyObjectByType<GemTracker>();

        if (gemTracker == null ||
            FruitCounter.Instance == null)
        {
            Debug.LogError("Missing GemTracker or FruitCounter!");
            return;
        }

        levelCompleted = true;

        // Get collected fruits
        int collectedFruit =
            FruitCounter.Instance.GetFruitCount();

        // Get total fruits including crates
        totalFruit = gemTracker.GetFruitGoal();

        // Get actual collected gems
        gemsEarned = gemTracker.GetGemCount();

        // Update win screen
        fruitResultText.text =
            ": " + collectedFruit + "/" + totalFruit;

        gemResultText.text =
            ": " + gemsEarned + "/3";

        Debug.Log("Level completed!");
        Debug.Log("Fruits: " + collectedFruit + "/" + totalFruit);
        Debug.Log("Gems: " + gemsEarned + "/3");
    }
}