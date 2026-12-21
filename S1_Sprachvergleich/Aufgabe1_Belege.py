"""Belege zum Analyseraster (Aufgabe 1). Aufruf: python3 Aufgabe1_Belege.py
Zweitlauf mit python3 -O zeigt Zeile 9."""

import gc, sys, importlib.metadata, importlib.util

print("Python:", sys.version.split()[0])

# 1 Typisierung: dynamisch und stark
wert = 5
wert = "fuenf"
try:
    "5" + 3
except TypeError as f:
    print("1 Typisierung:", type(wert).__name__, "|", f)

# 2 Datentypen: Ganzzahlen ohne feste Breite
print("2 Datentypen: 2**70 bleibt", type(2 ** 70).__name__)

# 3 OO-Grad: alles ist Objekt, Mehrfachvererbung erlaubt
class A: pass
class B: pass
class C(A, B): pass
print("3 OO-Grad: isinstance(5, object) =", isinstance(5, object),
      "| isinstance(int, object) =", isinstance(int, object),
      "| MRO:", " -> ".join(k.__name__ for k in C.__mro__))

# 4 und 8 Paketierung und Oekosystem: pip und venv sind dabei
print("4/8 mitgeliefert:", [m for m in ("pip", "venv") if importlib.util.find_spec(m)],
      "| pip", importlib.metadata.version("pip"))

# 5 Speicher: Referenzzaehlung plus Zyklensammler
objekt = object()
print("5 Speicher: gc aktiv =", gc.isenabled(), "| Generationen:", len(gc.get_count()),
      "| getrefcount(objekt) =", sys.getrefcount(objekt))

# 6 Fehlerbehandlung: Exceptions
try:
    1 / 0
except ZeroDivisionError as f:
    print("6 Fehler:", type(f).__name__, "-", f)

# 7 Nebenlaeufigkeit: GIL-Umschaltintervall
print("7 Nebenlaeufigkeit: Umschaltintervall", sys.getswitchinterval(), "s")

# 9 Vertraege: assert faellt unter -O weg
geprueft = False
try:
    betrag = 0
    assert betrag > 0, "Der Betrag muss positiv sein."
except AssertionError:
    geprueft = True
print("9 Vertraege: __debug__ =", __debug__, "| assert geprueft:", geprueft)
