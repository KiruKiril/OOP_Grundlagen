namespace E2_Luca_Kiril.FrageP14;

internal static class FrageAusP14
{
    public static void Ausfuehren()
    {
        Console.WriteLine("=== Unsere Frage aus P1.4 ===");
        Console.WriteLine("Was gilt, wenn die Unterklasse eine Methode neu schreibt, " +
                          "die nicht virtual ist?");

        Sondergebuehr sondergebuehr = new Sondergebuehr();
        Gebuehr alsBasisklasse = sondergebuehr;

        Console.WriteLine($"\nDasselbe Objekt, als Sondergebuehr deklariert: " +
                          $"{sondergebuehr.Beschreibung()}");
        Console.WriteLine($"Dasselbe Objekt, als Gebuehr deklariert:        " +
                          $"{alsBasisklasse.Beschreibung()}");
        Console.WriteLine("\nEs gibt also keinen Fehler, sondern zwei Methoden nebeneinander. " +
                          "Welche läuft, entscheidet der deklarierte Typ, nicht das Objekt.");
        Console.WriteLine();
    }
}
