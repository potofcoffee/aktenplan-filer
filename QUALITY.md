# Qualitätsregeln

- Korrektheit vor Komfort: niemals automatisch ablegen, wenn das Ziel nicht eindeutig feststeht.
- Keine stille Überschreibung, kein automatisches Löschen und keine ungesicherten Fallback-Zuordnungen.
- Domänenlogik von Windows Forms und Registry trennen; Dateisystem und Interaktion abstrahieren.
- Tests mit isolierten temporären Verzeichnissen, kein Zugriff auf echte Benutzerakten in Tests.
- Nullable Reference Types, aktivierte Analyzers und Warnungen als Fehler im CI.
- Verständliche Fehler; keine personenbezogenen Daten oder Dateiinhalte in öffentliche Logs.
- Unicode-Dateinamen und korrektes Quoting für Argumente, Registry und SendTo.
- Minimale Abhängigkeiten; keine zusätzliche Laufzeitinstallation und keine Netzverbindung zur Laufzeit.
- Benutzerrechte statt Adminrechte; keine Umgehung von AppLocker oder WDAC.
- Deutsche Texte, Tastaturbedienbarkeit und sinnvolle Fokusreihenfolge.
- Reproduzierbare Builds, Tests und Veröffentlichungen auf Windows.
- GPL-3.0-only; Drittanbieter-Lizenzen prüfen.
- Dokumentation, Commit-Nachrichten und Release Notes auf Deutsch.

## Definition of Done

Quellcode kompiliert; automatisierte Tests bestehen; Windows-CI ist grün; `win-x64`-Artefakt wurde erzeugt; Fehlerszenarien und Dokumentation sind aktualisiert. Ein grüner CI-Build bestätigt nicht, dass die unsignierte EXE auf einem verwalteten Dienstrechner ausgeführt werden darf.
