namespace Uebung;

public class Lizenz
{
    public string Lizenznummer { get; set; }
    public string Produkt { get; set; }
    
    private int _anzahlPlaetze;

    public int AnzahlPlaetze
    {
        get { return _anzahlPlaetze; }
        set
        {
            if (value < 1 || value >500)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "Die Anzahlplaetze darf nicht unter 1 oder über 500 sein");
            }
            _anzahlPlaetze = value; 
        }
    }
    
    private decimal _preisProPlatzMonat;
    
    public decimal PreisProPlatzMonat
    {
        get { return _preisProPlatzMonat; }
        set
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "Darf nicht negativ sein");
            }
            _preisProPlatzMonat = value;
        }
    }

    public decimal Jahreskosten
    {
        get { return AnzahlPlaetze * PreisProPlatzMonat * 12; }
    }
    
}