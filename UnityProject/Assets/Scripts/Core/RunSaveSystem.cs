using System;
using System.IO;
using UnityEngine;

public sealed class RunSaveSystem : MonoBehaviour
{
    [Serializable]
    private sealed class SaveData
    {
        public int version = 1;
        public float playerX;
        public float playerY;
        public float playerZ;
        public int health;
        public int scrap;
        public int food;
        public int medicine;
    }

    [SerializeField] private Transform playerRoot;
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private ResourceInventory inventory;
    [SerializeField] private string saveFileName = "dead_zone_outbreak_save.json";
    [SerializeField] private bool loadOnStart = true;

    private string SavePath => Path.Combine(Application.persistentDataPath, saveFileName);

    private void Awake()
    {
        if (playerRoot == null)
            playerRoot = transform;
        if (playerHealth == null)
            playerHealth = GetComponent<PlayerHealth>();
        if (inventory == null)
            inventory = GetComponent<ResourceInventory>();
    }

    private void Start()
    {
        if (loadOnStart)
            Load();
    }

    public void Save()
    {
        if (playerRoot == null || playerHealth == null || inventory == null || playerHealth.IsDefeated)
            return;

        SaveData data = new SaveData
        {
            playerX = playerRoot.position.x,
            playerY = playerRoot.position.y,
            playerZ = playerRoot.position.z,
            health = playerHealth.CurrentHealth,
            scrap = inventory.Scrap,
            food = inventory.Food,
            medicine = inventory.Medicine
        };

        try
        {
            Directory.CreateDirectory(Application.persistentDataPath);
            File.WriteAllText(SavePath, JsonUtility.ToJson(data, true));
        }
        catch (Exception exception)
        {
            Debug.LogWarning("Could not save the current run: " + exception.Message);
        }
    }

    public void Load()
    {
        if (!File.Exists(SavePath) || playerRoot == null || playerHealth == null || inventory == null)
            return;

        try
        {
            SaveData data = JsonUtility.FromJson<SaveData>(File.ReadAllText(SavePath));
            if (data == null || data.version != 1)
            {
                Debug.LogWarning("The saved run uses an unsupported format.");
                return;
            }

            CharacterController controller = playerRoot.GetComponent<CharacterController>();
            if (controller != null)
                controller.enabled = false;

            playerRoot.position = new Vector3(data.playerX, data.playerY, data.playerZ);

            if (controller != null)
                controller.enabled = true;

            playerHealth.SetCurrentHealth(data.health);
            inventory.SetTotals(data.scrap, data.food, data.medicine);
        }
        catch (Exception exception)
        {
            Debug.LogWarning("Could not load the saved run: " + exception.Message);
        }
    }

    public void DeleteSave()
    {
        DeleteStoredRun();
    }

    public static void DeleteStoredRun()
    {
        string path = Path.Combine(Application.persistentDataPath, "dead_zone_outbreak_save.json");
        try
        {
            if (File.Exists(path))
                File.Delete(path);
        }
        catch (Exception exception)
        {
            Debug.LogWarning("Could not delete the saved run: " + exception.Message);
        }
    }

    private void OnApplicationPause(bool paused)
    {
        if (paused)
            Save();
    }

    private void OnApplicationFocus(bool focused)
    {
        if (!focused)
            Save();
    }

    private void OnDisable()
    {
        Save();
    }
}
