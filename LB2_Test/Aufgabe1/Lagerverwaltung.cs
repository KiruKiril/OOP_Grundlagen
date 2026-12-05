namespace Aufgabe1;

public class Lagerverwaltung
{
    
    private List<Geraet> _geraete = new List<Geraet>();
    
    public void GeraetHinzufuegen(Geraet geraet)
    {
        _geraete.Add(geraet);
    }
    
    public Geraet GeraetSuchen(string seriennummer)
    {
        Geraet gefunden = null; 
        foreach (Geraet geraet in _geraete)
        {
            if (geraet.Seriennummer == seriennummer)
            {
                gefunden = geraet;
            }
        }
        return gefunden;
    }

    public double DurchschnittsalterJahre()
    {
        double anzahl = 0;
        double summe = 0;
        double ergebnis = 0;
        
        foreach (Geraet geraet in _geraete)
        {
            summe = summe + geraet.AlterJahre;
            anzahl = anzahl + 1;
        }

        ergebnis = summe / anzahl; 

        return ergebnis; 
    }

    public int AnzahlProHersteller(string hersteller)
    {
        int anzahl = 0;
        foreach (Geraet geraet in _geraete)
        {
            if (geraet.Hersteller == hersteller)
            {
                anzahl++;
            }
        }
        return anzahl;
    }
}