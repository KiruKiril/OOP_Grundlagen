namespace E2_Luca_Kiril.Fallbeispiel_Fahrschule;

internal static class Aufgabe2
{
    public static void Ausfuehren()
    {
        Console.WriteLine("=== Aufgabe 2: Konstruktor mit base ===");

        Fahrschueler luca = new Fahrschueler("Luca Rossi",
            new DateTimeOffset(2006, 6, 21, 0, 0, 0, TimeSpan.Zero),
            "luca.rossi@example.ch", true);
        Fahrlehrer marco = new Fahrlehrer("Marco Bianchi",
            new DateTimeOffset(1984, 3, 2, 0, 0, 0, TimeSpan.Zero), 9000,
            new List<string> { "B", "A" });

        Console.WriteLine($"{luca.Name}, geboren am {luca.Geburtsdatum:dd.MM.yyyy}, " +
                          $"{luca.Email}, Lernfahrausweis: {luca.HatLernfahrausweis}");
        Console.WriteLine($"{marco.Name}, geboren am {marco.Geburtsdatum:dd.MM.yyyy}, " +
                          $"{Geld.AlsText(marco.Stundenansatz)} pro Stunde");
        Console.WriteLine("Name und Geburtsdatum setzt in beiden Fällen der Konstruktor von " +
                          "Person, aufgerufen mit base(...). Der Rest bleibt in der Unterklasse.");
        Console.WriteLine();
    }
}
