
using UnityEngine;

public class TV : MonoBehaviour
{
    private Material tvMaterial;
    private WebCamTexture webcamTexture;
    private string savePath;

    int captureCounter = 1;

    void Start()
    {
        tvMaterial = GetComponent<Renderer>().material;

        webcamTexture = new WebCamTexture();

        savePath = Application.persistentDataPath + "/";

        WebCamDevice[] devices = WebCamTexture.devices;

        foreach (WebCamDevice device in devices)
        {
            Debug.Log("Camara encontrada: " + device.name);
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.S))
        {
            tvMaterial.mainTexture = webcamTexture;
            webcamTexture.Play();
        }

        if (Input.GetKeyDown(KeyCode.P))
        {
            webcamTexture.Stop();
        }

        if (Input.GetKeyDown(KeyCode.X))
        {
            if (webcamTexture.isPlaying &&
                webcamTexture.didUpdateThisFrame)
            {
                Texture2D snapshot = new Texture2D(
                    webcamTexture.width,
                    webcamTexture.height
                );

                snapshot.SetPixels(webcamTexture.GetPixels());
                snapshot.Apply();

                System.IO.File.WriteAllBytes(
                    savePath + captureCounter.ToString() + ".png",
                    snapshot.EncodeToPNG()
                );

                captureCounter++;

                Destroy(snapshot);

                Debug.Log("Fotografia guardada: " + savePath);
            }
        }
    }
}
