"""Aufgabe 4 - Kapselung aus G2 und Vererbung aus E2 in Python.

Original: E2_Luca_Kiril/Fallbeispiel_Fahrschule/Person.cs und Fahrschueler.cs
Aufruf:   python3 Aufgabe4_Vererbung.py
"""

from datetime import date


class Person:

    def __init__(self, name, geburtsdatum):
        # Zwei Unterstriche: Python verfremdet den Namen (siehe Demo).
        self.__name = None
        self.name = name
        self._geburtsdatum = geburtsdatum

    # Kapselung aus G2: die Pruefung sitzt im Setter, nicht beim Aufrufer.
    @property
    def name(self):
        return self.__name

    @name.setter
    def name(self, wert):
        if not wert or not wert.strip():
            raise ValueError("Der Name darf nicht leer sein.")

        self.__name = wert

    @property
    def geburtsdatum(self):
        return self._geburtsdatum

    # C#: public virtual string Beschreibung(). In Python gibt es weder
    # virtual noch override - jede Methode ist ueberschreibbar.
    def beschreibung(self):
        return f"Person: {self.name}"

    # C#: protected int BerechneAlter(). Python kennt kein protected, der
    # einzelne Unterstrich ist die Abmachung "fuer Unterklassen gedacht".
    def _berechne_alter(self):
        heute = date.today()
        jahre = heute.year - self._geburtsdatum.year

        if (heute.month, heute.day) < (self._geburtsdatum.month,
                                       self._geburtsdatum.day):
            jahre -= 1

        return jahre


# C#: internal class Fahrschueler : Person
class Fahrschueler(Person):

    def __init__(self, name, geburtsdatum, email=None):
        # C#: base(name, geburtsdatum)
        super().__init__(name, geburtsdatum)
        self._email = None

        if email is not None:
            self.email = email

    @property
    def email(self):
        return self._email

    @email.setter
    def email(self, wert):
        if not wert or "@" not in wert:
            raise ValueError("Die E-Mail-Adresse muss ein @ enthalten.")

        self._email = wert

    # C#: public override string Beschreibung(). Kein Schluesselwort noetig,
    # base.Beschreibung() heisst hier super().beschreibung().
    def beschreibung(self):
        return f"{super().beschreibung()} (Fahrschueler)"

    def steckbrief(self):
        return f"{self.name}, {self._berechne_alter()} Jahre, {self.email}"


def demo():
    nina = Fahrschueler("Nina Huber", date(2005, 2, 8), "nina.huber@example.ch")
    print(nina.steckbrief())

    # Vererbung: die Basisklasse steht im Typ selbst.
    print("Basisklasse von Fahrschueler:",
          [k.__name__ for k in type(nina).__bases__])
    print("Ist Nina eine Person?", isinstance(nina, Person))

    # Ueberschreiben ohne Schluesselwort: welche Klasse liefert die Methode?
    print("beschreibung() kommt aus:", type(nina).beschreibung.__qualname__)
    print(" ", nina.beschreibung())
    print(" ", Person("Marco Bianchi", date(1988, 5, 2)).beschreibung())

    # Kapselung: die Pruefungen aus G2 greifen auch in der Unterklasse.
    try:
        nina.name = ""
    except ValueError as fehler:
        print(f"ValueError: {fehler}")

    try:
        nina.email = "nina.huber.example.ch"
    except ValueError as fehler:
        print(f"ValueError: {fehler}")

    # Was aus zwei Unterstrichen wird:
    print("Gespeichert unter:", [s for s in vars(nina) if "name" in s])
    try:
        print(nina.__name)
    except AttributeError as fehler:
        print(f"AttributeError: {fehler}")
    print("Ueber den verfremdeten Namen trotzdem lesbar:",
          nina._Person__name)

    # Und der einzelne Unterstrich schuetzt gar nichts:
    print("_berechne_alter() von aussen:", nina._berechne_alter())


if __name__ == "__main__":
    demo()


# Die Unterschiede zu C#
#
# private / public: In C# wacht der Compiler. In Python ist alles oeffentlich.
#   Ein Unterstrich (_geburtsdatum, _berechne_alter) ist eine Abmachung - der
#   Lauf ruft _berechne_alter() von aussen auf und bekommt 21. Zwei Unterstriche
#   (__name) sind kein Schutz, sondern eine Namensverfremdung: gespeichert wird
#   _Person__name, nina.__name schlaegt fehl, nina._Person__name liefert "Nina
#   Huber". Statt eines Schlosses ein Schild.
#
# Vererbung: kein : wie in C#, sondern Klammern - class Fahrschueler(Person).
#   Der Doppelpunkt existiert zwar, er beendet aber nur die Kopfzeile. Aus
#   base(name, geburtsdatum) wird super().__init__(name, geburtsdatum).
#
# virtual / override / protected: gibt es nicht. Jede Methode ist ueberschreibbar,
#   und das Ueberschreiben braucht kein Schluesselwort - beschreibung() kommt
#   laut Lauf aus Fahrschueler.beschreibung. Die Warnung CS0108 aus E2, wo eine
#   Methode die der Basisklasse verdeckt hat, hat hier kein Gegenstueck.
#
# Antwort auf unsere Frage aus P1.4: Kiril hatte recht, einen echten Schutz gibt
# es nicht. Luca lag aber nicht ganz daneben - mit zwei Unterstrichen existiert
# durchaus ein Mechanismus, er sperrt nur nicht, sondern benennt um.
