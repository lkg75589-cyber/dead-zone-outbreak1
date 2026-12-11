using UnityEngine;

[RequireComponent(typeof(Collider))]
public sealed class ResourcePickup : MonoBehaviour
{
    [SerializeField] private SupplyType supplyType = SupplyType.Scrap;
    [SerializeField, Min(1)] private int amount = 1;
    [SerializeField] private bool destroyOnCollect = true;

    public void Configure(SupplyType type, int quantity)
    {
        supplyType = type;
        amount = Mathf.Max(1, quantity);
    }

    private void Awake()
    {
        Collider trigger = GetComponent<Collider>();
        trigger.isTrigger = true;

        if (GetComponent<Rigidbody>() == null)
        {
            Rigidbody body = gameObject.AddComponent<Rigidbody>();
            body.isKinematic = true;
            body.useGravity = false;
        }
    }

    private void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        ResourceInventory inventory = other.GetComponentInParent<ResourceInventory>();
        if (inventory == null)
            return;

        inventory.Add(supplyType, amount);

        if (destroyOnCollect)
            Destroy(gameObject);
    }
}
