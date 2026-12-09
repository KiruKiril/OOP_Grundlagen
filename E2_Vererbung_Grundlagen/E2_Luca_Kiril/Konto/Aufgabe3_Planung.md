# Aufgabe 3 – Planung vor dem Code

Gemeinsam für jedes Konto: Nummer, Inhaber, Saldo, Einzahlen, Abheben.
Nur das Sparkonto hat einen Zinssatz und kann Zins gutschreiben.
Also kommt das Gemeinsame in die Oberklasse, das Sparkonto erbt es.

    Bankkonto                         (Oberklasse)
      - nummer      : string          privat, nur lesbar
      - inhaber     : string          privat, Prüfung: nicht leer
      - saldo       : int (Rappen)    privat, nur lesbar
      + Einzahlen(rappen)             Prüfung: > 0
      + Abheben(rappen)               Prüfung: > 0 und gedeckt
            ^
            | erbt
    Sparkonto                         (Unterklasse)
      - zinssatz    : decimal         eigene Eigenschaft, Prüfung: 0 bis 10
      + ZinsGutschreiben()            rechnet den Zins und bucht ihn über Einzahlen

Der Konstruktor des Sparkontos reicht Nummer, Inhaber und Startsaldo mit `base(...)`
nach oben und setzt selbst nur den Zinssatz.

Entschieden haben wir ausserdem: `ZinsGutschreiben` bucht über die geerbte Methode
`Einzahlen` statt direkt auf den Saldo. So gilt die Prüfung aus der Oberklasse auch hier,
und der Saldo bleibt in jeder Unterklasse hinter derselben Tür.
