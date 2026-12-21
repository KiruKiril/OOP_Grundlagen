"""Aufgabe 5 (Challenge) - Speichermodelle: Python gegen Rust, Python-Seite.

Gegenstueck: aufgabe5_speicher.rs
Aufruf:      python3 Aufgabe5_Speicher.py
"""

import gc


class Objekt:
    lebend = 0

    def __init__(self, nummer):
        self.nummer = nummer
        self.partner = None
        Objekt.lebend += 1

    def __del__(self):
        Objekt.lebend -= 1


def viele_erzeugen(anzahl):
    haufen = [Objekt(i) for i in range(anzahl)]
    print(f"nach dem Erzeugen:      {Objekt.lebend} lebend")
    del haufen
    print(f"nach del haufen:        {Objekt.lebend} lebend  "
          f"(Referenzzaehlung, sofort)")


def zyklus_erzeugen(anzahl):
    for i in range(anzahl):
        a, b = Objekt(i), Objekt(i)
        a.partner = b
        b.partner = a

    print(f"nach dem Zyklus:        {Objekt.lebend} lebend  "
          f"(Zaehler kommt nie auf 0)")
    eingesammelt = gc.collect()
    print(f"nach gc.collect():      {Objekt.lebend} lebend  "
          f"({eingesammelt} Objekte eingesammelt)")

    # Die letzten beiden haengen noch an den Schleifenvariablen. Sie zeigen,
    # dass del allein einen Zyklus nicht aufloest - erst der Sammler tut es.
    del a, b
    print(f"nach del a, b:          {Objekt.lebend} lebend  "
          f"(die beiden zeigen noch aufeinander)")
    gc.collect()
    print(f"nach gc.collect():      {Objekt.lebend} lebend")


if __name__ == "__main__":
    viele_erzeugen(100_000)
    zyklus_erzeugen(1_000)


# Wer raeumt auf?
#
# Python: niemand von Hand. Solange ein Objekt Referenzen hat, lebt es; faellt
#   der Zaehler auf null, wird es sofort freigegeben (im Lauf: 100'000 Objekte
#   sind nach "del haufen" augenblicklich weg). Zeigen zwei Objekte aufeinander,
#   kommt der Zaehler nie auf null - dann braucht es den Zyklensammler, und der
#   laeuft irgendwann, nicht sofort.
#
# Rust: der Compiler. Jeder Wert hat genau einen Eigentuemer; endet dessen
#   Gueltigkeitsbereich, wird aufgeraeumt. Kein Sammler, kein Zaehler, und der
#   Zeitpunkt steht schon beim Uebersetzen fest.
#
# Welche Regeln fallen in Python weg?
#
# 1) Eigentum. In Rust gehoert ein Wert einer Stelle. Uebergibt man ihn weiter,
#    ist er am Ursprungsort nicht mehr gueltig: Laesst man die auskommentierte
#    Zeile in aufgabe5_speicher.rs stehen, bricht die Uebersetzung ab mit
#    error[E0382]: borrow of moved value: `haufen`. In Python teilen sich
#    beliebig viele Namen dasselbe Objekt, und niemand fragt nach.
# 2) Ausleihen. Wer in Rust nur lesen will, leiht sich eine Referenz, und es
#    darf entweder viele lesende oder eine schreibende geben, nie beides.
# 3) Lebensdauer. Eine Referenz darf ihren Wert nicht ueberleben; der Compiler
#    prueft das.
#
# Vor- und Nachteile
#
# Python nimmt einem die Arbeit ab, kostet dafuer Laufzeit und Kontrolle: Der
# Zaehler wird bei jeder Zuweisung mitgefuehrt, der Sammler laeuft dazwischen,
# und wann ein Objekt wirklich verschwindet, weiss man nicht genau.
# Rust kostet die Arbeit beim Schreiben - die drei Regeln muss man einhalten,
# sonst uebersetzt es nicht - und gibt dafuer vorhersagbare Freigabe ohne
# Laufzeitkosten.
# Und der Lauf zeigt, dass der Unterschied kein Freibrief ist: Auch Python
# raeumt den Zyklus erst auf, als gc.collect() ihn einsammelt - "del" allein
# genuegt nicht.
