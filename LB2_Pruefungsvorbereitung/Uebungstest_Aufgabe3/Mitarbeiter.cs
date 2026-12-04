namespace Uebungstest_Aufgabe3;

// Vorgegebene Basisklasse aus dem Uebungstest, Aufgabe 3. Darf nicht
// veraendert werden.
public class Mitarbeiter
{
    public string Personalnummer { get; set; }
    public string Name { get; set; }
    protected decimal Grundlohn { get; set; }

    public Mitarbeiter(string personalnummer, string name)
    {
        Personalnummer = personalnummer;
        Name = name;
        Grundlohn = 4000.00m;
    }

    public Mitarbeiter(string personalnummer, string name, decimal grundlohn)
    {
        Personalnummer = personalnummer;
        Name = name;
        Grundlohn = grundlohn;
    }

    public decimal BerechneGrundlohn()
    {
        return Grundlohn;
    }

    public void Anzeigen()
    {
        Console.WriteLine($"{Personalnummer} {Name}: Grundlohn {Grundlohn:F2} CHF");
    }
}
