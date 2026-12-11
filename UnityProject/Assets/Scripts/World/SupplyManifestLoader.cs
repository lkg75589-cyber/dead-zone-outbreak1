using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;

public sealed class SupplyManifestLoader : MonoBehaviour
{
    [Serializable]
    private sealed class Manifest
    {
        public int version;
        public SupplyEntry[] supplies;
    }

    [Serializable]
    private sealed class SupplyEntry
    {
        public string id;
        public string type;
        public int amount;
        public Vector3 position;
    }

    [SerializeField] private string manifestFileName = "supply_manifest.json";
    [SerializeField] private Vector3 pickupScale = new Vector3(0.55f, 0.55f, 0.55f);

    private void Start()
    {
        StartCoroutine(LoadManifest());
    }

    private IEnumerator LoadManifest()
    {
        string path = Path.Combine(Application.streamingAssetsPath, manifestFileName);
        if (!path.Contains("://"))
            path = "file://" + path;

        using (UnityWebRequest request = UnityWebRequest.Get(path))
        {
            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogWarning("Supply manifest could not be loaded: " + request.error);
                yield break;
            }

            Manifest manifest;
            try
            {
                manifest = JsonUtility.FromJson<Manifest>(request.downloadHandler.text);
            }
            catch (Exception exception)
            {
                Debug.LogError("Supply manifest JSON is invalid: " + exception.Message);
                yield break;
            }

            if (manifest == null || manifest.version != 1 || manifest.supplies == null)
            {
                Debug.LogWarning("Supply manifest has an unsupported or empty format.");
                yield break;
            }

            foreach (SupplyEntry entry in manifest.supplies)
                SpawnPickup(entry);
        }
    }

    private void SpawnPickup(SupplyEntry entry)
    {
        if (entry == null || entry.amount <= 0 ||
            !Enum.TryParse(entry.type, true, out SupplyType type))
            return;

        GameObject pickup = GameObject.CreatePrimitive(PrimitiveType.Cube);
        pickup.name = string.IsNullOrWhiteSpace(entry.id) ? type + "Pickup" : entry.id;
        pickup.transform.position = entry.position;
        pickup.transform.localScale = pickupScale;

        Collider pickupCollider = pickup.GetComponent<Collider>();
        pickupCollider.isTrigger = true;

        Renderer pickupRenderer = pickup.GetComponent<Renderer>();
        if (pickupRenderer != null)
        {
            Color color = type == SupplyType.Scrap
                ? new Color(0.75f, 0.62f, 0.35f)
                : type == SupplyType.Medicine
                    ? new Color(0.25f, 0.8f, 0.65f)
                    : new Color(0.85f, 0.8f, 0.35f);
            pickupRenderer.material.color = color;
        }

        ResourcePickup resourcePickup = pickup.AddComponent<ResourcePickup>();
        resourcePickup.Configure(type, entry.amount);
    }
}
