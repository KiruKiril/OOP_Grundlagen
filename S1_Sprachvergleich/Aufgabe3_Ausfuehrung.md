# Aufgabe 3 – Wie Python-Code zur Ausführung kommt

Gemessen mit CPython 3.15.3.

## Der Weg

Quelltext (`.py`) → **Compiler** (steckt in CPython selbst) → **Bytecode** →
**Interpreterschleife**, die diesen Bytecode Befehl für Befehl abarbeitet.

Python hat also sehr wohl einen Übersetzungsschritt. Er fällt nur nicht auf, weil ihn
niemand von Hand startet: er läuft bei jedem Lauf automatisch ab, bevor die erste Zeile
tut, was sie soll. Die Darstellung im Arbeitsblatt – «der Quellcode wird zur Laufzeit
Zeile für Zeile von einem Interpreter ausgeführt» – trifft es darum nicht ganz.
Übersetzt wird die ganze Datei auf einmal; Zeile für Zeile abgearbeitet wird erst das
Ergebnis dieser Übersetzung.

### Beleg 1 – den Bytecode sichtbar machen

```
python3 -c "import dis
def addieren(a, b): return a + b
dis.dis(addieren)"
```

```
RESUME                   0
LOAD_FAST_BORROW_LOAD_FAST_BORROW 1 (a, b)
BINARY_OP                0 (+)
RETURN_VALUE
```

Das ist kein Python mehr, sondern die Befehlsliste für die Interpreterschleife.

### Beleg 2 – der Bytecode liegt auf der Platte

Nach einem Lauf von `start.py`, das ein Modul `konto.py` importiert:

```
__pycache__/konto.cpython-315.pyc
```

Zwei Dinge daran sind aufschlussreich. Der Dateiname trägt die Versionsnummer `315`,
und die Datei entsteht **nur für das importierte Modul**, nicht für das Startskript
selbst – dessen Bytecode wird jedes Mal neu erzeugt und bloss im Speicher gehalten.

### Beleg 3 – der Übersetzungsschritt läuft vor der ersten Zeile

Eine Datei, die zuerst etwas ausgibt und danach einen Syntaxfehler enthält, gibt
**nichts** aus:

```
  File "syntax.py", line 2
    def kaputt(
              ^
SyntaxError: '(' was never closed
```

Dieselbe Datei mit einem unbekannten Namen statt des Syntaxfehlers gibt die erste Zeile
sehr wohl aus und bricht erst an der zweiten ab:

```
Diese Zeile steht vor dem Fehler
Traceback (most recent call last):
  File "laufzeit.py", line 2, in <module>
    print(gibtsNicht)
NameError: name 'gibtsNicht' is not defined
```

Damit ist die Grenze gemessen: Was die Struktur des Codes betrifft, prüft der Compiler
vorab. Alles, was mit Namen und Typen zu tun hat, entscheidet sich erst, wenn die
Stelle tatsächlich an die Reihe kommt.

### Gibt es einen JIT?

In diesem Build nicht. `sys._jit` existiert in 3.15.3, aber `sys._jit.is_available()`
liefert `False` – CPython kann mit JIT gebaut werden, dieses Homebrew-Python ist es
nicht. Das ist der Unterschied zu C#: dort ist die Just-in-Time-Übersetzung der
Normalfall, nicht eine Bauoption.

## Praktische Konsequenzen

**Geschwindigkeit.** Dieselbe Summe, einmal als Schleife im Python-Bytecode und einmal
als eingebaute Funktion:

```
python3 -m timeit -s "d=range(1000000)" "s=0
for x in d: s+=x"     ->  17.4 ms
python3 -m timeit -s "d=range(1000000)" "sum(d)"   ->   4.09 ms
```

Viermal schneller, bei derselben Arbeit. Der Unterschied ist die Interpreterschleife:
`sum` läuft fertig übersetzt durch, die Schleife wird Befehl für Befehl abgearbeitet.
Fürs Arbeiten heisst das: Rechenschleifen nicht selbst schreiben, sondern die
eingebauten Funktionen und Bibliotheken rechnen lassen.

**Fehlererkennung.** Tippfehler in der Struktur fallen sofort auf, Tippfehler in Namen
erst beim Durchlaufen. Ein Zweig, der nie ausgeführt wird, kann jahrelang einen
`NameError` enthalten, ohne dass es jemand merkt. In C# hätte der Compiler das vorab
gemeldet. Das ist derselbe Unterschied, der uns in Aufgabe 2 aufgefallen ist: Die
Python-Fassung des Bankkontos braucht keine Typangaben – dafür prüft auch niemand, ob
`einzahlen("500")` sinnvoll ist, bevor es jemand aufruft.

**Verteilung.** Es entsteht keine ausführbare Datei. Auf der Zielmaschine muss ein
Interpreter stehen, und zwar ein passender: der Cache heisst `cpython-315`, eine
andere Version kann damit nichts anfangen. C# liefert Zwischencode plus eine
Laufzeitumgebung aus und kann zusätzlich alles in eine einzige Datei packen.

## Im Raster

Das Vergleichsraster im Arbeitsblatt führt die Zeile «Ausführung». Für Python steht
dort «interpretiert». Nach dem Gemessenen würden wir genauer schreiben:

| | Quelle | Zwischenschritt | Ausführung |
|---|---|---|---|
| C# | `.cs` | IL, beim Bauen erzeugt und als Datei abgelegt | JIT übersetzt zur Laufzeit in Maschinencode |
| Python | `.py` | Bytecode, bei jedem Lauf erzeugt, für Module zwischengespeichert | Interpreterschleife arbeitet den Bytecode ab |

Der Unterschied ist also nicht «übersetzt gegen nicht übersetzt», sondern **wann**
übersetzt wird und **wie weit**: C# bis zum Maschinencode, Python bis zum Bytecode.
