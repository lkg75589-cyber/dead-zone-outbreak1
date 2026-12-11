using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Collider))]
public sealed class MissionController : MonoBehaviour
{
    [Header("Objective")]
    [SerializeField] private int requiredScrap = 3;
    [SerializeField] private int requiredMedicine = 1;
    [SerializeField] private Text objectiveLabel;
    [SerializeField] private Text inventoryLabel;

    [Header("References")]
    [SerializeField] private ResourceInventory inventory;
    [SerializeField] private GameFlowManager gameFlow;

    private bool completed;

    private void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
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

        if (inventory == null)
            inventory = FindFirstObjectByType<ResourceInventory>();

        if (gameFlow == null)
            gameFlow = FindFirstObjectByType<GameFlowManager>();
    }

    private void OnEnable()
    {
        if (inventory != null)
            inventory.InventoryChanged += RefreshUI;
    }

    private void Start()
    {
        RefreshUI();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (completed || inventory == null || other.GetComponentInParent<PlayerHealth>() == null)
            return;

        if (!inventory.Has(SupplyType.Scrap, requiredScrap) ||
            !inventory.Has(SupplyType.Medicine, requiredMedicine))
        {
            if (objectiveLabel != null)
                objectiveLabel.text = "Find the required supplies, then return to the extraction zone.";
            return;
        }

        completed = true;
        if (objectiveLabel != null)
            objectiveLabel.text = "Extraction successful.";

        if (gameFlow != null)
            gameFlow.CompleteMission();
    }

    private void RefreshUI()
    {
        if (inventoryLabel != null && inventory != null)
        {
            inventoryLabel.text = $"SCRAP {inventory.Scrap}   FOOD {inventory.Food}   MED {inventory.Medicine}";
        }

        if (objectiveLabel != null && !completed)
        {
            objectiveLabel.text = $"Objective: collect {requiredScrap} scrap and {requiredMedicine} medicine, then reach extraction.";
        }
    }

    private void OnDisable()
    {
        if (inventory != null)
            inventory.InventoryChanged -= RefreshUI;
    }
}
