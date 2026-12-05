namespace Aufgabe2;

public class Werkzeug
{
    public string Kategorie { get; set; }
    public string Bezeichnung { get; set; }
    public decimal Preis { get; set; }

    public Werkzeug(string bezeichnung, string kategorie, decimal preis)
    {
        Bezeichnung = bezeichnung;
        Kategorie = kategorie;
        Preis = preis;
    }
}
