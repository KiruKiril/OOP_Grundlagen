namespace Trockenlauf1;

public class Innendienst : Mitarbeiter
{
    private decimal _bonusFix;
    
    public Innendienst(string personalnummer, string name, decimal grundlohn, decimal bonusFix ) : base(personalnummer, name, grundlohn)
    {
        _bonusFix = bonusFix;
    }

    public decimal BerechneMonatslohn()
    {
        return _bonusFix + BerechneGrundlohn();
    }
}
