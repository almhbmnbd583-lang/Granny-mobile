using UnityEngine;

public class LockedDoor : MonoBehaviour
{
    public string requiredKey = "HouseKey";
    public float openAngle = 90f;
    public float openSpeed = 3f;
    bool opened;
    Quaternion closedRotation;
    Quaternion targetRotation;

    void Start()
    {
        closedRotation = transform.rotation;
        targetRotation = closedRotation;
    }

    void Update() { transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * openSpeed); }

    public void TryOpen(KeyInventory inventory)
    {
        if (opened || inventory == null || !inventory.HasKey(requiredKey)) return;
        opened = true;
        targetRotation = closedRotation * Quaternion.Euler(0, openAngle, 0);
    }
}