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

Aufgebaut von null, jeder Schritt braucht nur die vorherigen. Nicht nach
Aufgabennummer, sondern nach Abhängigkeit. In jedem Schritt baue ich ein
Skeleton mit TODO-Kommentaren, Kiril schreibt den Code selbst, danach wird
kompiliert und geprüft.

1. **Fundament** — Klasse vs. Objekt, Feld vs. Eigenschaft, `public` /
   `private` / `protected`, Namenskonventionen (PascalCase, camelCase,
   `_camelCase`). Dazu einmal ein Konsolenprojekt von Hand anlegen und starten.
2. **Eigenschaften** — Auto-Property, Read-Only, berechnete Eigenschaft mit
   `=>`, validierender Setter mit `ArgumentOutOfRangeException`.
   Das ist Aufgabe 1 Teil A.
3. **Konstruktoren** — Zweck, Überladung, Objekt-Initializer `{ }`.
4. **Methoden & Kapselung** — Zugriffstyp, Rückgabetyp, Parameter, `return`,
   `null` als Rückgabewert; privates Feld hinter kontrollierter Schnittstelle.
5. **`List<T>`** — Objekte sammeln, durchsuchen, zählen, Durchschnitt bilden.
   Das ist Aufgabe 1 Teil B.
6. **Aufgabe 1 lösen** (20 P) — allein, ohne Vorlage.
7. **Vererbung** — `:`-Syntax, `base(...)`, `protected` im Vererbungskontext,
   `sealed`, Begriffe Basisklasse / Subklasse / Generalisierung /
   Spezialisierung. Danach **Aufgabe 3 lösen** (20 P).
8. **Werkzeuge** — NuGet-Paket einbinden, XML-Kommentare so schreiben, dass
   IntelliSense anspringt, eigene Klassenbibliothek + Projektreferenz.
   Danach **Aufgabe 2 lösen** (15 P).
9. **Trockenlauf** — der ganze Übungstest in einem Zug, ohne KI, nur mit dem
   A4-Blatt, Zeit gemessen. Danach die Lücken nacharbeiten.
10. **A4-Zusammenfassung** — muss selbst erstellt sein, also schreibt Kiril
    sie. Claude prüft am Ende nur gegen die Lernziele, was fehlt.

Geübt wird in der Solution `LB2_Test.sln`. Die Schritte 1 bis 5 laufen im
Projekt `Grundlagen/` an einer eigenen kleinen Klasse — absichtlich nicht an
`Geraet`, damit Aufgabe 1 in Schritt 6 ein echter Selbsttest bleibt. Die drei
Übungstest-Aufgaben bekommen danach je ein eigenes Projekt in derselben
Solution.

## 6. Tagesaufteilung

Sechs Tage, 04.12. bis 09.12. Sie steht und fällt mit der Zeit pro Tag.

| Tag | Schritte |
|---|---|
| Fr 04.12. | 1–3 |
| Sa 05.12. | 4–5 |
| So 06.12. | 6 (Aufgabe 1) |
| Mo 07.12. | 7 (Vererbung + Aufgabe 3) |
| Di 08.12. | 8 (Werkzeuge + Aufgabe 2) |
| Mi 09.12. | 9–10 (Trockenlauf, A4-Blatt) |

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
