namespace E2_Luca_Kiril.Fallbeispiel_Fahrschule;

internal static class Beispieldaten
{
    public static Fahrschule Fahrschule()
    {
        Fahrlehrer marco = new Fahrlehrer("Marco Bianchi",
            new DateTimeOffset(1984, 3, 2, 0, 0, 0, TimeSpan.Zero), 9000,
            new List<string> { "B", "A" });
        Fahrschueler luca = new Fahrschueler("Luca Rossi",
            new DateTimeOffset(2006, 6, 21, 0, 0, 0, TimeSpan.Zero),
            "luca.rossi@example.ch", true);

        Fahrschule schule = new Fahrschule("Fahrschule Drive Easy");
        schule.LehrerAnstellen(marco);
        schule.SchuelerAufnehmen(luca);

        schule.FahrzeugAufnehmen(new Auto("VW", "Golf", "ZH 123 456", 48200, 5));
        schule.FahrzeugAufnehmen(new Motorrad("Yamaha", "MT-07", "ZH 234 567", 12400, 689));
        schule.FahrzeugAufnehmen(new Lastwagen("MAN", "TGL", "ZH 345 678", 96500, 7500));

        return schule;
    }
}
