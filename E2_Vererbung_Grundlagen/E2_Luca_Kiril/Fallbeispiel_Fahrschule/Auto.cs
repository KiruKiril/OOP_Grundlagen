namespace E2_Luca_Kiril.Fallbeispiel_Fahrschule;

internal class Auto : Fahrzeug
{
    public Auto(string marke, string modell, string kontrollschild, int kilometerStand,
                int anzahlTueren)
        : base(marke, modell, kontrollschild, kilometerStand, "B")
    {
        AnzahlTueren = anzahlTueren;
    }

    public int AnzahlTueren { get; private set; }

    // base.Beschreibung() ergaenzen statt ersetzen: das Gemeinsame bleibt einmal geschrieben.
    public override string Beschreibung()
    {
        return $"{base.Beschreibung()}, {AnzahlTueren} Türen";
    }
}
