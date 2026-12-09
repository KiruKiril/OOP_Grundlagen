namespace E2_Luca_Kiril.Fallbeispiel_Fahrschule;

internal class Fahrschule
{
    private string name;
    private readonly List<Fahrlehrer> lehrer = new List<Fahrlehrer>();
    private readonly List<Fahrschueler> schueler = new List<Fahrschueler>();
    private readonly List<Fahrzeug> fahrzeuge = new List<Fahrzeug>();

    public Fahrschule(string name)
    {
        Name = name;
    }

    public string Name
    {
        get { return name; }
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Der Name darf nicht leer sein.", nameof(value));
            }

            name = value;
        }
    }

    public void SchuelerAufnehmen(Fahrschueler neuerSchueler)
    {
        if (neuerSchueler == null)
        {
            throw new ArgumentNullException(nameof(neuerSchueler));
        }

        schueler.Add(neuerSchueler);
    }

    public void LehrerAnstellen(Fahrlehrer neuerLehrer)
    {
        if (neuerLehrer == null)
        {
            throw new ArgumentNullException(nameof(neuerLehrer));
        }

        lehrer.Add(neuerLehrer);
    }

    // Nimmt Auto, Motorrad und Lastwagen gleichermassen entgegen.
    public void FahrzeugAufnehmen(Fahrzeug neuesFahrzeug)
    {
        if (neuesFahrzeug == null)
        {
            throw new ArgumentNullException(nameof(neuesFahrzeug));
        }

        fahrzeuge.Add(neuesFahrzeug);
    }


    public Fahrschueler SucheSchueler(string gesuchterName)
    {
        foreach (Fahrschueler eintrag in schueler)
        {
            if (eintrag.Name == gesuchterName)
            {
                return eintrag;
            }
        }

        return null;
    }

    public Fahrlehrer SucheLehrerFuerKategorie(string kategorie)
    {
        foreach (Fahrlehrer eintrag in lehrer)
        {
            if (eintrag.KannKategorie(kategorie))
            {
                return eintrag;
            }
        }

        return null;
    }

    public List<Fahrzeug> Fahrzeuge()
    {
        return new List<Fahrzeug>(fahrzeuge);
    }

}
