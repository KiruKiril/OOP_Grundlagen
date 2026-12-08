namespace Fahrschule_Bibliothek;

// Geldbeträge sind im ganzen Projekt ganze Rappen, 100 Rappen sind ein Franken.
// Ganzzahlen rechnen exakt, Kommazahlen sammeln Rundungsfehler an.
public class Geld
{
    /// <summary>
    /// Formatiert einen Betrag in Rappen als Text mit Währung, zum Beispiel 13500 als "135.00 CHF".
    /// </summary>
    /// <param name="rappen">Der Betrag in ganzen Rappen.</param>
    /// <returns>Der Betrag in Franken mit zwei Dezimalstellen und dem Kürzel CHF.</returns>
    public static string AlsText(int rappen)
    {
        return $"{rappen / 100m:0.00} CHF";
    }
}
