namespace E2_Luca_Kiril.Konto;

// Aufgabe 3, Oberklasse: gekapselt, mit Konstruktor fuer die gemeinsamen Werte.
internal class Bankkonto
{
    private readonly string nummer;
    private string inhaber;
    private int saldo;

    public Bankkonto(string nummer, string inhaber, int startsaldo)
    {
        if (startsaldo < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(startsaldo),
                "Ein Konto startet nicht im Minus.");
        }

        this.nummer = nummer;
        Inhaber = inhaber;
        saldo = startsaldo;
    }

    public string Nummer
    {
        get { return nummer; }
    }

    public string Inhaber
    {
        get { return inhaber; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Der Inhaber darf nicht leer sein.", nameof(value));
            }

            inhaber = value;
        }
    }

    // Nur lesbar: der Saldo aendert sich einzig ueber Einzahlen und Abheben.
    public int Saldo
    {
        get { return saldo; }
    }

    public void Einzahlen(int rappen)
    {
        if (rappen <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(rappen),
                "Der Betrag muss grösser als 0 sein.");
        }

        saldo += rappen;
    }

    public void Abheben(int rappen)
    {
        if (rappen <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(rappen),
                "Der Betrag muss grösser als 0 sein.");
        }

        if (rappen > saldo)
        {
            throw new InvalidOperationException("Der Saldo reicht nicht aus.");
        }

        saldo -= rappen;
    }
}
