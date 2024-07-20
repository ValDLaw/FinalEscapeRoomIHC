using UnityEngine;

public class MicrophoneTest : MonoBehaviour
{
    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (Microphone.devices.Length > 0)
        {
            audioSource.clip = Microphone.Start(null, true, 10, 44100);
            audioSource.loop = true;
            while (!(Microphone.GetPosition(null) > 0)) { }
            audioSource.Play();
            Debug.Log("Microphone is working and capturing audio.");
        }
        else
        {
            Debug.LogWarning("No microphone detected.");
        }
    }
}
