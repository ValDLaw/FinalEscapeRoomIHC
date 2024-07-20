using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Oculus.Voice;

public class TestMicrophone : MonoBehaviour
{
    public AppVoiceExperience voiceExperience;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (OVRInput.GetUp(OVRInput.Button.One))
        {
            Debug.Log("funcionaaa");
            voiceExperience.Activate();
        }
    }
    public void voz_Reconocida()
    {
        Debug.Log("VOZ RECONOCIDA");
    }
    void dame_pista(string text)
    {
        Debug.Log(text);
    }
    public void on_request_Completed()
    {
        Debug.Log("on request completed");
    }
    public void stop_inactivity()
    {
        Debug.Log("stop inactivity");
    }
    public void on_full_Transciption()
    {
        Debug.Log("on fulls transcription");
    }
}