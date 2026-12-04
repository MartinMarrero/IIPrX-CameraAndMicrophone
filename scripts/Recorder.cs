
using UnityEngine;

public class Recorder : MonoBehaviour
{
    private AudioSource audioSource;
    private AudioClip recordedClip;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        recordedClip = Microphone.Start("", true, 10, 44100);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            audioSource.clip = recordedClip;
            audioSource.Play();
        }

        if (Input.GetKeyDown(KeyCode.C))
        {
            Microphone.End("");
        }
    }
}
