# Implementierungsauftrag für Codex

## Rahmenbedingungen

Implementiere Aktenplan-Filer als `Ablegen.exe` für Windows 11. **Dokumentation, Nutzeroberfläche, Commit-Nachrichten und Releases auf Deutsch.** C#-Bezeichner dürfen idiomatisch englisch sein. GPL-3.0-only. Keine Telemetrie, keine Hintergrunddienste, keine Netzverbindung zur Laufzeit.

## Architektur

- Aktuelles .NET 10 LTS, C# mit Windows Forms
- `src/AktenplanFiler.Core`: Parsing, Resolver, Entscheidungen, Dateisystemabstraktion, ohne Windows-UI
- `src/AktenplanFiler.Windows`: Kommandozeile, Fenster, Dateibewegung, Windows-Integration
- `tests/AktenplanFiler.Tests`: xUnit oder vergleichbar, temporäre Dateibäume
- Self-contained, single-file `win-x64`; ohne Adminrechte und ohne .NET-Installation auf Zielgerät
- Konventionelle, kleine Commits; Tests vor jedem Commit; CI auf Push und Pull Requests

## Dateinamen

Erkenne ein Aktenzeichen ausschließlich am **Anfang** des Dateinamens, vor Unterstrich oder Leerzeichen. Hierarchische numerische Segmente und optionales numerisches Objektsuffix unterstützen: `15.37_Bericht.pdf`, `42.4-987_20261107 Bauschau.docx`, `42.4 Bauschau.docx`. Nicht aus Ziffern im restlichen Dateinamen erraten. Keine ungefragte Normalisierung führender Nullen.

## Aktenplan finden

Unter `%USERPROFILE%\ELKW` Aktenplan-Ordner finden, deren Namen auf `Aktenplan 2022` enden. Zunächst unmittelbare Unterordner; bei Bedarf begrenzt rekursiv, ohne Reparse Points blind zu folgen. Einen Plan automatisch auswählen, mehrere mit einem Dialog unterscheiden, keinen mit nachvollziehbarer Fehlermeldung. Mehrere Pläne niemals stillschweigend anhand einer früheren Auswahl zuordnen.

## Zielordner auflösen

Exakte Aktenzeichen am **Beginn des Ordnernamens** vergleichen. Nicht `42.4` mit `42.41` verwechseln. Pfade hierarchisch auflösen, ohne Ebenen fest zu verdrahten; fehlende Zwischenebenen und Suffixe zulassen, die auf einer übergeordneten Ebene erscheinen, z. B.:

```text
4 Geb. und Einr. der KB und KG/
  42-987 Ö Liebfrauenkirche/
    42.4-987 Instandhaltung, Betrieb/
```

Eine Datei mit `42.4-987` gehört **niemals** nach `42.4-854`. Sind mehrere exakte Ziele möglich, vollständige Pfade im Auswahlfenster zeigen. Kein Fallback in ähnlich benannte Ordner, wenn kein genaues Ziel existiert. Zielordner nicht automatisch erzeugen.

## Verschieben und Fehlerfälle

Existenz, Pfad, Dateityp und Ziel vorab validieren. Niemals still überschreiben oder löschen. Bei Kollision ist **Abbrechen** der Standard; alternative Aktion nur nach ausdrücklicher Entscheidung. Fehler für gesperrte Datei, Berechtigungen, Cloud-Platzhalter und bereits korrekt abgelegte Datei verständlich anzeigen. Volumenübergreifende Verschiebungen vorsichtig behandeln. Mehrfachauswahl Datei für Datei bearbeiten, ohne Dateien zu verlieren. Trockenlauf hat keinerlei Nebenwirkungen (auch keine Registry-Änderungen).

## Windows-Integration

Per-user Kontextmenü via `HKCU\Software\Classes\*\shell` (Windows 11 ggf. unter „Weitere Optionen anzeigen“). Alternative im Ordner `%APPDATA%\Microsoft\Windows\SendTo`. `--install` und `--uninstall` sollen ausschließlich eigene Einträge verändern. Keine Administratorrechte verlangen. Argumente und Pfade korrekt quotieren, auch bei Unicode/Leerzeichen. Ohne Dateiargumente Einrichtungsfenster; `--diagnostics`, `--dry-run` und `--version` unterstützen. Keine Umgehung organisatorischer Sicherheitspolitik.

## Mindesttests

- Parser: `42.4-987`, `42.4-854`, `15.37`, `42.4`, `42.41`, Unicode, führende Nullen, ungültige Präfixe
- Hierarchie: obiger Pfad, ohne Suffix, übersprungene Zwischenebenen, Suffix erst später, mehrere Ziele, falsches Suffix, Zahlen im Beschreibungsteil
- Aktenplan: 0, 1, mehrere Treffer
- Aktionen: fehlende/gesperrte Quelle, identisches Ziel, Kollision, Trockenlauf, Mehrfachauswahl
- Windows: Registry/SendTo isoliert testbar, ohne globale Änderungen

## Arbeitsreihenfolge

1. Solution/Projekte und echte Unit-Tests anlegen.
2. Parser, hierarchischen Resolver und Fixtures implementieren.
3. Diagnose, Trockenlauf und sichere Verschiebeoperation.
4. Windows Forms und Explorer-Einbindung.
5. CI unter Windows grün halten, Release-Artefakt prüfen.
6. README um echte Installations- und Bedienungsanleitung ergänzen.
7. Test der unsignierten EXE auf Zielrechner durchführen.

Siehe [QUALITY.md](QUALITY.md).
