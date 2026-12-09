namespace E2_Luca_Kiril.Fallbeispiel_Fahrschule;

internal class Fahrlehrer : Person
{
    private readonly List<string> kategorien;
    private int stundenansatz;

    public Fahrlehrer(string name, DateTimeOffset geburtsdatum, int stundenansatz,
                      List<string> kategorien)
        : base(name, geburtsdatum)
    {
        Stundenansatz = stundenansatz;
        // Kopie: sonst kann der Aufrufer die Kategorien ueber seine eigene Liste aendern.
        this.kategorien = new List<string>(kategorien);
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

    public bool KannKategorie(string kategorie)
    {
        return kategorien.Contains(kategorie);
    }
}
