using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CheckCode : MonoBehaviour
{
    public Text m_user_code;
    public ChangeScene m_change_scene;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Check()
    {
        if (m_user_code.text == "123")
        {
            Debug.Log("Code matched");
            m_change_scene.LoadScene("Finale");
        }
        else
        {
            Debug.Log("Code NOT matched");
        }
    }
}
