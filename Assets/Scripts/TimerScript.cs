using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TimerScript : MonoBehaviour
{

    public float timer = 0;
    public TextMeshProUGUI textoTimer;


    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        textoTimer.text = "" + timer.ToString("f1");
        PlayerPrefs.SetFloat("TimerValue", timer);
        PlayerPrefs.Save(); 
    }
}
