namespace E2_Luca_Kiril.Fallbeispiel_Fahrschule;

internal static class Aufgabe6
{
    public static void Ausfuehren()
    {
        Console.WriteLine("=== Aufgabe 6: Eine Schleife für alle ===");

        Fahrschule schule = Beispieldaten.Fahrschule();
        Fahrlehrer marco = schule.SucheLehrerFuerKategorie("B");

        // Warum das jetzt funktioniert (Arbeitsblatt: zwei bis drei Saetze):
        // Auto, Motorrad und Lastwagen sind alle ein Fahrzeug, darum nimmt
        // List<Fahrzeug> sie alle auf. Die Schleife kennt nur den Typ Fahrzeug
        // und ruft darauf Beschreibung() auf; weil die Methode virtual ist und
        // jede Unterklasse sie ueberschreibt, waehlt die Laufzeit die Fassung
        // des tatsaechlichen Objekts. Darum braucht es weder Typpruefung noch
        // Casting - die Entscheidung faellt am Objekt, nicht im Code.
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
