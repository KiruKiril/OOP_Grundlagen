namespace Fahrschule_Bibliothek;

public class Fahrlehrer
{
    private readonly List<string> kategorien;
    private string name;
    private int stundenansatz;

    public Fahrlehrer(string name, int stundenansatz, List<string> kategorien)
    {
        Name = name;
        Stundenansatz = stundenansatz;
        // Kopie: sonst kann der Aufrufer die Kategorien über seine eigene Liste ändern.
        this.kategorien = new List<string>(kategorien);
    }

    public string Name
    {
        get { return name; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Der Name darf nicht leer sein.", nameof(value));
            }

            name = value;
        }
    }

    public int Stundenansatz
    {
        get { return stundenansatz; }
        set
        {
            if (value <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value),
                    "Der Stundenansatz muss grösser als 0 sein.");
            }

            stundenansatz = value;
        }
    }

    /// <summary>Gibt die Fahrkategorien als Kopie zurück, zum Beispiel B und A.</summary>
    /// <returns>Eine neue Liste; Änderungen daran wirken nicht auf den Fahrlehrer.</returns>
    public List<string> Kategorien()
    {
        return new List<string>(kategorien);
    }

    public bool KannKategorie(string kategorie)
    {
        return kategorien.Contains(kategorie);
    }

    public int BerechneHonorar(int dauerMinuten)
    {
        return stundenansatz * dauerMinuten / 60;
    }
}
