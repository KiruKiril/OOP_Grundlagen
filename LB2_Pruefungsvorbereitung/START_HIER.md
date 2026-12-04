# LB2 — Prüfungsvorbereitung (Übergabe aus der G2/E1-Session)

Diese Datei ist der Einstieg für eine neue Claude-Session. Sie enthält alles,
was aus der vorherigen Session übernommen werden muss.

## 1. Die harten Fakten

| | |
|---|---|
| Termin | **10.12.2026** (Nachholtermin 14.01.2027) |
| Gewicht | **40% der Modulnote** |
| Form | praktischer Test, **ohne KI** |
| Stoff | Arbeitsblätter **G1, G2, E1, E2** |
| Umgebung | VM `smartlearn.exam`, **Visual Studio** (nicht Rider) |
| Hilfsmittel | selbst erstellte Zusammenfassung, **max. 1 A4 beidseitig**, plus die Modul-PDFs auf der VM |
| Internet | nur `nuget.org`, `learn.microsoft.com`, `deepl.com` |

Unterlagen in diesem Ordner: `Lernziele_LB2.pdf`, `Uebungstest.pdf`.

## 2. Was ausdrücklich NICHT geprüft wird

Steht so in `Lernziele_LB2.pdf`, Abschnitt 6. Nicht dafür lernen:

- Polymorphismus, `virtual` / `override` im Detail
- abstrakte Klassen, Interfaces, eigene generische Klassen
- Array, Stack, Queue — **`List<T>` dagegen ist Prüfungsstoff**
- byValue / byReference bei Parameterübergabe
- statische Methoden
- JSON-Serialisierung
- Dekompilierung und Obfuskation

Relevant, weil in G2 genau diese Challenge-Themen bearbeitet wurden: statische
Methoden und die Parameterübergabe. Beides bringt an LB2 keinen Punkt.

## 3. Der Übungstest: 55 Punkte, drei Aufgaben

**Aufgabe 1 — Datenklasse & Methoden (20 P).** Klasse `Geraet` mit
Eigenschaften, einem **validierenden Setter** (Baujahr nicht in der Zukunft,
`ArgumentOutOfRangeException`) und einer **berechneten Read-Only-Eigenschaft**
(`AlterJahre => DateTime.Now.Year - Baujahr`). Dazu `Lagerverwaltung` mit
interner `List<Geraet>` und vier Methoden: hinzufügen, suchen (gibt `null`
zurück), Durchschnittsalter, Anzahl pro Hersteller. Plus `Main()`, die alle vier
aufruft. → **Das ist G1 + G2 und deckt sich fast vollständig mit dem, was im
Repo schon gebaut wurde.**

**Aufgabe 2 — NuGet, Clean Code, Doku (15 P).** Gegebener Code mit kryptischen
Namen (`WZ`, `Kiste`, `b`, `a`, `p`, `add`, `zeig`) muss umbenannt werden
(PascalCase für Klassen/Methoden/Eigenschaften, camelCase für Parameter,
`_camelCase` für private Felder), XML-Kommentare an allen `public` Stellen, und
ein NuGet-Paket (z.B. `ConsoleTables`) für eine Tabellenausgabe einbinden.
→ **Das ist E1.**

**Aufgabe 3 — Kapselung & Vererbung (20 P).** Basisklasse `Mitarbeiter` ist
gegeben und darf nicht verändert werden, `Grundlohn` ist `protected`. Zwei
Subklassen `Innendienst` und `Aussendienst`, Werte über `base(...)`,
Zusatzdaten als **private Felder**, je eine eigene `BerechneMonatslohn()` —
ausdrücklich **ohne** `virtual`/`override`. Die Konsolenausgabe muss exakt
stimmen (4 von 20 Punkten hängen daran).
→ **Das ist E2.**

## 4. Die Lücke — das ist das Wichtigste

| Arbeitsblatt | Stand im Repo | Punkte im Übungstest |
|---|---|---|
| G1 | fertig, abgegeben, bewertet (4/5 auf K1) | in A1 enthalten |
| G2 | fertig, Abgabe-Zip liegt bereit | in A1 enthalten |
| E1 | **nur P1 geplant, nichts umgesetzt** | 15 |
| E2 | **existiert überhaupt nicht, Arbeitsblatt fehlt** | 20 |

**35 der 55 Punkte kommen aus Stoff, der noch nicht bearbeitet ist.** Das
Arbeitsblatt E2 liegt nicht im Repo und nicht in den Downloads — es muss von
Ilias geholt werden.

## 5. Vorschlag für die Reihenfolge

1. **Arbeitsblatt E2 beschaffen.** Ohne das fehlen 20 Punkte Grundlage.
2. **E2 praktisch durcharbeiten** — Vererbung, `base(...)`, `protected`,
   `sealed`. Aufgabe 3 des Übungstests ist dafür die perfekte Übung.
3. **E1 praktisch durchspielen**: fremdes Paket einbinden, eigene
   Klassenbibliothek, Projektreferenz, XML-Kommentare. Muss unter Zeitdruck
   sitzen, nicht nur verstanden sein.
4. **Übungstest unter echten Bedingungen lösen**: ohne KI, nur mit dem A4-Blatt,
   Zeit messen.
5. **Die A4-Zusammenfassung bauen.** Einziges eigenes Hilfsmittel, das in der
   Prüfung erlaubt ist. Sie muss selbst erstellt sein.
6. **Visual Studio üben.** Bisher wurde alles auf dem Mac in Rider gemacht, die
   Prüfung läuft auf einer Windows-VM mit Visual Studio. NuGet-Paket einbinden
   und Klassenbibliothek anlegen sind dort andere Klicks.

## 6. Arbeitsweise, die übernommen werden muss

- **Nur Gefordertes umsetzen.** Keine ungefragten Zusatzfunktionen, keine
  Zusatzdateien. Im Zweifel in einem Satz anbieten statt einbauen.
- **Fertige, geprüfte Arbeitsstände selbst committen und pushen**, ohne zu
  fragen. Commit-Nachrichten deutsch, knapp, sachlich.
- **Kurze Antworten.** Keine Textwände.
- **Seine Vorschläge hinterfragen**, nicht einfach zustimmen. Er sagt selbst,
  dass er unsicher ist, und will ein echtes Urteil.
- **Nicht in der Doku lügen.** Nichts hineinschreiben, was er nicht selbst
  vertreten kann. Nicht alles erwähnen ist seine Entscheidung, falsche Angaben
  nicht.
- **Konsolenausgaben müssen ihre Aussagen aus dem Objektzustand ableiten**,
  nie behaupten, was nicht geprüft wurde.
- Keine echten Kontonummern oder anderen echten Personendaten in Beispielcode.
- Die Arbeit läuft als **Partnerarbeit zu zweit**; die Planungsdokumente sind
  für beide, mit Namen vor den jeweiligen Antworten.

Ergänzend liegen im Projektgedächtnis die Einträge `lb2-pruefung`,
`planungsdokument-stil`, `nur-gefordertes-umsetzen` und
`commits-selbst-erstellen`.

## 7. Erster Schritt für die neue Session

Lies `Lernziele_LB2.pdf` und `Uebungstest.pdf` in diesem Ordner, prüfe mit
`git log` und dem Repo-Inhalt den tatsächlichen Stand von G1, G2 und E1, und
mache dann einen Vorschlag für die sechs Tage bis zum 10.12.2026. Erst danach
anfangen zu bauen.
