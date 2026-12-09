namespace E2_Luca_Kiril.Fallbeispiel_Fahrschule;

// Aufgabe 5: Basisklasse der zweiten Hierarchie.
internal class Fahrzeug
{
    private readonly string marke;
    private readonly string modell;
    private readonly string kontrollschild;

    // Privat und nur intern genutzt: von aussen ist der Stand nur lesbar,
    // wachsen kann er einzig ueber KilometerFahren.
    private int kilometerStand;

    public Fahrzeug(string marke, string modell, string kontrollschild,
                    int kilometerStand, string kategorie)
    {
        if (kilometerStand < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(kilometerStand),
                "Der Kilometerstand darf nicht negativ sein.");
        }

        this.marke = marke;
        this.modell = modell;
        this.kontrollschild = kontrollschild;
        this.kilometerStand = kilometerStand;
        Kategorie = kategorie;
    }

    // Jede Unterklasse reicht ihre feste Kategorie ueber base(...) herauf.
    public string Kategorie { get; private set; }

    public string Bezeichnung
    {
        get { return $"{marke} {modell} ({kontrollschild})"; }
    }

    public int KilometerStand
    {
        get { return kilometerStand; }
    }

    // virtual: jede Fahrzeugart beschreibt sich anders.
    public virtual string Beschreibung()
    {
        return $"{Bezeichnung}, Kategorie {Kategorie}, {kilometerStand} km";
    }

    // Bewusst nicht virtual: dass der Kilometerstand nur wachsen darf,
    // soll keine Unterklasse umdefinieren koennen.
    public void KilometerFahren(int kilometer)
    {
        if (kilometer <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(kilometer),
                "Die gefahrenen Kilometer müssen positiv sein.");
        }

        kilometerStand += kilometer;
    }
}
