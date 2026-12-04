# LB2 — Test am 10.12.2026

Dieser Ordner ist der einzige Arbeitsbereich für den Test. Alles, was hier
nicht steht, gehört nicht dazu.

## 1. Umfang

Es geht ausschliesslich darum, den Test zu bestehen. Die Arbeitsblätter
G1, G2, E1 und E2 werden **nicht** abgegeben, nicht nachgebaut und nicht
nachgeholt — sie sind nur Stofflieferanten. Am Test wird nichts aus ihnen
eingereicht.

Grundlage sind genau zwei Dokumente in diesem Ordner:

- `Lernziele_LB2.pdf` — was geprüft wird und was ausdrücklich nicht
- `Uebungstest.pdf` — ein Test mit demselben Aufbau wie der echte, 55 Punkte

## 2. Harte Fakten

| | |
|---|---|
| Termin | **10.12.2026**, Nachholtermin 14.01.2027 |
| Gewicht | 40% der Modulnote |
| Form | praktischer Test, **ohne KI** |
| Umgebung | VM `smartlearn.exam`, **Visual Studio** (nicht Rider) |
| Hilfsmittel | eigene Zusammenfassung, max. 1 A4 beidseitig, plus die Modul-PDFs auf der VM |
| Internet | nur `nuget.org`, `learn.microsoft.com`, `deepl.com` |
| Abgabe | Projekte in den Ordner «Abgabe» auf dem VM-Desktop, dann in smartlearn hochladen |

## 3. Die drei Aufgaben des Übungstests

| | Thema | Punkte |
|---|---|---|
| Aufgabe 1 | Datenklasse `Geraet` + Verwaltungsklasse `Lagerverwaltung` mit `List<T>` | 20 |
| Aufgabe 2 | Clean-Code-Umbenennung, XML-Doku, NuGet-Paket für Tabellenausgabe | 15 |
| Aufgabe 3 | Vererbung: zwei Subklassen zu einer vorgegebenen Basisklasse | 20 |

## 4. Was ausdrücklich nicht geprüft wird

Steht so in `Lernziele_LB2.pdf`, Abschnitt 6. Nicht dafür lernen:

- Polymorphismus, `virtual` / `override` im Detail
- abstrakte Klassen, Interfaces, eigene generische Klassen
- Array, Stack, Queue — **`List<T>` dagegen ist Prüfungsstoff**
- Wert- vs. Referenztypen bei der Parameterübergabe (byValue / byReference)
- statische Methoden
- JSON-Serialisierung
- Dekompilierung und Obfuskation

## 5. Lernreihenfolge

Gearbeitet wird direkt am Übungstest. Die Theorie kommt jeweils zu der Aufgabe,
in der sie gebraucht wird — nicht vorher und nicht an erfundenen Beispielen.
Claude erklärt und prüft, Kiril schreibt den Code.

Reihenfolge nach Abhängigkeit, nicht nach Aufgabennummer:

1. **Aufgabe 1 Teil A** — Datenklasse `Geraet`: Klasse und Objekt,
   Eigenschaften, validierender Setter, berechnete Read-Only-Eigenschaft.
2. **Aufgabe 1 Teil B** — `Lagerverwaltung`: Methoden mit Parametern und
   Rückgabewert, `null` als Rückgabewert, `List<T>`, Kapselung.
3. **Aufgabe 3** — Vererbung: `:`-Syntax, `base(...)`, `protected`, `sealed`.
4. **Aufgabe 2** — Clean-Code-Umbenennung, XML-Doku, NuGet-Paket. Werkzeugarbeit,
   braucht am wenigsten OOP-Verständnis, kommt deshalb zuletzt.
5. **Lernziel-Lücken** — eigene Klassenbibliothek mit Projektreferenz und die
   Begriffsfragen. Stehen im Lernzielkatalog, kommen im Übungstest nicht vor.
6. **Trockenlauf** — der ganze Übungstest in einem Zug, ohne KI, nur mit dem
   A4-Blatt, Zeit gemessen. Danach die Lücken nacharbeiten.
7. **A4-Zusammenfassung** — muss selbst erstellt sein, also schreibt Kiril sie.
   Claude prüft am Ende nur gegen die Lernziele, was fehlt.

Jede Aufgabe bekommt ein eigenes Konsolenprojekt in der Solution
`LB2_Test.sln`. Die Projekte starten leer: keine Skeletons, keine
TODO-Kommentare, keine erklärenden Kommentare. Die Aufgabenstellung läuft über
den Chat, nicht über den Code.

## 6. Tagesaufteilung

Sechs Tage, 04.12. bis 09.12. Sie steht und fällt mit der Zeit pro Tag.

| Tag | Dran |
|---|---|
| Fr 04.12. | Aufgabe 1, Teil A und B |
| Sa 05.12. | Aufgabe 3 |
| So 06.12. | Aufgabe 2 |
| Mo 07.12. | Lernziel-Lücken |
| Di 08.12. | Trockenlauf |
| Mi 09.12. | A4-Blatt und Nacharbeiten |

## 7. Offene Risiken

- **Visual Studio.** Geübt wird auf dem Mac mit der `dotnet`-CLI, geprüft wird
  auf Windows in Visual Studio. NuGet einbinden und eine Klassenbibliothek
  anlegen sind dort andere Klicks.
- **Lernziele ohne Übungsaufgabe.** Eigene Klassenbibliothek mit
  Projektreferenz, `sealed` und die Begriffsfragen kommen im Übungstest nicht
  vor, stehen aber im Lernzielkatalog. Schritt 7 und 8 decken sie mit ab.

## 8. Arbeitsweise

- Kiril codet selbst. Claude baut nur Struktur und Skeletons, erklärt und
  prüft — keine fertigen Lösungen.
- Nur Gefordertes umsetzen, keine Zusatzdateien.
- Kurze Antworten, keine Textwände.
- Vorschläge hinterfragen statt zustimmen.
