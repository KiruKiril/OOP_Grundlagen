namespace Fahrschule_Bibliothek;

public class Fahrschule
{
    private readonly List<Fahrlehrer> lehrer = new List<Fahrlehrer>();
    private readonly List<Fahrschueler> schueler = new List<Fahrschueler>();
    private readonly List<Fahrzeug> fahrzeuge = new List<Fahrzeug>();
    private readonly List<Fahrstunde> stundenplan = new List<Fahrstunde>();

    public Fahrschule(string name)
    {
        Name = name;
    }

    public string Name { get; private set; }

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
        lehrer.Add(neuerLehrer);
    }

    public void FahrzeugAufnehmen(Fahrzeug neuesFahrzeug)
    {
        fahrzeuge.Add(neuesFahrzeug);
    }

    public void StundePlanen(Fahrstunde stunde)
    {
        stundenplan.Add(stunde);
    }

    /// <summary>
    /// Sucht einen aufgenommenen Fahrschüler anhand seines Namens.
    /// </summary>
    /// <param name="name">Der vollständige Name, gross- und kleinschreibungsgenau.</param>
    /// <returns>Der gefundene Fahrschüler, oder null, wenn kein Name übereinstimmt.</returns>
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
