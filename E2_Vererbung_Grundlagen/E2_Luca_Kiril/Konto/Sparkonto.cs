namespace E2_Luca_Kiril.Konto;

// Aufgabe 3, Unterklasse: erbt alles vom Bankkonto und ergaenzt nur den Zins.
internal class Sparkonto : Bankkonto
{
    private decimal zinssatz;

    public Sparkonto(string nummer, string inhaber, int startsaldo, decimal zinssatz)
        : base(nummer, inhaber, startsaldo)
    {
        Zinssatz = zinssatz;
    }

    public decimal Zinssatz
    {
        get { return zinssatz; }
        set
        {
            if (value < 0 || value > 10)
            {
                throw new ArgumentOutOfRangeException(nameof(value),
                    "Der Zinssatz liegt zwischen 0 und 10 Prozent.");
            }

            zinssatz = value;
        }
    }

    // Rechnet den Zins und bucht ihn ueber die geerbte Methode. Der Saldo
    // bleibt damit auch hier hinter Einzahlen verschlossen.
    public int ZinsGutschreiben()
    {
        int zins = (int)(Saldo * zinssatz / 100);

        if (zins > 0)
        {
            Einzahlen(zins);
        }

        return zins;
    }
}
