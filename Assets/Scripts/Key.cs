using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Key : MonoBehaviour
{
    public string keyName;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            CollectKey();
        }
    }

    private void CollectKey()
    {
        if (!FlagManager.Instance.IsKeyCollected(keyName))
        {
            FlagManager.Instance.CollectKey(keyName);
            // podemos destruir el objeto.
            Destroy(gameObject);
        }
    }
}
