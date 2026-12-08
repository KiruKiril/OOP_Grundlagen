namespace Fahrschule_Bibliothek;

// Geldbeträge sind im ganzen Projekt ganze Rappen, 100 Rappen sind ein Franken.
// Ganzzahlen rechnen exakt, Kommazahlen sammeln Rundungsfehler an.
public class Geld
{
    public static string AlsText(int rappen)
    {
        return $"{rappen / 100m:0.00} CHF";
    }
}
