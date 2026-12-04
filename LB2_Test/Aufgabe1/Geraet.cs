namespace Aufgabe1;

public class Geraet
{
    private int _baujahr;
    
    public string Seriennummer { get; set; }
    public string Hersteller { get; set; }
    
    public int Baujahr
    {
        get { return _baujahr; } 
        set 
        {
            if (value > DateTime.Now.Year)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "Das Baujahr darf nicht in der Zukunft liegen.");
            }
            _baujahr = value; 
        }
    }
    
    public int AlterJahre
    {
        get { return DateTime.Now.Year - Baujahr; }
    }
}