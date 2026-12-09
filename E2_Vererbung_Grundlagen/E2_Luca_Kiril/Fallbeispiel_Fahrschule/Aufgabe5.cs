namespace E2_Luca_Kiril.Fallbeispiel_Fahrschule;

internal static class Aufgabe5
{
    public static void Ausfuehren()
    {
        Console.WriteLine("=== Aufgabe 5: Eigene Vererbungshierarchie ===");

        List<Fahrzeug> fahrzeuge = Beispieldaten.Fahrschule().Fahrzeuge();

        foreach (Fahrzeug fahrzeug in fahrzeuge)
        {
            Console.WriteLine(fahrzeug.Beschreibung());
        }

        Fahrzeug golf = fahrzeuge[0];
        int vorher = golf.KilometerStand;
        golf.KilometerFahren(30);

        Console.WriteLine($"\n{golf.Bezeichnung} nach 30 km: {vorher} wird " +
                          $"{golf.KilometerStand}.");
        Console.WriteLine($"Beschreibung ist überschreibbar " +
                          $"({typeof(Fahrzeug).GetMethod("Beschreibung").IsVirtual}), " +
                          $"KilometerFahren nicht " +
                          $"({typeof(Fahrzeug).GetMethod("KilometerFahren").IsVirtual}): " +
                          "diese Regel soll keine Unterklasse umschreiben.");
        Console.WriteLine($"Lastwagen ist sealed ({typeof(Lastwagen).IsSealed}), " +
                          "davon leitet niemand mehr ab.");
        Console.WriteLine();
    }
}
