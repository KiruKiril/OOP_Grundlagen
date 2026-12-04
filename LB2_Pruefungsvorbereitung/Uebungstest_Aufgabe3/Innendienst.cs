namespace Uebungstest_Aufgabe3;

internal class Innendienst : Mitarbeiter
{
    private readonly decimal _bonusFix;

    public Innendienst(string personalnummer, string name, decimal grundlohn, decimal bonusFix)
        : base(personalnummer, name, grundlohn)
    {
        _bonusFix = bonusFix;
    }

    public decimal BerechneMonatslohn()
    {
        return BerechneGrundlohn() + _bonusFix;
    }
}
