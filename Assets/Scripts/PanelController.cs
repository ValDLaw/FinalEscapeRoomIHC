using UnityEngine;
using UnityEngine.UI;

public class PanelController : MonoBehaviour
{
    public GameObject panel;

    void Start()
    {
        // Asegúrate de que el panel esté inicialmente desactivado
        panel.SetActive(false);
    }

    public void TogglePanel()
    {
        // Alterna el estado del panel
        panel.SetActive(!panel.activeSelf);
    }
}
