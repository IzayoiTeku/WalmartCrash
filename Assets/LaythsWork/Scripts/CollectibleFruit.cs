using UnityEngine;

public class CollectibleFruit : MonoBehaviour
{
    public float rotationSpeed = 120f;
    public float floatSpeed = 3f;
    public float floatHeight = 0.15f;

    public float popHeight = 1.5f;
    public float popDuration = 0.5f;

    private Vector3 startPosition;
    private float popTimer;
    private bool isPopping;
    private bool collected;

    void Start()
    {
        if (!isPopping)
            startPosition = transform.position;
    }

    void Update()
    {
        transform.Rotate(Vector3.up,
            rotationSpeed * Time.deltaTime, Space.World);

        if (isPopping)
        {
            popTimer += Time.deltaTime;

            float t = Mathf.Clamp01(popTimer / popDuration);

            float height = Mathf.Sin(t * Mathf.PI) * popHeight;

            transform.position = startPosition + Vector3.up * height;

            if (t >= 1f)
                isPopping = false;
        }
        else
        {
            transform.position = startPosition + Vector3.up *
                Mathf.Sin(Time.time * floatSpeed) * floatHeight;
        }
    }

    public void PopOut()
    {
        startPosition = transform.position;
        popTimer = 0f;
        isPopping = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        TryCollect(other);
    }

    private void OnTriggerStay(Collider other)
    {
        TryCollect(other);
    }

    private void TryCollect(Collider other)
    {
        if (collected || isPopping) return;

        if (other.GetComponentInParent<PlayerMovement>() != null)
        {
            collected = true;
            if (FruitCounter.Instance != null)
        {
            FruitCounter.Instance.AddFruit();
        }
            Destroy(gameObject);
        }
    }
}