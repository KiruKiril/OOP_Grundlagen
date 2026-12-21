# Aufgabe 1 – Python im Analyseraster

Gewählte Sprache: **Python**. Alle neun Merkmale des Rasters aus dem Kerninhalt, je mit
Einordnung und Beleg.

Gemessen haben wir mit **CPython 3.15.3**, also derselben Version, auf die sich die
zitierte Dokumentation bezieht.

| # | Merkmal | Python | Beleg |
|---|---|---|---|
| 1 | **Typisierung** | dynamisch und stark | Gemessen: dieselbe Variable hält erst `int`, dann `str`. `"5" + 3` wirft `TypeError: can only concatenate str (not "int") to str` – es wird also nicht still umgewandelt wie im klassischen JavaScript. Doku: [Data model](https://docs.python.org/3/reference/datamodel.html) - der Typ gehört zum Objekt, nicht zur Variablen. |
| 2 | **Datentypen** | `int`, `float`, `str`, `bool`, dazu `None` statt eines `null`-Schlüsselworts; zusammengesetzte Daten als Klassen | Gemessen: `2 ** 70` bleibt `int` und läuft nicht über – Python-Ganzzahlen haben keine feste Breite. Doku: [Built-in Types](https://docs.python.org/3/library/stdtypes.html) |
| 3 | **OO-Grad** | multiparadigmatisch; alles ist ein Objekt; Klassen und Vererbung, auch **Mehrfachvererbung** | Gemessen: `isinstance(5, object)` und `isinstance(int, object)` sind beide `True`. `class C(A, B)` ist erlaubt, die Auflösungsreihenfolge lautet `C -> A -> B -> object`. In C# geht das nicht. Doku: [Multiple Inheritance](https://docs.python.org/3/tutorial/classes.html#multiple-inheritance) |
| 4 | **Import / Paketierung** | `import` im Code, Pakete über **pip** von **PyPI** – dasselbe Prinzip wie NuGet in E1 | Gemessen: `pip 26.3` ist installiert. Doku: [Modules](https://docs.python.org/3/tutorial/modules.html) |
| 5 | **Speicherverwaltung** | Garbage Collection, aber zweistufig: **Referenzzählung** plus ein Sammler für Zyklen | Gemessen: `gc.isenabled()` ist `True`, der Sammler führt 3 Generationen; `sys.getrefcount` liefert für ein frisches Objekt `2` – der Aufruf selbst hält währenddessen eine Referenz, darum nicht `1`. Doku `gc`: «the collector supplements the reference counting already used in Python». |
| 6 | **Fehlerbehandlung** | Exceptions mit `try` / `except`, wie in C# | Gemessen: `1 / 0` wirft `ZeroDivisionError: division by zero`. Doku: [Errors and Exceptions](https://docs.python.org/3/tutorial/errors.html) |
| 7 | **Nebenläufigkeit** | `threading` und `asyncio` eingebaut, aber der **GIL** lässt in CPython nur einen Thread gleichzeitig Bytecode ausführen | Gemessen: `sys.getswitchinterval()` = 0.005 Sekunden. Doku-Glossar: «The mechanism used by the CPython interpreter to assure that only one thread executes Python bytecode at a time.» |
| 8 | **Ökosystem & Werkzeuge** | sehr breit: PyPI als Paketquelle, `venv` für Umgebungen in der Standardbibliothek, IDE-Unterstützung in VS Code, PyCharm und Rider | Gemessen: `pip` und `venv` sind ohne Installation vorhanden. Die Einschätzung «sehr breit» ist ein Urteil, kein Messwert – belegt nur durch die Angaben im Arbeitsblatt zur Geschäftsrelevanz. |
| 9 | **Verträge (DbC)** | kein eingebautes Design by Contract; stattdessen Guard-Klauseln und `assert` | Gemessen: `assert betrag > 0, "..."` wirft `AssertionError`. Mit `python3 -O` fällt die Prüfung ersatzlos weg, `__debug__` wird `False`. Doku: «The current code generator emits no code for an assert statement when optimization is requested at compile time.» |

Die mit «Gemessen» bezeichneten Werte stammen aus `Aufgabe1_Belege.py`; Zeile 9 zeigt
der zweite Lauf mit `python3 -O`.
