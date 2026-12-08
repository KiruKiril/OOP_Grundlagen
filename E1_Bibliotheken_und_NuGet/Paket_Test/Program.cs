using System.Reflection;
using System.Text;
using Fahrschule_Bibliothek;

namespace Paket_Test;

internal class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;

        Console.WriteLine("=== Aufgabe 3: Eigenes NuGet-Paket aus lokaler Quelle ===");

        // Dieses Projekt kennt die Bibliothek nur als Paket, es gibt keine Projektreferenz.
        Fahrlehrer marco = new Fahrlehrer("Marco Bianchi", 9000, new List<string> { "B" });
        Fahrschueler luca = new Fahrschueler("Luca Rossi",
            new DateTimeOffset(2006, 6, 21, 0, 0, 0, TimeSpan.Zero));
        Fahrzeug golf = new Fahrzeug("VW", "Golf", "ZH 123 456", 48200);
        Fahrstunde stunde = new Fahrstunde(luca, marco, golf, DateTimeOffset.Now, 90);

        Console.WriteLine($"{stunde.DauerMinuten} Minuten bei {marco.Name} " +
                          $"kosten {Geld.AlsText(stunde.Kosten())}");

        Assembly bibliothek = typeof(Fahrschule).Assembly;
        Console.WriteLine($"\nBibliothek: {bibliothek.GetName().Name} " +
                          $"Version {bibliothek.GetName().Version}");
        Console.WriteLine($"Geladen aus: {bibliothek.Location}");
    }
}
