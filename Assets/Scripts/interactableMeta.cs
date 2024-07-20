using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class interactableMeta : MonoBehaviour
{
    // Start is called before the first frame update
    private enum TransformMode
    {
        None,
        Translate,
        Rotate,
        Scale
    }

    private TransformMode currentMode = TransformMode.None;

    private Vector3 initialControllerPosition;
    private Vector3 initialObjectPosition;
    private Quaternion initialObjectRotation;
    private Vector3 initialObjectScale;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (OVRInput.GetDown(OVRInput.Button.PrimaryHandTrigger, OVRInput.Controller.All))
        {
            RaycastHit hit;
            Ray ray = new Ray(transform.position, transform.forward);

            if (Physics.Raycast(ray, out hit))
            {
                if (hit.collider.gameObject == gameObject)
                {
                    // Determinar el modo de transformación basado en el botón presionado
                    if (OVRInput.Get(OVRInput.Button.One, OVRInput.Controller.All)) // Botón A para mover
                    {
                        currentMode = TransformMode.Translate;
                    }
                    else if (OVRInput.Get(OVRInput.Button.Two, OVRInput.Controller.All)) // Botón B para rotar
                    {
                        currentMode = TransformMode.Rotate;
                    }
                    else if (OVRInput.Get(OVRInput.Button.Three, OVRInput.Controller.All)) // Botón X para escalar
                    {
                        currentMode = TransformMode.Scale;
                    }

                    // Guardar la posición y rotación iniciales del objeto y del controlador
                    initialControllerPosition = OVRInput.GetLocalControllerPosition(OVRInput.Controller.All);
                    initialObjectPosition = transform.position;
                    initialObjectRotation = transform.rotation;
                    initialObjectScale = transform.localScale;
                }
            }
        }

        // Aplicar la transformación mientras se mantiene presionado el gatillo
        if (OVRInput.Get(OVRInput.Button.PrimaryHandTrigger, OVRInput.Controller.All))
        {
            Vector3 currentControllerPosition = OVRInput.GetLocalControllerPosition(OVRInput.Controller.All);
            Vector3 controllerMovement = currentControllerPosition - initialControllerPosition;

            switch (currentMode)
            {
                case TransformMode.Translate:
                    transform.position = initialObjectPosition + controllerMovement;
                    break;

                case TransformMode.Rotate:
                    Quaternion deltaRotation = Quaternion.Euler(controllerMovement * 50f);
                    transform.rotation = deltaRotation * initialObjectRotation;
                    break;

                case TransformMode.Scale:
                    float scaleFactor = 1 + controllerMovement.y * 0.1f; // Ajusta la sensibilidad según sea necesario
                    transform.localScale = initialObjectScale * scaleFactor;
                    break;
            }
        }

        // Finalizar la transformación al soltar el gatillo
        if (OVRInput.GetUp(OVRInput.Button.PrimaryHandTrigger, OVRInput.Controller.All))
        {
            currentMode = TransformMode.None;
        }

    }
}
