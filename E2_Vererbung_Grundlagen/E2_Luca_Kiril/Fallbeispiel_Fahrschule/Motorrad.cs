namespace E2_Luca_Kiril.Fallbeispiel_Fahrschule;

internal class Motorrad : Fahrzeug
{
    public Motorrad(string marke, string modell, string kontrollschild, int kilometerStand,
                    int hubraum)
        : base(marke, modell, kontrollschild, kilometerStand, "A")
    {
        Hubraum = hubraum;
    }

    public int Hubraum { get; private set; }

    public override string Beschreibung()
    {
        return $"{base.Beschreibung()}, {Hubraum} ccm";
    }
}
