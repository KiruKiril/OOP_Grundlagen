namespace E2_Luca_Kiril.FrageP14;

// Unsere Frage aus P1.4: Was passiert, wenn die Unterklasse eine Methode
// neu schreibt, die in der Basisklasse nicht virtual ist?
internal class Gebuehr
{
    // Kein virtual, also nicht zum Ueberschreiben gedacht.
    public string Beschreibung()
    {
        return "Grundgebühr aus der Basisklasse";
    }
}

internal class Sondergebuehr : Gebuehr
{
    // Einmal ohne new gebaut: der Compiler meldet die Warnung CS0108, "hides inherited
    // member ... Use the new keyword if hiding was intended." Ein Fehler ist es also nicht.
    public new string Beschreibung()
    {
        return "Sondergebühr aus der Unterklasse";
    }
}
