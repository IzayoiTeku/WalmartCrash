using UnityEngine;

[RequireComponent(typeof(SphereCollider))]
public class CollectibleGem : MonoBehaviour
{
    [System.NonSerialized] public GemTracker tracker;

    public float rotationSpeed = 90f;
    public float floatHeight = 0.15f;

    private Vector3 origin;
    private float age;
    private bool collected;

    private void Awake()
    {
        origin = transform.localPosition;
        GetComponent<SphereCollider>().isTrigger = true;
    }

    private void Update()
    {
        age += Time.deltaTime;

        // Rotate the gem
        transform.Rotate(Vector3.up,
            rotationSpeed * Time.deltaTime, Space.World);

        // Pop upwards when appearing
        float pop = Mathf.Sin(Mathf.PI *
            Mathf.Clamp01(age / 0.45f)) * 0.6f;

        // Float up and down
        transform.localPosition = origin + Vector3.up *
            (pop + Mathf.Sin(age * 3f) * floatHeight);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (collected || !tracker || !tracker.isActiveAndEnabled)
            return;

        if (!other.GetComponentInParent<PlayerMovement>())
            return;

        collected = true;

        tracker.RecordGem(this);

        gameObject.SetActive(false);
    }
}