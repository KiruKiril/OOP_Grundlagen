using Fahrschule_Bibliothek;

namespace E1_Luca_Kiril.EigeneBibliothek;

internal class Beispieldaten
{
    public static Fahrschule Fahrschule()
    {
        Fahrlehrer marco = new Fahrlehrer("Marco Bianchi", 9000,
            new List<string> { "B", "A" });
        Fahrlehrer sarah = new Fahrlehrer("Sarah Keller", 10500,
            new List<string> { "B", "C" });
        Fahrschueler luca = new Fahrschueler("Luca Rossi",
            new DateTimeOffset(2006, 6, 21, 0, 0, 0, TimeSpan.Zero),
            "luca.rossi@example.ch", true);

        Fahrschueler mia = new Fahrschueler("Mia Huber",
            new DateTimeOffset(2009, 1, 9, 0, 0, 0, TimeSpan.Zero));

        Fahrzeug golf = new Fahrzeug("VW", "Golf", "ZH 123 456", 48200);
        Fahrzeug corsa = new Fahrzeug("Opel", "Corsa", "ZH 654 321", 115300);

        Fahrschule schule = new Fahrschule("Fahrschule Drive Easy");

        schule.LehrerAnstellen(marco);
        schule.LehrerAnstellen(sarah);
        schule.SchuelerAufnehmen(luca);
        schule.SchuelerAufnehmen(mia);
        schule.FahrzeugAufnehmen(golf);
        schule.FahrzeugAufnehmen(corsa);

        Fahrstunde stunde1 = new Fahrstunde(luca, marco, golf,
            new DateTimeOffset(2026, 9, 15, 14, 0, 0, TimeSpan.Zero), 90);
        stunde1.Thema = "Autobahn auffahren und einspuren";

        Fahrstunde stunde2 = new Fahrstunde(mia, sarah, corsa,
            new DateTimeOffset(2026, 9, 16, 9, 30, 0, TimeSpan.Zero), 45);
        stunde2.Thema = "Rückwärts parkieren";

        schule.StundePlanen(stunde1);
        schule.StundePlanen(stunde2);

        // Luca hat diese acht Stunden hinter sich, alle ohne Autobahn.
        string[] themen =
        {
            "Fahrzeugkunde", "Anfahren und Schalten", "Innerorts", "Kreisel",
            "Rückwärts parkieren", "Ausserorts", "Nachtfahrt", "Gefahrenlehre"
        };

        for (int i = 0; i < themen.Length; i++)
        {
            Fahrstunde vergangen = new Fahrstunde(luca, marco, golf,
                DateTimeOffset.Now.AddDays(i - themen.Length), 90);
            vergangen.Thema = themen[i];
            vergangen.Durchfuehren(30);
        }

        return schule;
    }
}
