using ConsoleTables;

namespace Aufgabe2;

/// <summary>
/// Sammlung von Werkzeugen in der Reihenfolge, in der sie aufgenommen wurden.
/// </summary>
public class Werkzeugkiste
{
    private List<Werkzeug> _werkzeuge = new List<Werkzeug>();

    /// <summary>Haengt ein Werkzeug hinten an. Dubletten sind erlaubt.</summary>
    /// <param name="werkzeug">Das Werkzeug, das aufgenommen wird.</param>
    public void WerkzeugHinzufuegen(Werkzeug werkzeug)
    {
        _werkzeuge.Add(werkzeug);
    }

    /// <summary>
    /// Schreibt alle Werkzeuge als formatierte Tabelle auf die Konsole,
    /// mit den Spalten Bezeichnung, Kategorie und Preis sowie der Anzahl Eintraege.
    /// Bei leerer Kiste erscheinen nur die Spaltentitel und "Count: 0".
    /// </summary>
    public void AlleAnzeigen()
    {
        var tabelle = new ConsoleTable("Bezeichnung", "Kategorie", "Preis");
        foreach (var werkzeug in _werkzeuge)
        {
            tabelle.AddRow(werkzeug.Bezeichnung, werkzeug.Kategorie, werkzeug.Preis);
        }
        tabelle.Write();
    }
}
