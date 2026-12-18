using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class GemTracker : MonoBehaviour
{
    public CollectibleGem blueGem;
    public CollectibleGem purpleGem;

    [Header("Gem HUD Icons")]
    public Image blueGemIcon;
    public Image purpleGemIcon;
    public Image greenGemIcon;

    public TMP_Text gemText;

    public int fruitGoalOverride = 0;

    private int goal;
    private int gems = 0;

    private bool unlocked = false;

    private bool blueCollected = false;
    private bool purpleCollected = false;
    private bool greenCollected = false;

    private Color lockedColor =
        new Color(0.25f, 0.25f, 0.25f, 0.6f);

    private void Awake()
    {
        if (blueGem == null || purpleGem == null ||
            blueGem == purpleGem)
        {
            Debug.LogError("Assign both gems!");
            enabled = false;
            return;
        }

        blueGem.tracker = this;
        purpleGem.tracker = this;

        blueGem.gameObject.SetActive(true);
        purpleGem.gameObject.SetActive(false);

        // Start all three icons dark
        if (blueGemIcon != null)
            blueGemIcon.color = lockedColor;

        if (purpleGemIcon != null)
            purpleGemIcon.color = lockedColor;

        if (greenGemIcon != null)
            greenGemIcon.color = lockedColor;

        Refresh();
    }

    private void Start()
    {
        goal = fruitGoalOverride;

        if (goal == 0)
        {
            // Count fruits around the map
            goal = FindObjectsByType<CollectibleFruit>(
                FindObjectsSortMode.None).Length;

            // Count fruits inside crates
            foreach (BreakableCrate crate in
                FindObjectsByType<BreakableCrate>(
                    FindObjectsSortMode.None))
            {
                if (crate.isActiveAndEnabled &&
                    crate.fruitPrefab != null)
                {
                    goal++;
                }
            }
        }

        Debug.Log("Total fruits required: " + goal);
    }

    private void Update()
    {
        if (unlocked || goal <= 0)
            return;

        if (FruitCounter.Instance == null)
            return;

        if (FruitCounter.Instance.GetFruitCount() >= goal)
        {
            unlocked = true;

            purpleGem.gameObject.SetActive(true);

            Debug.Log("Purple Gem Unlocked!");
        }
    }

    public void RecordGem(CollectibleGem gem)
    {
        if (gem == blueGem && !blueCollected)
        {
            blueCollected = true;
            gems++;

            ActivateIcon(blueGemIcon);

            Debug.Log("Blue Gem Collected!");
        }
        else if (gem == purpleGem && !purpleCollected)
        {
            purpleCollected = true;
            gems++;

            ActivateIcon(purpleGemIcon);

            Debug.Log("Purple Gem Collected!");
        }

        Refresh();
    }

    // Awarded automatically when finishing the level
    public void AwardGreenGem()
    {
        if (greenCollected)
            return;

        greenCollected = true;
        gems++;

        ActivateIcon(greenGemIcon);

        Refresh();

        Debug.Log("Green Gem Collected!");
        Debug.Log("Final Gems: " + gems + "/3");
    }

    private void ActivateIcon(Image icon)
    {
        if (icon != null)
        {
            icon.color = Color.white;

            StartCoroutine(BounceIcon(icon.rectTransform));
        }
    }

    private IEnumerator BounceIcon(RectTransform icon)
    {
        float duration = 0.35f;
        float timer = 0f;

        Vector3 originalScale = icon.localScale;

        while (timer < duration)
        {
            timer += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(timer / duration);

            float scale =
                1f + Mathf.Sin(t * Mathf.PI) * 0.5f;

            icon.localScale = originalScale * scale;

            yield return null;
        }

        icon.localScale = originalScale;
    }

    private void Refresh()
    {
        if (gemText != null)
        {
            gemText.text = gems + "/3";
        }
    }

    public int GetGemCount()
    {
        return gems;
    }
    public int GetFruitGoal()
    {
    return goal;
    }
}