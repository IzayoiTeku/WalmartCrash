using UnityEngine;

public class BreakableCrate : MonoBehaviour
{
    public GameObject breakEffectPrefab;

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
            collision.gameObject.GetComponent<PlayerMovement>();

        if (player == null || !player.IsSpinning) return;

        isBroken = true;

        Collider crateCollider = GetComponent<Collider>();
        Vector3 burstPosition = crateCollider != null
            ? crateCollider.bounds.center
            : transform.position;

        if (breakEffectPrefab != null)
        {
            Instantiate(
                breakEffectPrefab,
                burstPosition,
                Quaternion.identity
            );
        }

        Destroy(gameObject);
    }
}