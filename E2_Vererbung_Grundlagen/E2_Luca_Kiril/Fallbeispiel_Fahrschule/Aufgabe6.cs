namespace E2_Luca_Kiril.Fallbeispiel_Fahrschule;

internal static class Aufgabe6
{
    public static void Ausfuehren()
    {
        Console.WriteLine("=== Aufgabe 6: Eine Schleife für alle ===");

        Fahrschule schule = Beispieldaten.Fahrschule();
        Fahrlehrer marco = schule.SucheLehrerFuerKategorie("B");

        // Eine Liste, eine Schleife, kein Casting und keine Typprüfung.
        foreach (Fahrzeug fahrzeug in schule.Fahrzeuge())
        {
            string lehrer = marco.KannKategorie(fahrzeug.Kategorie)
                ? $"{marco.Name} darf schulen"
                : $"{marco.Name} hat die Kategorie nicht";

            Console.WriteLine($"{fahrzeug.Beschreibung()} — {lehrer}");
        }

        Console.WriteLine();
    }
}
