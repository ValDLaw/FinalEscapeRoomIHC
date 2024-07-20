using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class KeyScript : MonoBehaviour
{
    /// <summary>
    /// Key name
    /// </summary>
    [Tooltip("Key name")]
    [SerializeField]
    public string m_name;
    
    /// <summary>
    /// Hint text for key
    /// </summary>
    [Tooltip("Hint text")]
    [SerializeField]
    public string m_hint;

    [SerializeField]
    public HintManager m_hint_manager;

    [SerializeField]
    public Oculus.Interaction.Grabbable m_grabbable;

    private bool m_active;

    // Start is called before the first frame update
    void Start()
    {
        m_hint_manager.m_hints.Add((m_name, m_hint));
        m_active = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (m_active && m_grabbable.SelectingPointsCount > 0)
        {
            m_active = false;
            m_hint_manager.m_hints.RemoveAll(t => t.Item1.Equals(m_name));
        }
    }
}
