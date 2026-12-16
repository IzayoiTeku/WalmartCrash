using UnityEngine;
using TMPro;
using System.Collections;

public class LivesUI : MonoBehaviour
{
    public PlayerLives playerLives;
    public TMP_Text livesText;
    public RectTransform livesIcon;

    private int previousLives;
    private Coroutine bounceRoutine;

    void Start()
    {
        previousLives = playerLives.currentLives;
        UpdateLives();
    }

    void Update()
    {
        if (playerLives.currentLives != previousLives)
        {
            if (playerLives.currentLives < previousLives)
            {
                
                if (livesIcon != null)
                {
                    if (bounceRoutine != null)
                        StopCoroutine(bounceRoutine);

                    bounceRoutine = StartCoroutine(BounceIcon());
                }
            }

            previousLives = playerLives.currentLives;
            UpdateLives();
        }
    }

    private void UpdateLives()
    {
        livesText.text = "x " + playerLives.currentLives;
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

            livesIcon.localScale = Vector3.one * scale;

            yield return null;
        }

        livesIcon.localScale = Vector3.one;
    }
}
