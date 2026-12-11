using System;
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

    public event Action<int, int> HealthChanged;

    private void Awake()
    {
        CurrentHealth = maxHealth;
        NotifyHealthChanged();
    }

    public void ApplyDamage(int amount)
    {
        if (amount <= 0 || IsDefeated)
            return;

        CurrentHealth = Mathf.Max(0, CurrentHealth - amount);
        NotifyHealthChanged();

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
        NotifyHealthChanged();
    }

    public void SetCurrentHealth(int value)
    {
        CurrentHealth = Mathf.Clamp(value, 1, maxHealth);
        NotifyHealthChanged();
    }

    private void NotifyHealthChanged()
    {
        HealthChanged?.Invoke(CurrentHealth, maxHealth);
        onHealthChanged?.Invoke(CurrentHealth, maxHealth);
    }
}
