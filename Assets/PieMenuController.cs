using UnityEngine;
using UnityEngine.UI;
using Tobii.Gaming;

public class PieMenuController : MonoBehaviour
{
    public RectTransform pieMenu;  // Referenz zum Pie-Menü
    public Vector2 gazeArea = new Vector2(200f, 1080f);  // Bereich zum Aktivieren (linke Seite)
    public float gazeActivationTime = 1.5f;  // Zeit, die der Blick benötigt, um das Menü zu aktivieren
    public float hideDelay = 10f;  // Zeit, bis das Menü ausgeblendet wird, wenn der Blick weg ist

    private float gazeTimer = 0f;
    private bool menuActive = false;

    void Start()
    {
        // Menü standardmäßig ausblenden
        pieMenu.gameObject.SetActive(false);
    }

    void Update()
    {
        GazePoint gazePoint = TobiiAPI.GetGazePoint();

        if (gazePoint.IsValid)
        {
            Vector2 gazePosition = gazePoint.Screen;
            gazePosition.y = Screen.height - gazePosition.y;  // Y-Achse umkehren

            // Überprüfen, ob der Blick im linken Bereich liegt
            if (IsGazeInLeftArea(gazePosition))
            {
                gazeTimer += Time.deltaTime;

                if (gazeTimer >= gazeActivationTime && !menuActive)
                {
                    ActivateMenu();
                }
            }
            else
            {
                gazeTimer = 0f;

                // Menü einziehen, wenn der Nutzer wegguckt
                if (menuActive)
                {
                    Invoke("HideMenu", hideDelay);
                }
            }
        }
    }

    private bool IsGazeInLeftArea(Vector2 gazePosition)
    {
        // Prüfen, ob der Blick innerhalb des linken Bereichs liegt
        return gazePosition.x <= gazeArea.x;
    }

    private void ActivateMenu()
    {
        menuActive = true;
        pieMenu.gameObject.SetActive(true);  // Menü anzeigen
        CancelInvoke("HideMenu");  // Automatisches Ausblenden stoppen
    }

    private void HideMenu()
    {
        menuActive = false;
        pieMenu.gameObject.SetActive(false);  // Menü ausblenden
    }
}
