using System.Collections.Generic;
using UnityEngine;

public class KeyInventory : MonoBehaviour
{
    HashSet<string> keys = new HashSet<string>();
    public void AddKey(string id) { keys.Add(id); }
    public bool HasKey(string id) { return keys.Contains(id); }
}