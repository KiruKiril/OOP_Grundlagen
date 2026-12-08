using System.Reflection;
using Fahrschule_Bibliothek;

namespace E1_Luca_Kiril.EigeneBibliothek;

internal class Aufgabe2
{
    public static void Ausfuehren()
    {
        Console.WriteLine("=== Aufgabe 2: Eigene Bibliothek über Projektreferenz ===");

        Fahrschule schule = Beispieldaten.Fahrschule();
        Fahrschueler luca = schule.SucheSchueler("Luca Rossi");

        Console.WriteLine($"{schule.Name}, Schüler: {schule.AnzahlSchueler}, " +
                          $"geplante Fahrstunden: {schule.Stundenplan().Count}");
        Console.WriteLine($"{luca.Name} hat {luca.AnzahlAbsolvierterStunden} Fahrstunden " +
                          $"absolviert, prüfungsreif: {(luca.IstPruefungsreif ? "ja" : "nein")}");

        Fahrstunde naechste = schule.Stundenplan()[0];
        Console.WriteLine($"Nächste Stunde: {naechste.Thema}, {naechste.DauerMinuten} Minuten " +
                          $"für {Geld.AlsText(naechste.Kosten())}");

        Assembly bibliothek = typeof(Fahrschule).Assembly;
        Assembly programm = Assembly.GetExecutingAssembly();

        string einstieg = bibliothek.EntryPoint == null
            ? "keinen Einstiegspunkt, darum ist sie nicht startbar"
            : $"{bibliothek.EntryPoint.Name} als Einstiegspunkt";

        Console.WriteLine($"\nFahrschule stammt aus {bibliothek.GetName().Name}.dll, " +
                          $"nicht aus {programm.GetName().Name}.dll");
        Console.WriteLine($"Diese Bibliothek hat {einstieg}.");
        Console.WriteLine();
    }
}
