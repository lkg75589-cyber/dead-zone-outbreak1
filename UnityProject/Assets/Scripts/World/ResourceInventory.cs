using System;
using UnityEngine;

public enum SupplyType
{
    Scrap,
    Food,
    Medicine
}

public sealed class ResourceInventory : MonoBehaviour
{
    [SerializeField, Min(0)] private int startingScrap;
    [SerializeField, Min(0)] private int startingFood;
    [SerializeField, Min(0)] private int startingMedicine;

    public int Scrap { get; private set; }
    public int Food { get; private set; }
    public int Medicine { get; private set; }

    public event Action InventoryChanged;

    private void Awake()
    {
        Scrap = startingScrap;
        Food = startingFood;
        Medicine = startingMedicine;
    }

    public void Add(SupplyType type, int amount)
    {
        if (amount <= 0)
            return;

        switch (type)
        {
            case SupplyType.Scrap:
                Scrap += amount;
                break;
            case SupplyType.Food:
                Food += amount;
                break;
            case SupplyType.Medicine:
                Medicine += amount;
                break;
            default:
                return;
        }

        InventoryChanged?.Invoke();
    }

    public int Count(SupplyType type)
    {
        switch (type)
        {
            case SupplyType.Scrap: return Scrap;
            case SupplyType.Food: return Food;
            case SupplyType.Medicine: return Medicine;
            default: return 0;
        }
    }

    public bool Has(SupplyType type, int amount)
    {
        return amount >= 0 && Count(type) >= amount;
    }

    public void SetTotals(int scrap, int food, int medicine)
    {
        Scrap = Mathf.Max(0, scrap);
        Food = Mathf.Max(0, food);
        Medicine = Mathf.Max(0, medicine);
        InventoryChanged?.Invoke();
    }
}
