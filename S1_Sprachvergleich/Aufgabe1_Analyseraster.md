# Aufgabe 1 – Python im Analyseraster

Gewählte Sprache: **Python**. Alle neun Merkmale des Rasters aus dem Kerninhalt, je mit
Einordnung und Beleg.

Gemessen haben wir mit dem Python, das auf dem Mac vorinstalliert ist: **3.9.6 (CPython)**.
Die zitierte Dokumentation ist die aktuelle (3.15) – wo sich die beiden unterscheiden
könnten, steht es in der Zeile.

| # | Merkmal | Python | Beleg |
|---|---|---|---|
| 1 | **Typisierung** | dynamisch und stark | Gemessen: dieselbe Variable hält erst `int`, dann `str`. `"5" + 3` wirft `TypeError: can only concatenate str (not "int") to str` – es wird also nicht still umgewandelt wie im klassischen JavaScript. |
| 2 | **Datentypen** | `int`, `float`, `str`, `bool`, dazu `None` statt eines `null`-Schlüsselworts; zusammengesetzte Daten als Klassen | Gemessen: `2 ** 70` bleibt `int` und läuft nicht über – Python-Ganzzahlen haben keine feste Breite. Doku: [Built-in Types](https://docs.python.org/3/library/stdtypes.html) |
| 3 | **OO-Grad** | multiparadigmatisch; alles ist ein Objekt; Klassen und Vererbung, auch **Mehrfachvererbung** | Gemessen: `isinstance(5, object)` und `isinstance(int, object)` sind beide `True`. `class C(A, B)` ist erlaubt, die Auflösungsreihenfolge lautet `C -> A -> B -> object`. In C# geht das nicht. |
| 4 | **Import / Paketierung** | `import` im Code, Pakete über **pip** von **PyPI** – dasselbe Prinzip wie NuGet in E1 | Gemessen: `pip 21.2.4` ist installiert. Doku: [Modules](https://docs.python.org/3/tutorial/modules.html) |
| 5 | **Speicherverwaltung** | Garbage Collection, aber zweistufig: **Referenzzählung** plus ein Sammler für Zyklen | Gemessen: `gc.isenabled()` ist `True`, der Sammler führt 3 Generationen; `sys.getrefcount` liefert den Zähler eines Objekts. Doku `gc`: «the collector supplements the reference counting already used in Python». |
| 6 | **Fehlerbehandlung** | Exceptions mit `try` / `except`, wie in C# | Gemessen: `1 / 0` wirft `ZeroDivisionError: division by zero`. Doku: [Errors and Exceptions](https://docs.python.org/3/tutorial/errors.html) |
| 7 | **Nebenläufigkeit** | `threading` und `asyncio` eingebaut, aber der **GIL** lässt in CPython nur einen Thread gleichzeitig Bytecode ausführen | Gemessen: `sys.getswitchinterval()` = 0.005 Sekunden. Doku-Glossar: «The mechanism used by the CPython interpreter to assure that only one thread executes Python bytecode at a time.» |
| 8 | **Ökosystem & Werkzeuge** | sehr breit: PyPI als Paketquelle, `venv` für Umgebungen in der Standardbibliothek, IDE-Unterstützung in VS Code, PyCharm und Rider | Gemessen: `pip` und `venv` sind ohne Installation vorhanden. Die Einschätzung «sehr breit» ist ein Urteil, kein Messwert – belegt nur durch die Angaben im Arbeitsblatt zur Geschäftsrelevanz. |
| 9 | **Verträge (DbC)** | kein eingebautes Design by Contract; stattdessen Guard-Klauseln und `assert` | Gemessen: `assert betrag > 0, "..."` wirft `AssertionError`. Mit `python3 -O` fällt die Prüfung ersatzlos weg, `__debug__` wird `False`. Doku: «The current code generator emits no code for an assert statement when optimization is requested at compile time.» |

## Zwei Anmerkungen zu den Belegen

**Zeile 8 ist die schwächste.** «Reifes Ökosystem» lässt sich nicht messen. Belegbar ist
nur, dass `pip` und `venv` mitgeliefert werden; der Rest ist eine Einschätzung, die wir
aus dem Arbeitsblatt übernehmen. Das sagen wir lieber, als es als Fakt hinzustellen.

**Zu Zeile 7:** Gemessen haben wir nur, dass es den GIL-Umschalter gibt. Dass wirklich
immer nur ein Thread Bytecode ausführt, stammt aus dem Doku-Glossar, nicht aus einer
eigenen Messung.

## Was hier nicht hingehört

Das Vergleichsraster im Arbeitsblatt führt zusätzlich die Zeilen «Ausführung» und
«Typisches Umfeld». Die Ausführung behandeln wir in Aufgabe 3, wo sie als eigene Aufgabe
verlangt ist.
