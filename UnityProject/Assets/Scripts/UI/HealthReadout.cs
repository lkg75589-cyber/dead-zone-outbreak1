using UnityEngine;
using UnityEngine.UI;

public sealed class HealthReadout : MonoBehaviour
{
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private Text healthLabel;

    private void Awake()
    {
        if (playerHealth == null)
            playerHealth = FindFirstObjectByType<PlayerHealth>();
    }

    private void OnEnable()
    {
        if (playerHealth != null)
            playerHealth.HealthChanged += UpdateHealth;

        Refresh();
    }

    private void UpdateHealth(int current, int maximum)
    {
        if (healthLabel != null)
            healthLabel.text = $"HEALTH {current} / {maximum}";
    }

    private void Refresh()
    {
        if (playerHealth != null)
            UpdateHealth(playerHealth.CurrentHealth, playerHealth.MaxHealth);
    }

    private void OnDisable()
    {
        if (playerHealth != null)
            playerHealth.HealthChanged -= UpdateHealth;
    }
}
