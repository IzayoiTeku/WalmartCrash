using UnityEngine;
using TMPro;
using System.Collections;

public class FruitCounter : MonoBehaviour
{
    public static FruitCounter Instance;

    public TMP_Text counterText;
    public RectTransform fruitIcon;

    private int fruitCount = 0;

    private Coroutine bounceRoutine;

    private void Awake()
    {
        Instance = this;
        UpdateCounter();
    }

    public void AddFruit()
    {
        fruitCount++;
        UpdateCounter();

        if (fruitIcon != null)
        {
            if (bounceRoutine != null)
                StopCoroutine(bounceRoutine);

            bounceRoutine = StartCoroutine(BounceIcon());
        }
    }
    public int GetFruitCount()
    {
        return fruitCount;
    }

    private void UpdateCounter()
    {
        counterText.text = "× " + fruitCount;
    }

    private IEnumerator BounceIcon()
    {
        float duration = 0.25f;
        float timer = 0f;

        while (timer < duration)
        {
            timer += Time.deltaTime;

            float t = Mathf.Clamp01(timer / duration);
            float scale = 1f + Mathf.Sin(t * Mathf.PI) * 0.35f;

            fruitIcon.localScale = Vector3.one * scale;

            yield return null;
        }

        fruitIcon.localScale = Vector3.one;
    }
}