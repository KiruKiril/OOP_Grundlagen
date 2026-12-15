namespace E2_Luca_Kiril.Fallbeispiel_Fahrschule;

internal static class Aufgabe1
{
    public static void Ausfuehren()
    {
        Console.WriteLine("=== Aufgabe 1: Generalisieren ===");

        Fahrschule schule = Beispieldaten.Fahrschule();
        Fahrlehrer marco = schule.SucheLehrerFuerKategorie("B");
        Fahrschueler luca = schule.SucheSchueler("Luca Rossi");

        // Das Arbeitsblatt verlangt je zwei Instanzen, darum hier die zweite
        // je Klasse. Beide setzen Name und Geburtsdatum ueber Person.
        Fahrlehrer sandra = new Fahrlehrer("Sandra Keller",
            new DateTimeOffset(1991, 9, 14, 0, 0, 0, TimeSpan.Zero), 9500,
            new List<string> { "B" });
        Fahrschueler nina = new Fahrschueler("Nina Huber",
            new DateTimeOffset(2005, 2, 8, 0, 0, 0, TimeSpan.Zero),
            "nina.huber@example.ch", false);

        Console.WriteLine($"{schule.Name}: vier Objekte, zwei Klassen, " +
                          $"beide erben von {typeof(Fahrlehrer).BaseType.Name}.");

        // Geerbte Mitglieder genutzt: Name und Geburtsdatum stehen in keiner
        // der beiden Unterklassen, abgefragt werden sie trotzdem auf ihnen.
        Console.WriteLine($"  Fahrlehrer: {marco.Name} ({marco.Geburtsdatum:dd.MM.yyyy}) " +
                          $"und {sandra.Name} ({sandra.Geburtsdatum:dd.MM.yyyy})");
        Console.WriteLine($"  Fahrschueler: {luca.Name} ({luca.Geburtsdatum:dd.MM.yyyy}) " +
                          $"und {nina.Name} ({nina.Geburtsdatum:dd.MM.yyyy})");

        Console.WriteLine($"Name ist deklariert in " +
                          $"{typeof(Fahrschueler).GetProperty("Name").DeclaringType.Name}, " +
                          $"Stundenansatz in " +
                          $"{typeof(Fahrlehrer).GetProperty("Stundenansatz").DeclaringType.Name}.");

        try
        {
            marco.Name = " ";
        }
        catch (ArgumentException fehler)
        {
            Console.WriteLine($"Die Prüfung steht nur noch einmal da: {fehler.Message}");
        }

        Console.WriteLine();
    }
}
