using UnityEngine;

public sealed class HealthPickup : MonoBehaviour
{
    [SerializeField, Min(1)] private int restoreAmount = 20;

    private void OnTriggerEnter(Collider other)
    {
        PlayerHealth health = other.GetComponentInParent<PlayerHealth>();
        if (health == null || health.IsDefeated)
            return;

        health.RestoreHealth(restoreAmount);
        Destroy(gameObject);
    }
}
