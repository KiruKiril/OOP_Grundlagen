namespace E2_Luca_Kiril.Fallbeispiel_Fahrschule;

internal static class Aufgabe1
{
    public static void Ausfuehren()
    {
        Console.WriteLine("=== Aufgabe 1: Generalisieren ===");

        Fahrschule schule = Beispieldaten.Fahrschule();
        Fahrlehrer marco = schule.SucheLehrerFuerKategorie("B");
        Fahrschueler luca = schule.SucheSchueler("Luca Rossi");

        Console.WriteLine($"{schule.Name}: {marco.Name} und {luca.Name} sind beide eine " +
                          $"{typeof(Fahrlehrer).BaseType.Name}.");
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
