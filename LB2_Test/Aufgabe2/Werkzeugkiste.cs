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
    /// Schreibt alle Werkzeuge auf die Konsole, eine Zeile pro Werkzeug.
    /// Bei leerer Kiste erscheint keine Ausgabe.
    /// </summary>
    public void AlleAnzeigen()
    {
        foreach (var werkzeug in _werkzeuge)
        {
            Console.WriteLine(werkzeug.Bezeichnung + " " + werkzeug.Kategorie + " " + werkzeug.Preis);
        }
    }
}
