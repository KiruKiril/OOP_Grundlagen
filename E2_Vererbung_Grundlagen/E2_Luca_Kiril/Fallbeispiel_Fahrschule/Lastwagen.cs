namespace E2_Luca_Kiril.Fallbeispiel_Fahrschule;

// sealed: von einem Lastwagen leiten wir nichts weiter ab.
// "class Anhaenger : Lastwagen" waere ab hier ein Compilerfehler.
internal sealed class Lastwagen : Fahrzeug
{
    public Lastwagen(string marke, string modell, string kontrollschild, int kilometerStand,
                     int nutzlastKilogramm)
        : base(marke, modell, kontrollschild, kilometerStand, "C")
    {
        NutzlastKilogramm = nutzlastKilogramm;
    }

    public int NutzlastKilogramm { get; private set; }

    public override string Beschreibung()
    {
        return $"{base.Beschreibung()}, {NutzlastKilogramm} kg Nutzlast";
    }
}
