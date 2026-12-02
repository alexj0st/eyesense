# EyeSense

**Computersteuerung per Blick für Menschen mit motorischen Einschränkungen**

Ein Tobii-Eyetracker bewegt den Mauszeiger, ein Klick entsteht durch längeres Fixieren eines Ziels. Über ein Tortenmenü am linken Bildschirmrand lassen sich weitere Aktionen auswählen, ebenfalls nur mit den Augen.

![EyeSense in Unity](docs/screenshot.png)

Studienprojekt im Modul Mensch-Computer-Interaktion, Hochschule Bremen, WiSe 2024/25.

## Funktionen

- **Blicksteuerung der Maus:** Die Blickposition des Eyetrackers wird in Bildschirmkoordinaten umgerechnet und setzt den Systemcursor.
- **Dwell-Click:** Bleibt der Blick eine einstellbare Zeit auf einem Zielbereich, wird ein Linksklick ausgelöst. Ein Fortschrittsbalken zeigt an, wie lange es noch dauert.
- **Tortenmenü:** Wer an den linken Rand schaut, öffnet ein Menü. Schaut man weg, wird es nach einer Verzögerung wieder ausgeblendet.
- **Randloses Fenster:** Die Anwendung läuft als Overlay ohne Fensterrahmen.

## Ergebnisse

Wir haben die Anwendung mit **9 Probanden** getestet. Sie war gut handhabbar und präzise genug für eine grundlegende Computerbedienung. Die größte Hürde in der Entwicklung war die Unterstützung von Tobii: Für Unity gab es kaum aktuelle SDKs und wenig Herstellersupport.

## Technik

- Unity 6 (6000.0.28f1), Universal Render Pipeline 2D
- C#, Windows-API (`user32.dll`) für Mauszeiger und Klicks
- Tobii Eye Tracker 4C mit Tobii Unity SDK for Desktop

## Projekt öffnen

1. Repository klonen und in Unity 6000.0.28f1 öffnen.
2. Das **Tobii Unity SDK for Desktop** importieren. Aus Lizenzgründen ist es nicht in diesem Repository enthalten.
3. `Assets/Scenes/SampleScene.unity` öffnen.

Hinweis: Einige Hintergrund- und Icon-Grafiken sind aus Lizenzgründen ebenfalls nicht enthalten. In der Szene erscheinen sie deshalb als fehlende Sprites.

## Eigene Skripte

| Datei | Aufgabe |
|---|---|
| `GazeMouseController.cs` | Cursorsteuerung per Blick, Dwell-Click und Fortschrittsanzeige |
| `PieMenuController.cs` | Tortenmenü am linken Rand ein- und ausblenden |
| `GazeVisualizer.cs` | Zeigt die aktuelle Blickposition in der Szene an |
| `WindowManager.cs` | Rahmenloses Anwendungsfenster |
| `EyeTrackerTest.cs` | Debug-Ausgabe der Blickdaten |

## Team

Viererteam: Jan M., Simon B., Sarah-Lena J. und Alexander Jost.

**Mein Part:**
- Softwareentwicklung in Unity zusammen mit Simon B.
- Verantwortlich für Dokumentation und Präsentation
- Beteiligt am gesamten Prozess, vom Papier-Prototyp bis zu den Nutzertests
