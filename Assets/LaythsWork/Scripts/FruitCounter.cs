using UnityEngine;
using TMPro;
using System.Collections;

public class FruitCounter : MonoBehaviour
{
    public static FruitCounter Instance;

    public TMP_Text counterText;
    public RectTransform fruitIcon;

    [Header("Fruit Sound Effects")]
    public AudioClip pickupSound;

    [Range(0f, 1f)]
    public float pickupVolume = 0.5f;

    [Header("Crate Sound Effects")]
    public AudioClip crateBreakSound;

    [Range(0f, 1f)]
    public float crateBreakVolume = 0.6f;

    private AudioSource audioSource;

    private int fruitCount = 0;

    private Coroutine bounceRoutine;

    private void Awake()
    {
        Instance = this;

        // Create audio source
        audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;
        audioSource.loop = false;

        UpdateCounter();
    }

    public void AddFruit()
    {
        fruitCount++;

        UpdateCounter();

        // Play fruit pickup sound
        if (pickupSound != null)
        {
            audioSource.PlayOneShot(
                pickupSound,
                pickupVolume
            );
        }

        // Animate fruit icon
        if (fruitIcon != null)
        {
            if (bounceRoutine != null)
                StopCoroutine(bounceRoutine);

            bounceRoutine = StartCoroutine(BounceIcon());
        }
    }

    // Play crate breaking sound
    public void PlayCrateSound()
    {
        if (crateBreakSound != null)
        {
            audioSource.PlayOneShot(
                crateBreakSound,
                crateBreakVolume
            );
        }
    }

    public int GetFruitCount()
    {
        return fruitCount;
    }

    private void UpdateCounter()
    {
        counterText.text = "\u00D7 " + fruitCount;
    }

    private IEnumerator BounceIcon()
    {
        float duration = 0.25f;
        float timer = 0f;

        while (timer < duration)
        {
            timer += Time.deltaTime;

            float t = Mathf.Clamp01(timer / duration);

            float scale =
                1f + Mathf.Sin(t * Mathf.PI) * 0.35f;

            fruitIcon.localScale = Vector3.one * scale;

            yield return null;
        }

        fruitIcon.localScale = Vector3.one;
    }
}