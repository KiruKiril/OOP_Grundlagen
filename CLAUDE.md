# Arbeitsweise in diesem Repository

Diese Datei wird in jeder Claude-Code-Sitzung automatisch mitgelesen. Sie hält fest, was
Kiril sonst jedes Mal neu sagen müsste. Stand: 16.12.2026, nach vier bewerteten Abgaben
(G1, G2, E1, E2).

## Kontext

Modul OOP, gibb HF I&T, Herbst 2026. Partnerarbeit Kiril Rothacher und Luca Glogger.
Jedes Thema besteht aus einem Arbeitsblatt (PDF), einer Projektmappe in C# und dem
Themen-Planungsdokument mit den Teilen P1 (vor dem Start), P2 (Arbeitsprotokoll) und
P3 (Abschluss). Bewertet wird nur das Planungsdokument, in drei Kriterien zu je 0-5
Punkten: K1 auf P1, K2 auf P2, K3 auf P3.

## Grundregeln

- **Nur Gefordertes umsetzen.** Keine ungefragten Zusatzfunktionen, keine Zusatzdateien.
  Im Zweifel anbieten statt einbauen. Was das Arbeitsblatt nicht verlangt, kommt nur
  hinein, wenn es eine Forderung belegt oder Kiril es bestellt.
- **Nicht lügen, nur nicht alles erwähnen.** In die Dokumentation kommt nichts, was Kiril
  und Luca nicht vertreten können. Keine erfundenen Daten, keine behaupteten Messwerte,
  keine Arbeitsschritte, die so nicht stattgefunden haben.
- **Messen statt behaupten.** Jede Aussage über Compiler, Laufzeit oder Werkzeug wird
  vorher ausprobiert und im Wortlaut übernommen, den das Werkzeug ausgibt - auch die
  Sprache der Meldung. Das gilt für Code-Kommentare und für die Dokumentation.
- **Konsolenausgabe fragt das Objekt.** Keine fest eingetippten Behauptungen in
  `Console.WriteLine`. Werte und Belege kommen aus dem Objekt oder aus dem Typsystem
  (`BaseType`, `DeclaringType`, `IsVirtual`, `IsSealed`, `EntryPoint`).
- **Commits selbst schreiben und pushen**, ohne Rückfrage, sobald ein Stand fertig und
  geprüft ist. Commit-Nachrichten auf Deutsch, ohne Umlaute im Betreff.
- **Kurze Texte in der Antwort.** Kein Wiederholen dessen, was schon dasteht.
- **Kiril widersprechen, wenn er falsch liegt.** Er fragt oft nach, weil er unsicher ist,
  nicht weil er eine Bestätigung will. Ein echtes Urteil ist mehr wert als Zustimmung.
- **Keine echten Personendaten.** Keine realen IBAN, Kontonummern oder Adressen in
  Beispielcode; stattdessen `CH00 0000 0000 0000 1234`. Kirils Arbeitgeber wird nie
  genannt, es heisst `Bankumfeld`.
- **Vor jedem Schreiben in eine .docx prüfen, ob Word sie offen hat** (`~$`-Sperrdatei im
  selben Ordner). Ist sie da: nicht schreiben, sondern Kiril bitten, Word zu schliessen.
  Word überschreibt sonst beim Speichern alles.
- **G1 ist der Stil-Referenzpunkt.** `G1_Klassen_und_Eigenschaften/` bleibt unangetastet;
  seine Schreibweise gilt für alle weiteren Themen. Python-docx-Edits übernehmen die
  bestehende Run-Struktur, statt Absätze neu aufzubauen.

## Ablauf je Abgabe

### 1. Vor dem Start

1. Arbeitsblatt-PDF in den Themenordner legen, vollständig lesen, die Kopfdaten
   (Voraussetzungen, Schwierigkeit, Zeitaufwand) daraus übernehmen - nicht schätzen.
2. **Die Bewertungen aller bisherigen Abgaben lesen** (`Bewertung_Dozent*.docx`) und jeden
   Abzug **und jedes Lob** gegen das neue Thema halten. Lob zählt doppelt: Was bisher
   Punkte gebracht hat und diesmal fehlen würde, ist genauso ein Mangel wie ein Abzug.
3. P1 vollständig ausfüllen, **bevor** eine Zeile Code entsteht. P1 wird in der Fassung
   bewertet, die vor Arbeitsbeginn abgegeben wird - Nachreichen bringt nichts.
4. Erste Protokollzeile in P2 anlegen: «Rückmeldung erhalten und auf dieses Thema
   angewendet», mit den konkreten Punkten. Diese Zeile wurde in G2 und E1 ausdrücklich
   gelobt und fehlte in E2 zuerst.
5. Kiril die Stellen zur Bestätigung vorlegen, die nur er und Luca wissen können:
   Lucas Vorwissen und die beiden Vermutungen in P1.4.

### 2. Während der Arbeit

- **Vor der ersten Datei zu einer Aufgabe deren Aufgabentext lesen.** Den Satz aus dem
  Arbeitsblatt des **aktuellen** Themas wörtlich danebenlegen und festhalten, was am Ende
  dastehen muss: Tabelle, Code, Erklärung, Datei. Kein Muster aus dem vorigen Thema
  übernehmen - in E2 war das Ergebnis Code, in S1 ist es bei Aufgabe 1 eine ausgefüllte
  Tabelle. Ein Hilfsmittel, das läuft, ist kein Ergebnis. Genau so ist es in S1 Aufgabe 1
  passiert: zuerst entstand ein Messskript, das geforderte Raster fehlte.
- Jeden KI-Einsatz **sofort** in P2 eintragen: welcher Prompt, was er gebracht hat, was
  falsch war. Nicht erst in P3 - genau das hat in E1 bei K2 einen Punkt gekostet.
- Jede Protokollzeile hat Datum, was gemacht wurde, Erkenntnis oder Hürde, nächster
  Schritt. Keine Zeile ohne Ergebnis.
- Entscheidungen begründen, auch Entscheidungen gegen etwas (`nicht virtual`, `sealed`,
  `private` statt `protected`). Eine begründete Nicht-Entscheidung zählt als Verständnis.

### 3. Vor der Abgabe - beide Kontrollen durchführen

**Kontrolle 1: Aufgabenstellung Satz für Satz.** Jede Aufgabe aus dem Arbeitsblatt Wort
für Wort gegen den Code halten, einzelne Teilforderungen einzeln abhaken. In E2 war
«erzeuge je zwei Instanzen» nicht erfüllt und «erkläre in zwei bis drei Sätzen» stand nur
im Protokoll - beides fiel weder beim Programmieren noch beim Testen auf, weil das
Programm lief. Lauffähig heisst nicht erfüllt. Dabei auch unterscheiden, was Pflicht,
was Vertiefung und was Challenge ist.

**Kontrolle 2: Rückmeldungen aller bisherigen Abgaben.** Jeden Abzug und jedes Lob aus
jeder Bewertung gegen die neue Dokumentation prüfen: erfüllt, fehlt, oder gegenüber
früher weggelassen.

Beide Kontrollen kommen als eigene Protokollzeilen nach P2, mit dem, was sie gefunden
haben. Ein Gegencheck ohne Fund belegt nichts.

**Technische Prüfung:**

```
dotnet build <Thema>.sln -c Release --no-incremental     # 0 Warnungen erwartet
printf '1\n2\n...\n0\n' | dotnet run --project <Projekt> -c Release --no-build
```

Das Menü liest interaktiv, darum die Eingaben per `printf` einspeisen, sonst hängt der
Lauf. Jeden Menüpunkt einzeln ansehen, nicht nur den Exit-Code.

### 4. Abgabe-ZIP

```
git archive HEAD <Themenordner> | tar -x -C <leeres Verzeichnis>
```

So kommen weder `bin`, `obj`, `.idea` noch `.DS_Store` mit. Danach das Arbeitsblatt-PDF
und die Bewertungsdateien entfernen, den Inhalt in einen Ordner `<Thema>_Luca_Kiril`
legen, **aus dem entpackten Stand neu bauen und laufen lassen**, erst dann zippen nach
`Abgaben/<Thema>_Luca_Kiril.zip`. Das ZIP wird mitcommittet.

### 5. Nach der Bewertung

Die zurückgegebene Datei als `<Themenordner>/Bewertung_Dozent_Abgabe.docx` ablegen und
committen. Sie ist die Grundlage für Kontrolle 2 des nächsten Themas.

## Was Punkte bringt

Abgeleitet aus den Begründungen zu G1 (4/4/4), G2 (4/5/5), E1 (4/4/5) und E2 (5/5/5).

**K1 - P1**

- Vorwissen je Person getrennt, ehrlich, und mit früheren Themen verknüpft
  («`this(...)` aus G2 als Vorbild für `base(...)`»).
- Drei überprüfbare «Ich kann»-Ziele, eingeteilt in Muss und Kann.
- Erfolgskriterien, die aufs Erklären **ohne Vorlage** zielen und eine echte Messung
  verlangen (die tatsächliche Compilermeldung, die entstandene Datei).
- Eine eigene Frage mit **zwei gegensätzlichen Vermutungen**, eine je Person, am besten
  über das Arbeitsblatt hinaus.
- Der Test dieser Vermutung als **fest eingeplanter Schritt**, nie «falls Zeit bleibt».
- KI-Einsatz mit mehreren konkreten Prompts **und** einem Prüfweg. Ein Start-Prompt, der
  nur um eine Erklärung bittet, hat in G2 und E1 je einen Punkt gekostet.
- Rollenaufteilung im Vorgehen, wer tippt und wer erklärt.

**K2 - P2**

- Datierte Einträge, jeder mit Ergebnis und nächstem Schritt.
- Der KI-Einsatz steht im Protokoll selbst, samt dem, was die KI falsch hatte.
- Sichtbar angepasstes Vorgehen mit Begründung, auch Umwege und verworfene Werkzeuge.
- Nachgemessene Belege statt Vermutungen.

**K3 - P3**

- Jeder Beleg trifft den **Wortlaut** des Lernziels, nicht nur ungefähr das Thema. Das
  war der Abzug in G1.
- Belege nennen Datei und Menüpunkt, und die Ausgabe fragt das Typsystem.
- Reflexion mit einem übertragbaren Satz, nicht mit einer Zusammenfassung
  («Jedes public ist ein Versprechen»).
- KI-Reflexion mit konkreten Fehlleitungen **und** der Gegenmassnahme.
- Selbsteinschätzung je Person, und sie muss zu P1.1 passen. In G1 stand «kaum
  Vorwissen» neben einer 4 - das wurde bemerkt.

## Offene Punkte

- S1 ist am 21.12.2026 abgegeben (Teams-Chat mit Luca und Reto, `S1_Luca_Kiril.zip`).
  Die Bewertung steht noch aus; sobald sie da ist, als
  `S1_Sprachvergleich/Bewertung_Dozent_Abgabe.docx` ablegen - sie ist die Grundlage für
  Kontrolle 2 von S2.
- S2 ist das nächste Thema, P1 ist vollständig, die Arbeit noch nicht begonnen. S2
  verweist auf «deine S1-Sprache», also auf Python.
- `LB2_Test/` gehört einer anderen Sitzung und wird hier nicht angefasst.
