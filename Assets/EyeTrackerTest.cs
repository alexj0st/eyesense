using Tobii.Gaming;
using UnityEngine;

public class EyeTrackerTest : MonoBehaviour
{
    void Update()
    {
        // Holt die Position des Blickpunkts
        var gazePoint = TobiiAPI.GetGazePoint();
        if (gazePoint.IsValid)
        {
            Debug.Log("Gaze Point: " + gazePoint);
        }
    }
}
