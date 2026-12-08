using Fahrschule_Bibliothek;

namespace E1_Luca_Kiril.EigeneBibliothek;

internal class Beispieldaten
{
    public static Fahrschule Fahrschule()
    {
        Fahrlehrer marco = new Fahrlehrer("Marco Bianchi", 9000,
            new List<string> { "B", "A" });
        Fahrschueler luca = new Fahrschueler("Luca Rossi",
            new DateTimeOffset(2006, 6, 21, 0, 0, 0, TimeSpan.Zero),
            "luca.rossi@example.ch", true);
        Fahrschueler mia = new Fahrschueler("Mia Huber",
            new DateTimeOffset(2009, 1, 9, 0, 0, 0, TimeSpan.Zero));
        Fahrzeug golf = new Fahrzeug("VW", "Golf", "ZH 123 456", 48200);

        Fahrschule schule = new Fahrschule("Fahrschule Drive Easy");
        schule.LehrerAnstellen(marco);
        schule.SchuelerAufnehmen(luca);
        schule.SchuelerAufnehmen(mia);
        schule.FahrzeugAufnehmen(golf);

        Fahrstunde geplant = new Fahrstunde(luca, marco, golf,
            new DateTimeOffset(2026, 9, 15, 14, 0, 0, TimeSpan.Zero), 90);
        geplant.Thema = "Autobahn auffahren und einspuren";
        schule.StundePlanen(geplant);

        // Drei gefahrene Stunden, damit Luca einen Lernstand hat.
        foreach (string thema in new[] { "Fahrzeugkunde", "Innerorts", "Kreisel" })
        {
            Fahrstunde vergangen = new Fahrstunde(luca, marco, golf,
                DateTimeOffset.Now.AddDays(-7), 90);
            vergangen.Thema = thema;
            vergangen.Durchfuehren(30);
        }

        return schule;
    }
}
