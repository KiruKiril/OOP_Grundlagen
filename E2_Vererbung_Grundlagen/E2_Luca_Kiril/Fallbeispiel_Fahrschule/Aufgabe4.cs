using System.Reflection;

namespace E2_Luca_Kiril.Fallbeispiel_Fahrschule;

internal static class Aufgabe4
{
    public static void Ausfuehren()
    {
        Console.WriteLine("=== Aufgabe 4: protected ===");

        Fahrschueler luca = Beispieldaten.Fahrschule().SucheSchueler("Luca Rossi");

        // luca.BerechneAlter();   <- einmal ausprobiert, der Compiler meldet CS0122:
        //                            'Person.BerechneAlter()' is inaccessible due to its
        //                            protection level.
        Console.WriteLine($"{luca.Name} ist {luca.Alter} Jahre alt. Gerechnet hat das " +
                          $"BerechneAlter in Person, aufgerufen von der Eigenschaft Alter.");

        MethodInfo rechner = typeof(Person).GetMethod("BerechneAlter",
            BindingFlags.Instance | BindingFlags.NonPublic);
        Console.WriteLine($"Die Methode ist protected (IsFamily = {rechner.IsFamily}): " +
                          "in der Unterklasse sichtbar, von aussen auf einer Instanz nicht.");
        Console.WriteLine();
    }
}
