# Aufgabe 3 – Wie Python-Code zur Ausführung kommt

Gemessen mit CPython 3.15.3.

## Die Antwort

Quelltext (`.py`) → **Compiler**, der in CPython selbst steckt → **Bytecode** →
**Interpreterschleife**, die den Bytecode abarbeitet.

Python wird also übersetzt, nur nicht bis zum Maschinencode und nicht von Hand: der
Schritt läuft bei jedem Lauf automatisch ab. Einen JIT gibt es optional – `sys._jit`
ist in 3.15.3 vorhanden, in diesem Build aber nicht verfügbar. In C# ist der JIT der
Normalfall.

## Belege

**Der Bytecode lässt sich anzeigen.** `dis.dis(addieren)` für `return a + b`:

```
RESUME / LOAD_FAST_BORROW_LOAD_FAST_BORROW (a, b) / BINARY_OP (+) / RETURN_VALUE
```

**Er wird zwischengespeichert.** Nach dem Import von `konto.py` liegt da
`__pycache__/konto.cpython-315.pyc` – mit der Versionsnummer im Namen, und nur für das
importierte Modul, nicht für das Startskript.

**Übersetzt wird vor dem ersten Befehl.** Eine Datei mit `print` in Zeile 1 und einem
Syntaxfehler in Zeile 2 gibt **nichts** aus (`SyntaxError: '(' was never closed`).
Dieselbe Datei mit einem unbekannten Namen statt des Syntaxfehlers gibt Zeile 1 aus und
bricht erst danach ab (`NameError`). Die Struktur prüft also der Compiler vorab, Namen
und Typen entscheiden sich erst beim Durchlaufen.

## Konsequenzen

**Geschwindigkeit.** Dieselbe Summe über eine Million Zahlen, einmal als Schleife im
Bytecode und einmal mit der eingebauten Funktion:

```
for x in d: s += x   ->  17.4 ms
sum(d)               ->   4.09 ms
```

Viermal schneller bei gleicher Arbeit – das ist die Interpreterschleife.

**Fehlererkennung.** Ein Zweig, der nie ausgeführt wird, kann dauerhaft einen
`NameError` enthalten, ohne dass es auffällt. In C# meldet das der Compiler vorab. Es
ist derselbe Unterschied wie in Aufgabe 2: Die Python-Fassung des Bankkontos braucht
keine Typangaben – dafür prüft auch niemand `einzahlen("500")`, bevor es jemand aufruft.

**Verteilung.** Es entsteht keine ausführbare Datei. Die Zielmaschine braucht einen
passenden Interpreter: `cpython-315` sagt schon im Namen, dass eine andere Version
damit nichts anfangen kann.

## Kurz

Nicht «übersetzt gegen nicht übersetzt», sondern **wann** und **wie weit**: C# bis zum
Maschinencode, Python bis zum Bytecode.
