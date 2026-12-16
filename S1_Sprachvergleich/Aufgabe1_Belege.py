"""Aufgabe 1 - die Belege zum Analyseraster, zum Nachmessen statt Nachlesen.

Aufruf:  python3 Aufgabe1_Belege.py
Jeder Abschnitt gehoert zu einer Zeile des Rasters in Aufgabe1_Analyseraster.md.
"""

import gc
import sys
import threading


def abschnitt(nummer, titel):
    print(f"\n--- {nummer} {titel} ---")


print("Gemessen mit Python", sys.version.split()[0],
      f"({sys.implementation.name} auf {sys.platform})")

abschnitt(1, "Typisierung: dynamisch")
wert = 5
print("wert = 5         ->", type(wert).__name__)
wert = "fuenf"
print('wert = "fuenf"   ->', type(wert).__name__, "- dieselbe Variable, anderer Typ")

abschnitt(1, "Typisierung: stark")
try:
    print("5" + 3)
except TypeError as fehler:
    print('"5" + 3          -> TypeError:', fehler)

abschnitt(2, "Datentypen")
print("eingebaut:", ", ".join(type(x).__name__
                              for x in (1, 1.5, "a", True, None)))
print("2 ** 70 =", 2 ** 70, "->", type(2 ** 70).__name__, "- kein Ueberlauf")

abschnitt(3, "OO-Grad: alles ist ein Objekt")
print("isinstance(5, object)   =", isinstance(5, object))
print("isinstance(int, object) =", isinstance(int, object))


class A:
    def wer(self):
        return "A"


class B:
    def wer(self):
        return "B"


class C(A, B):
    """Mehrfachvererbung - in C# nicht moeglich."""


abschnitt(3, "OO-Grad: Mehrfachvererbung")
print("class C(A, B) -> C().wer() =", C().wer())
print("Aufloesungsreihenfolge:", " -> ".join(k.__name__ for k in C.__mro__))

abschnitt(5, "Speicherverwaltung")
print("Zyklensammler aktiv:", gc.isenabled(),
      "| Generationen:", len(gc.get_threshold()))
print("Referenzzaehler auf ein frisches Objekt:", sys.getrefcount(object()))

abschnitt(6, "Fehlerbehandlung: Exceptions")
try:
    1 / 0
except ZeroDivisionError as fehler:
    print("1 / 0            -> ZeroDivisionError:", fehler)

abschnitt(7, "Nebenlaeufigkeit")
print("threading eingebaut:", threading.active_count(), "aktiver Thread")
print("GIL-Umschaltintervall:", sys.getswitchinterval(), "Sekunden")

abschnitt(9, "Vertraege: assert")
print("__debug__ =", __debug__, "- unter python3 -O ist es False")
try:
    betrag = -5
    assert betrag > 0, "Der Betrag muss groesser als 0 sein."
    print("assert uebersprungen, die Pruefung ist weg.")
except AssertionError as fehler:
    print("assert betrag > 0 -> AssertionError:", fehler)
