namespace Fahrschule_Bibliothek;

public class Fahrschule
{
    private string name;
    private readonly List<Fahrlehrer> lehrer = new List<Fahrlehrer>();
    private readonly List<Fahrschueler> schueler = new List<Fahrschueler>();
    private readonly List<Fahrzeug> fahrzeuge = new List<Fahrzeug>();
    private readonly List<Fahrstunde> stundenplan = new List<Fahrstunde>();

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

    public int AnzahlSchueler
    {
        get { return schueler.Count; }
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

    public void FahrzeugAufnehmen(Fahrzeug neuesFahrzeug)
    {
        if (neuesFahrzeug == null)
        {
            throw new ArgumentNullException(nameof(neuesFahrzeug));
        }

        fahrzeuge.Add(neuesFahrzeug);
    }

    public void StundePlanen(Fahrstunde stunde)
    {
        if (stunde == null)
        {
            throw new ArgumentNullException(nameof(stunde));
        }

        stundenplan.Add(stunde);
    }

    /// <summary>Sucht einen Fahrschüler anhand seines Namens.</summary>
    /// <param name="name">Vollständiger Name, Gross- und Kleinschreibung zählt.</param>
    /// <returns>Der Fahrschüler, oder null, wenn keiner passt.</returns>
    public Fahrschueler SucheSchueler(string name)
    {
        foreach (Fahrschueler eintrag in schueler)
        {
            if (eintrag.Name == name)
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

    public List<Fahrstunde> Stundenplan()
    {
        return new List<Fahrstunde>(stundenplan);
    }
}
