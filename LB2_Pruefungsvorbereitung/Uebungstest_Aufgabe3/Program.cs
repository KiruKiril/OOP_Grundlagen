namespace Uebungstest_Aufgabe3;

internal class Program
{
    // Vorgegebenes Main() aus dem Uebungstest, Aufgabe 3. Darf nicht
    // veraendert werden.
    static void Main(string[] args)
    {
        Innendienst i1 = new Innendienst("P100", "Anna Muster", 4200.00m, 250.00m);
        Aussendienst a1 = new Aussendienst("P200", "Beat Meier", 3800.00m, 1200, 0.70m);

        i1.Anzeigen();
        Console.WriteLine($"Monatslohn: {i1.BerechneMonatslohn():F2} CHF");

        a1.Anzeigen();
        Console.WriteLine($"Monatslohn: {a1.BerechneMonatslohn():F2} CHF");
    }
}
