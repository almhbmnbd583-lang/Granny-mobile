using UnityEngine;

public class KeyPickup : MonoBehaviour
{
    public string keyId = "HouseKey";

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        KeyInventory inventory = other.GetComponent<KeyInventory>();
        if (inventory != null) inventory.AddKey(keyId);
        Destroy(gameObject);
    }
}