"""Aufgabe 2 - das Bankkonto aus G2 nach Python uebertragen.

Original: G2_Luca_Kiril/Konto/Bankkonto.cs und Transaktion.cs
Aufruf:   python3 Aufgabe2_Bankkonto.py

Betraege sind wie in G2 ganze Rappen; 100 Rappen sind ein Franken.
"""

from datetime import datetime
from decimal import Decimal


class Geld:
    # C#: internal class Geld mit public static string AlsText(int rappen).
    # Statisch heisst in Python @staticmethod. C# rechnet mit 100m (decimal),
    # damit keine Rundungsfehler entstehen - das Gegenstueck dazu ist Decimal,
    # nicht float.
    @staticmethod
    def als_text(rappen):
        return f"{Decimal(rappen) / 100:.2f} CHF"


class Transaktion:

    def __init__(self, betrag, datum):
        self._betrag = betrag
        self._datum = datum

    @property
    def betrag(self):
        return self._betrag

    @property
    def datum(self):
        return self._datum

    def zeile(self):
        vorzeichen = "-" if self.betrag < 0 else "+"

        return f"{self.datum:%d.%m.%Y}  {vorzeichen} {Geld.als_text(abs(self.betrag)):>12}"


class Bankkonto:

    def __init__(self, iban):
        self._iban = iban
        self._saldo = 0
        self._transaktionen = []

    @property
    def iban(self):
        return self._iban

    @property
    def saldo(self):
        return self._saldo

    @property
    def anzahl_transaktionen(self):
        return len(self._transaktionen)

    # Die Ausnahmetypen sind umgedeutet: Python kennt weder
    # ArgumentOutOfRangeException noch InvalidOperationException. Ein falsches
    # Argument meldet hier ValueError, ein unzulaessiger Zustand RuntimeError.
    def einzahlen(self, betrag, datum=None):
        if betrag <= 0:
            raise ValueError("Der Betrag muss positiv sein.")

        self._saldo += betrag
        self._transaktionen.append(Transaktion(betrag, datum or datetime.now()))

    def abheben(self, betrag, datum=None):
        if betrag <= 0:
            raise ValueError("Der Betrag muss positiv sein.")

        if betrag > self._saldo:
            raise RuntimeError("Kontostand reicht nicht aus.")

        self._saldo -= betrag
        self._transaktionen.append(Transaktion(-betrag, datum or datetime.now()))

    def auszug(self):
        return list(self._transaktionen)


# Dieselbe Folge wie Aufgabe4.cs in G2, damit sich die Ausgaben vergleichen
# lassen. C# schreibt {aktion,-10}, Python {aktion:<10}.
def melden(aktion, rappen, ergebnis):
    print(f"{aktion:<10}{Geld.als_text(rappen):>16}  ->  {ergebnis}")


def einzahlen(konto, rappen):
    try:
        konto.einzahlen(rappen)
        melden("Einzahlen", rappen, Geld.als_text(konto.saldo))
    except ValueError as fehler:
        melden("Einzahlen", rappen, str(fehler))


def abheben(konto, rappen):
    try:
        konto.abheben(rappen)
        melden("Abheben", rappen, Geld.als_text(konto.saldo))
    except (ValueError, RuntimeError) as fehler:
        melden("Abheben", rappen, str(fehler))


def demo():
    konto = Bankkonto("CH93 XXXX XXXX XXXX 2957")
    konto.einzahlen(100_000)

    print(f"Startsaldo: {Geld.als_text(konto.saldo)}\n")

    einzahlen(konto, 50_000)
    abheben(konto, 20_000)
    einzahlen(konto, 0)
    einzahlen(konto, -10_000)
    abheben(konto, -5_000)
    abheben(konto, 9_999_900)

    print(f"\nEndsaldo: {Geld.als_text(konto.saldo)}")

    # Ab hier unsere eigenen Belege, die in G2 so nicht ausgegeben werden.
    for t in konto.auszug():
        print("  ", t.zeile())

    # Belegt, dass auszug() eine Kopie liefert (Rueckmeldung aus G2).
    kopie = konto.auszug()
    kopie.clear()
    print("Nach kopie.clear() im Konto noch:", konto.anzahl_transaktionen)

    # Belegt, dass der Unterstrich nicht schuetzt, sondern nur warnt.
    print("Direkter Zugriff auf konto._saldo liefert:", konto._saldo)


if __name__ == "__main__":
    demo()


# Die drei auffaelligsten Syntax-Unterschiede zu C#
#
# 1) Keine Methodenueberladung. In Bankkonto.cs steht Einzahlen zweimal, einmal
#    mit und einmal ohne Datum (Zeile 28 und 33). Python erlaubt denselben Namen
#    nur einmal - die zweite Fassung wuerde die erste ueberschreiben. Statt
#    zweier Methoden gibt es hier einen Standardwert: datum=None.
#
# 2) Kein private. C# laesst den Compiler ueber saldo wachen, in Python ist der
#    fuehrende Unterstrich in _saldo nur eine Abmachung unter Entwicklern.
#    Der Lauf zeigt es: konto._saldo gibt 380 heraus, ohne Fehler.
#
# 3) self und @property statt this und { get; ... }. Der Empfaenger steht in
#    Python als erster Parameter jeder Methode, und eine Eigenschaft entsteht
#    nicht durch { get; private set; }, sondern durch eine Methode mit dem
#    Dekorator @property. Nur-Lesen heisst hier: es gibt kein @saldo.setter.
