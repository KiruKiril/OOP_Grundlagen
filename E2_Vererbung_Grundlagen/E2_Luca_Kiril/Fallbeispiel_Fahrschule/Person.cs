namespace E2_Luca_Kiril.Fallbeispiel_Fahrschule;

// Aufgabe 1: die Basisklasse. Name und Geburtsdatum standen vorher in
// Fahrschueler und in Fahrlehrer, also doppelt. Jetzt stehen sie einmal hier.
internal class Person
{
    private string name;

    public Person(string name, DateTimeOffset geburtsdatum)
    {
        Name = name;
        Geburtsdatum = geburtsdatum;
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

    public DateTimeOffset Geburtsdatum { get; private set; }

    // Aufgabe 4: protected. Die Unterklassen rechnen damit, von aussen
    // ist das Alter als Eigenschaft zugaenglich, die Rechnung dahinter nicht.
    protected int BerechneAlter()
    {
        DateTimeOffset heute = DateTimeOffset.Now;
        int jahre = heute.Year - Geburtsdatum.Year;

        if (Geburtsdatum.AddYears(jahre) > heute)
        {
            jahre--;
        }

        return jahre;
    }
}
