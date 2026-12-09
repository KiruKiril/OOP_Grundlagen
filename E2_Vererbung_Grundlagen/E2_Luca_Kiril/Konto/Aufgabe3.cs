namespace E2_Luca_Kiril.Konto;

internal static class Aufgabe3
{
    public static void Ausfuehren()
    {
        Console.WriteLine("=== Aufgabe 3: Saubere Vererbung von Grund auf ===");

        Bankkonto privatkonto = new Bankkonto("CH00 0000 0000 0000 1234", "Luca Rossi", 120000);
        Sparkonto sparkonto = new Sparkonto("CH00 0000 0000 0000 5678", "Luca Rossi", 500000, 1.25m);

        privatkonto.Einzahlen(25000);
        privatkonto.Abheben(5000);
        int zins = sparkonto.ZinsGutschreiben();

        Console.WriteLine($"Privatkonto {privatkonto.Nummer} von {privatkonto.Inhaber}: "
                          + Geld.AlsText(privatkonto.Saldo));
        Console.WriteLine($"Sparkonto {sparkonto.Nummer}: {Geld.AlsText(sparkonto.Saldo)}, " +
                          $"davon {Geld.AlsText(zins)} Zins zu {sparkonto.Zinssatz} Prozent");

        try
        {
            sparkonto.Abheben(0);
        }
        catch (ArgumentOutOfRangeException fehler)
        {
            Console.WriteLine($"Geerbte Prüfung greift auch im Sparkonto: " +
                              $"{fehler.Message}");
        }

        Console.WriteLine();
    }
}
