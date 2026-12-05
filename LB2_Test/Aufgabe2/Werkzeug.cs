namespace Aufgabe2;

/// <summary>
/// Ein einzelnes Werkzeug. Reine Datenklasse ohne Logik.
/// </summary>
public class Werkzeug
{
    /// <summary>Einordnung, etwa Handwerkzeug oder Elektrowerkzeug.</summary>
    public string Kategorie { get; set; }

    /// <summary>Name des Werkzeugs, etwa "Drehmomentschluessel".</summary>
    public string Bezeichnung { get; set; }

    /// <summary>Preis in CHF. Wird nicht validiert, negative Werte gehen durch.</summary>
    public decimal Preis { get; set; }

    /// <summary>Erzeugt ein Werkzeug. Alle drei Angaben sind Pflicht.</summary>
    /// <param name="bezeichnung">Name des Werkzeugs.</param>
    /// <param name="kategorie">Einordnung des Werkzeugs.</param>
    /// <param name="preis">Preis in CHF.</param>
    public Werkzeug(string bezeichnung, string kategorie, decimal preis)
    {
        Bezeichnung = bezeichnung;
        Kategorie = kategorie;
        Preis = preis;
    }
}
