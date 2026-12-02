using Tobii.Gaming;
using UnityEngine;

public class GazeVisualizer : MonoBehaviour
{
    public Camera mainCamera;  // Die Kamera, die in der Szene verwendet wird

    void Start()
    {
        // Falls die Kamera nicht zugewiesen ist, die Hauptkamera verwenden
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }
    }

    void Update()
    {
        // Holen der Blickkoordinaten des Nutzers
        var gazePoint = TobiiAPI.GetGazePoint();

        // Falls der Blickpunkt auf dem Bildschirm ist
        if (gazePoint.IsValid)
        {
            // Umwandeln der Bildschirmkoordinaten direkt in Unity-Koordinaten für 2D
            Vector3 gazeScreenPosition = new Vector3(gazePoint.Screen.x, gazePoint.Screen.y, 0);

            // Mauszeiger-Position setzen (hier könnte auch ein UI-Element verwendet werden)
            transform.position = mainCamera.ScreenToWorldPoint(gazeScreenPosition);
        }
    }
}
