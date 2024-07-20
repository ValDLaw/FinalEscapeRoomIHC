using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class HintManager : MonoBehaviour
{
    /// <summary>
    /// The text to change for the hint.
    /// </summary>
    [Tooltip("Text object to change.")]
    [SerializeField]
    public TextMeshProUGUI m_hint_text;

    public List<(string, string)> m_hints;

    public HintManager()
    {
        m_hints = new List<(string, string)> ();
        m_hints.Add(("no-hint", "No hint to give"));
    }

    // Start is called before the first frame update
    void Start()
    {
        InvokeRepeating("SetRandomHint", 0.0f, 0.8f);
    }
    void SetRandomHint()
    {
        System.Random random = new System.Random();

        int randomIndex = random.Next(0, m_hints.Count);
        (string, string) hint_id_text = m_hints[randomIndex];
        m_hint_text.GetTextInfo(hint_id_text.Item2);
    }

    void Update()
    {
    }
}
