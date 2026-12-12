using UnityEngine;
using TMPro;

public class FruitCounter : MonoBehaviour
{
    public static FruitCounter Instance;

    public TMP_Text counterText;
    private int fruitCount = 0;

    private void Awake()
    {
        Instance = this;
        UpdateCounter();
    }

    public void AddFruit()
    {
        fruitCount++;
        UpdateCounter();
    }

    private void UpdateCounter()
    {
        counterText.text = "Fruit: " + fruitCount;
    }
}