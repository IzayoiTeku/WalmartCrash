using UnityEngine;

public class BreakableCrate : MonoBehaviour
{
    public GameObject breakEffectPrefab;
    public GameObject fruitPrefab;

    private bool isBroken;

    private void OnCollisionEnter(Collision collision)
    {
        TryBreak(collision);
    }

    private void OnCollisionStay(Collision collision)
    {
        TryBreak(collision);
    }

    private void TryBreak(Collision collision)
    {
        if (isBroken) return;

        PlayerMovement player =
            collision.gameObject.GetComponentInParent<PlayerMovement>();

        if (player == null || !player.IsSpinning) return;

        isBroken = true;

        Vector3 spawnPosition = GetComponent<Collider>().bounds.center;

        if (breakEffectPrefab != null)
        {
            Instantiate(breakEffectPrefab,
                spawnPosition, breakEffectPrefab.transform.rotation);
        }

        if (fruitPrefab != null)
        {
            GameObject fruit = Instantiate(
                fruitPrefab,
                spawnPosition + Vector3.up * 0.5f + Vector3.forward * 1.5f,
                fruitPrefab.transform.rotation
            );

            fruit.GetComponent<CollectibleFruit>()?.PopOut();
        }

        Destroy(gameObject);
    }
}