using UnityEngine;

public class CollectibleFruit : MonoBehaviour
{
    public float rotationSpeed = 100f;
    public float floatSpeed = 3f;
    public float floatHeight = 0.15f;

    private Vector3 startPosition;
    private bool collected = false;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime,
            Space.World);

        transform.position = startPosition + Vector3.up *
            Mathf.Sin(Time.time * floatSpeed) * floatHeight;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (collected) return;

        if (other.GetComponentInParent<PlayerMovement>() != null)
        {
            collected = true;
            Debug.Log("Fruit collected!");
            Destroy(gameObject);
        }
    }
}