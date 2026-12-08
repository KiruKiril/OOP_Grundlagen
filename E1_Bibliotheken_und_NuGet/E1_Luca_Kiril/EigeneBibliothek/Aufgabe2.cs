using System.Reflection;
using Fahrschule_Bibliothek;

namespace E1_Luca_Kiril.EigeneBibliothek;

internal class Aufgabe2
{
    public static void Ausfuehren()
    {
        Console.WriteLine("=== Aufgabe 2: Eigene Bibliothek über Projektreferenz ===");

        // Alle folgenden Typen stammen aus dem Bibliotheksprojekt.
        Fahrschule schule = Beispieldaten.Fahrschule();
        Fahrschueler luca = schule.SucheSchueler("Luca Rossi");

        Console.WriteLine($"{schule.Name}: {schule.AnzahlSchueler} Schüler, " +
                          $"{schule.Stundenplan().Count} geplante Fahrstunden");
        Console.WriteLine($"{luca.Name} hat {luca.AnzahlAbsolvierterStunden} Fahrstunden " +
                          $"absolviert, prüfungsreif: {(luca.IstPruefungsreif ? "ja" : "nein")}");

        Fahrstunde naechste = schule.Stundenplan()[0];
        Console.WriteLine($"Nächste Stunde: {naechste.Thema}, {naechste.DauerMinuten} Minuten " +
                          $"für {Geld.AlsText(naechste.Kosten())}");

        Assembly bibliothek = typeof(Fahrschule).Assembly;
        Assembly programm = Assembly.GetExecutingAssembly();

        Console.WriteLine($"\nDer Typ Fahrschule liegt in: {bibliothek.GetName().Name}.dll");
        Console.WriteLine($"Dieses Programm liegt in:    {programm.GetName().Name}.dll");
        Console.WriteLine($"Einstiegspunkt der Bibliothek: {Einstiegspunkt(bibliothek)}");
        Console.WriteLine($"Einstiegspunkt des Programms:  {Einstiegspunkt(programm)}");
        Console.WriteLine();
    }

    private static string Einstiegspunkt(Assembly assembly)
    {
        MethodInfo start = assembly.EntryPoint;

        if (start == null)
        {
            return "keiner, die DLL ist nicht startbar";
        }

        return $"{start.DeclaringType.Name}.{start.Name}";
    }
}
