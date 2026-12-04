namespace Uebungstest_Aufgabe3;

internal class Aussendienst : Mitarbeiter
{
    private readonly int _gefahreneKm;
    private readonly decimal _kmPauschale;

    public Aussendienst(string personalnummer, string name, decimal grundlohn, int gefahreneKm, decimal kmPauschale)
        : base(personalnummer, name, grundlohn)
    {
        _gefahreneKm = gefahreneKm;
        _kmPauschale = kmPauschale;
    }

    public decimal BerechneMonatslohn()
    {
        return BerechneGrundlohn() + _gefahreneKm * _kmPauschale;
    }
}
