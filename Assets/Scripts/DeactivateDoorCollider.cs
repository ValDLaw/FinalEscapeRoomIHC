using UnityEngine;

public class DeactivateDoorCollider : MonoBehaviour
{
    // Reference to the specific target object
    public GameObject targetKey;
    public GameObject otherDoor;

    // Reference to the Mesh Collider component
    private MeshCollider meshCollider1;
    private MeshCollider meshCollider2;
    private MeshCollider keyCollider;

    // Reference to the Mesh Renderer component
    private MeshRenderer meshRenderer1;
    private MeshRenderer meshRenderer2;
    private MeshRenderer keyRenderer;

    void Start()
    {
        // Check if the target object is set
        if (targetKey == null)
        {
            Debug.LogError("Target object is not set.");
        }

        // Get the Mesh Collider component attached to this object
        meshCollider1 = GetComponent<MeshCollider>();
        if (otherDoor != null)
        {
            meshCollider2 = otherDoor.GetComponent<MeshCollider>();
        }
        keyCollider = targetKey.GetComponent<MeshCollider>();

        // Get the Mesh Renderer component attached to this object
        meshRenderer1 = GetComponent<MeshRenderer>();
        if (otherDoor != null)
        {
            meshRenderer2 = otherDoor.GetComponent<MeshRenderer>();
        }
        keyRenderer = targetKey.GetComponent<MeshRenderer>();


        // Check if Mesh Collider is attached
        if (meshCollider1 == null)
        {
            Debug.LogError("MeshCollider not found on the door.", gameObject);
        }

        if (keyCollider == null)
        {
            Debug.LogError("MeshCollider not found on the key.", gameObject);
        }

        // Check if Mesh Renderer is attached
        if (meshRenderer1 == null)
        {
            Debug.LogError("MeshRenderer not found on the door.", gameObject);
        }

        if (keyRenderer == null)
        {
            Debug.LogError("MeshRenderer not found on the key.", gameObject);
        }

        Debug.Log("Door started.");
    }

    void OnCollisionEnter(Collision collision)
    {
        Debug.Log("Collision started.");
        // Check if the object we collided with is the target object
        if (collision.gameObject == targetKey)
        {
            // Deactivate the Mesh Collider
            if (meshCollider1 != null)
            {
                meshCollider1.enabled = false;
            }

            if (meshCollider2 != null)
            {
                meshCollider2.enabled = false;
            }

            if (keyCollider != null)
            {
                keyCollider.enabled = false;
            }

            // Disable the Mesh Renderer to make the object invisible
            if (meshRenderer1 != null)
            {
                meshRenderer1.enabled = false;
            }

            if (meshRenderer2 != null)
            {
                meshRenderer2.enabled = false;
            }

            if (keyRenderer != null)
            {
                keyRenderer.enabled = false;
            }
        }
    }
}
