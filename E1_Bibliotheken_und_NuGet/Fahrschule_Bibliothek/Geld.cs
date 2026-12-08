namespace Fahrschule_Bibliothek;

// Geldbeträge sind im ganzen Projekt ganze Rappen, 100 Rappen sind ein Franken.
// Ganzzahlen rechnen exakt, Kommazahlen sammeln Rundungsfehler an.
public static class Geld
{
    /// <summary>Formatiert Rappen als Frankenbetrag, 13500 wird zu "135.00 CHF".</summary>
    /// <param name="rappen">Betrag in ganzen Rappen.</param>
    /// <returns>Betrag mit zwei Dezimalstellen und dem Kürzel CHF.</returns>
    public static string AlsText(int rappen)
    {
        return $"{rappen / 100m:0.00} CHF";
    }
}
