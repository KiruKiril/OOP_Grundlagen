namespace Aufgabe2;

public class Werkzeugkiste
{
    private List<Werkzeug> _werkzeuge = new List<Werkzeug>();

    public void WerkzeugHinzufuegen(Werkzeug werkzeug)
    {
        _werkzeuge.Add(werkzeug);
    }

    public void AlleAnzeigen()
    {
        foreach (var werkzeug in _werkzeuge)
        {
            Console.WriteLine(werkzeug.Bezeichnung + " " + werkzeug.Kategorie + " " + werkzeug.Preis);
        }
    }
}
