using UnityEngine;

public class GravityAndVisibilityController : MonoBehaviour
{
    // Reference to the target object's Rigidbody
    public Rigidbody targetRigidbody;

    // Reference to the target object's Renderer
    private Renderer targetRenderer;

    // Store the initial rotation of the trigger object
    private Quaternion initialRotation;

    private void Start()
    {
        // Capture the initial rotation of the trigger object
        initialRotation = transform.rotation;

        // Get the Renderer component of the target object
        targetRenderer = targetRigidbody.GetComponent<Renderer>();

        // Make sure the target object starts invisible
        targetRenderer.enabled = false;
    }

    private void Update()
    {
        // Check if the rotation of the trigger object has changed
        if (HasRotationChanged())
        {
            // Activate gravity on the target object if not already activated
            if (!targetRigidbody.useGravity)
            {
                targetRigidbody.useGravity = true;
            }

            // Make the target object visible
            if (!targetRenderer.enabled)
            {
                targetRenderer.enabled = true;
            }
        }
    }

    // Check if rotation has changed beyond a tolerance level
    private bool HasRotationChanged()
    {
        // Calculate the current rotation change compared to initial rotation
        Quaternion currentRotation = transform.rotation;
        float rotationChange = Quaternion.Angle(initialRotation, currentRotation);

        // Adjust this threshold as per your needs
        float rotationThreshold = 1.0f; // Example threshold angle change

        // Check if rotation change is beyond the threshold
        return rotationChange > rotationThreshold;
    }
}
