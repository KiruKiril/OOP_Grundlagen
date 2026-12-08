namespace Fahrschule_Bibliothek;

// Diese Hilfsklasse bleibt internal: nur Fahrschueler rechnet damit das Alter,
// von aussen braucht sie niemand. Sie gehört nicht zur Schnittstelle der Bibliothek.
internal class Alterrechner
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
