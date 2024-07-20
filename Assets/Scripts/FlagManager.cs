using UnityEngine;
using System.Collections.Generic;

public class FlagManager : MonoBehaviour
{
    public static FlagManager Instance { get; private set; }
    
    private Dictionary<string, bool> keyFlags;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
        InitializeFlags();
    }

    private void InitializeFlags()
    {
        keyFlags = new Dictionary<string, bool>();
        keyFlags.Add("Key1", false);
        // keyFlags.Add("Key2", false);
        // keyFlags.Add("Key3", false);
    }

    public bool IsKeyCollected(string keyName)
    {
        if (keyFlags.ContainsKey(keyName))
        {
            return keyFlags[keyName];
        }
        return false;
    }

    public void CollectKey(string keyName)
    {
        if (keyFlags.ContainsKey(keyName))
        {
            keyFlags[keyName] = true;
            Debug.Log($"Key {keyName} collected.");
        }
        else
        {
            Debug.LogWarning($"Key {keyName} not found in the flag manager.");
        }
    }
}
