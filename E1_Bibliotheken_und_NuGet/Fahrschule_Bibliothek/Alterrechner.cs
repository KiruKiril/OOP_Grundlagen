namespace Fahrschule_Bibliothek;

// Bleibt internal: nur Fahrschueler rechnet damit, von aussen braucht ihn niemand.
internal static class Alterrechner
{
    public static int Jahre(DateTimeOffset geburtsdatum)
    {
        DateTimeOffset heute = DateTimeOffset.Now;
        int jahre = heute.Year - geburtsdatum.Year;

        if (geburtsdatum.AddYears(jahre) > heute)
        {
            jahre--;
        }

        return jahre;
    }
}
