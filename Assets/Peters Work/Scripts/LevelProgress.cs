using UnityEngine;
using TMPro;

public class LevelProgress : MonoBehaviour
{
    public int totalFruit = 65;

    public int gemsEarned = 0;

    [Header("Win Screen UI")]
    public TMP_Text fruitResultText;
    public TMP_Text gemResultText;

    private bool levelCompleted = false;

    public void CompleteLevel()
    {
        if (levelCompleted)
            return;

        levelCompleted = true;

        int collectedFruit = FruitCounter.Instance.GetFruitCount();

        // 1 gem for beating the level
        gemsEarned = 1;

        // 1 extra gem for collecting all fruit
        if (collectedFruit >= totalFruit)
        {
            gemsEarned++;
        }

        fruitResultText.text =
            ": " + collectedFruit + "/" + totalFruit;

        gemResultText.text =
            ": " + gemsEarned + "/2";

        //Debug.Log("Level completed. Gems earned: " + gemsEarned);
    }
}
