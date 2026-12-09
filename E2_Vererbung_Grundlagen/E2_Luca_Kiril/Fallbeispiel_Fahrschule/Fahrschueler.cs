namespace E2_Luca_Kiril.Fallbeispiel_Fahrschule;

internal class Fahrschueler : Person
{
    private string email;

    // Aufgabe 2: base(...) uebergibt die gemeinsamen Werte an Person,
    // hier bleibt nur das Eigene.
    public Fahrschueler(string name, DateTimeOffset geburtsdatum)
        : base(name, geburtsdatum)
    {
    }

    // this(...) ruft den kurzen Konstruktor derselben Klasse auf,
    // base(...) den der Oberklasse. Beides nebeneinander.
    public Fahrschueler(string name, DateTimeOffset geburtsdatum, string email,
                        bool hatLernfahrausweis)
        : this(name, geburtsdatum)
    {
        Email = email;
        HatLernfahrausweis = hatLernfahrausweis;
    }

    public bool HatLernfahrausweis { get; set; }

    public string Email
    {
        get { return email; }
        set
        {
            if (string.IsNullOrWhiteSpace(value) || !value.Contains('@'))
            {
                throw new ArgumentException("Die E-Mail-Adresse muss ein @ enthalten.",
                    nameof(value));
            }

            email = value;
        }
    }

    // Nutzt die geerbte protected Methode aus Person.
    public int Alter
    {
        get { return BerechneAlter(); }
    }
}
