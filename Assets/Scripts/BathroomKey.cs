using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BathroomKey : MonoBehaviour
{
    public Rigidbody targetRigidbody;

    // Reference to the target object's Renderer
    private Renderer targetRenderer;

    private void Start()
    {

        Debug.Log("INICIO Plant");
        // Get the Renderer component of the target object
        targetRenderer = targetRigidbody.GetComponent<Renderer>();

        // Make sure the target object starts invisible
        targetRenderer.enabled = false;
    }

    // OnTriggerEnter is called when the Collider other enters the trigger
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Trigger");
        // Check if the collider's game object has the tag "Toalle"

        Debug.Log("entro");
        // Make the target object visible
        if (!targetRenderer.enabled)
        {
            targetRenderer.enabled = true;
            Debug.Log("enable");
        }

    }
}
