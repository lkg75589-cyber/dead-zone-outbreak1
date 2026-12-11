using UnityEngine;
using UnityEngine.Events;

public sealed class PlayerHealth : MonoBehaviour
{
    [SerializeField, Min(1)] private int maxHealth = 100;
    [SerializeField] private UnityEvent<int, int> onHealthChanged;
    [SerializeField] private UnityEvent onDefeated;

    public int CurrentHealth { get; private set; }
    public int MaxHealth => maxHealth;
    public bool IsDefeated => CurrentHealth <= 0;

    private void Awake()
    {
        CurrentHealth = maxHealth;
        onHealthChanged?.Invoke(CurrentHealth, maxHealth);
    }

    public void ApplyDamage(int amount)
    {
        if (amount <= 0 || IsDefeated)
            return;

        CurrentHealth = Mathf.Max(0, CurrentHealth - amount);
        onHealthChanged?.Invoke(CurrentHealth, maxHealth);

        if (IsDefeated)
        {
            onDefeated?.Invoke();
            GameFlowManager flow = FindFirstObjectByType<GameFlowManager>();
            if (flow != null)
                flow.ShowGameOver();
        }
    }

    public void RestoreHealth(int amount)
    {
        if (amount <= 0 || IsDefeated)
            return;

        CurrentHealth = Mathf.Min(maxHealth, CurrentHealth + amount);
        onHealthChanged?.Invoke(CurrentHealth, maxHealth);
    }
}
