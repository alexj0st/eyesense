using UnityEngine;
using UnityEngine.UI;
using Tobii.Gaming;
using System.Runtime.InteropServices;

public class GazeMouseController : MonoBehaviour
{
    [DllImport("user32.dll")]
    private static extern bool SetCursorPos(int x, int y);
    [DllImport("user32.dll")]
    private static extern void mouse_event(uint dwFlags, uint dx, uint dy, uint dwData, uint dwExtraInfo);

    public Vector2 scale = new Vector2(1f, 1f);
    public float gazeClickTime = 2f;  // Zeit, die nötig ist, um einen Klick auszulösen
    private float gazeTimer = 0f;
    private bool isGazingAtObject = false;

    public Slider gazeProgressBar;

    // Liste der Zielbereiche (Rects)
    public Rect[] targetAreas;  // Array von Zielbereichen

    void Start()
    {
        if (gazeProgressBar == null)
        {
            Debug.LogError("Gaze Progress Bar is not assigned!");
        }
    }

    void Update()
    {
        GazePoint gazePoint = TobiiAPI.GetGazePoint();

        if (gazePoint.IsValid)
        {
            // 1. Gaze-Position abrufen
            Vector2 gazePosition = gazePoint.Screen;

            // 2. Bildschirmgröße
            float screenWidth = Screen.width;
            float screenHeight = Screen.height;

            // 3. Y-Koordinate anpassen (Unity-Koordinaten)
            gazePosition.y = screenHeight - gazePosition.y;

            // 4. Mausbewegung
            MoveMouseCursor((int)gazePosition.x, (int)gazePosition.y);

            // 5. Überprüfen, ob der Blick auf einem der Zielbereiche liegt
            if (IsLookingAtAnyArea(gazePosition))
            {
                if (!isGazingAtObject)
                {
                    isGazingAtObject = true;
                    gazeTimer = 0f;
                }

                gazeTimer += Time.deltaTime;

                // Fortschrittsanzeige aktualisieren
                UpdateProgressBar(gazeTimer / gazeClickTime);

                if (gazeTimer >= gazeClickTime)
                {
                    SimulateClick();
                }
            }
            else
            {
                isGazingAtObject = false;
                gazeTimer = 0f;
                UpdateProgressBar(0f);
            }
        }
    }

    // Überprüft, ob die Gaze-Position innerhalb eines der Zielbereiche liegt
    private bool IsLookingAtAnyArea(Vector2 gazePosition)
    {
        foreach (Rect area in targetAreas)
        {
            if (area.Contains(gazePosition))
            {
                return true;
            }
        }
        return false;
    }

    // Simuliere einen Klick
    private void SimulateClick()
    {
        uint MOUSEEVENTF_LEFTDOWN = 0x0002;
        uint MOUSEEVENTF_LEFTUP = 0x0004;
        mouse_event(MOUSEEVENTF_LEFTDOWN, 0, 0, 0, 0);
        mouse_event(MOUSEEVENTF_LEFTUP, 0, 0, 0, 0);
        Debug.Log("Linksklick ausgeführt!");
    }

    // Mausposition setzen
    private void MoveMouseCursor(int x, int y)
    {
        SetCursorPos(x, y);
    }

    // Fortschrittsanzeige aktualisieren
    private void UpdateProgressBar(float progress)
    {
        if (gazeProgressBar != null)
        {
            gazeProgressBar.value = Mathf.Clamp01(progress);
        }
    }

    // Zeichnet alle Zielbereiche (nur in der Szene sichtbar, für Debugging)
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        foreach (Rect area in targetAreas)
        {
            Gizmos.DrawWireCube(
                new Vector3(area.x + area.width / 2, area.y + area.height / 2, 0),
                new Vector3(area.width, area.height, 0)
            );
        }
    }
}
