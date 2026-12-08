namespace Trockenlauf1;

public class Aussendienst : Mitarbeiter
{
    private int _gefahreneKm;
    private decimal _kmPauschale;
    
    public Aussendienst(string personalnummer, string name, decimal grundlohn, int gefahreneKm , decimal kmPauschale ) : base(personalnummer, name, grundlohn)
    {
        _gefahreneKm = gefahreneKm;
        _kmPauschale = kmPauschale;
    }

    public decimal BerechneMonatslohn()
    {
        return BerechneGrundlohn() + _gefahreneKm * _kmPauschale;
    }
}
