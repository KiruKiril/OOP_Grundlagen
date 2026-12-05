namespace Aufgabe1;

internal class Program
{
    static void Main(string[] args)
    {
        Aufgabe1Btest();

    }

    static void Aufgabe1Test()
    {
        Geraet g1 = new Geraet();
        g1.Seriennummer = "SN-001";
        g1.Hersteller = "Bosch";
        g1.Baujahr = 2020;

        Geraet g2 = new Geraet
        {
            Seriennummer = "SN-002",
            Hersteller = "Niagra",
            Baujahr = 2014
        };


        Console.WriteLine("Seriennummer: " + g1.Seriennummer);
        Console.WriteLine("Hersteller: " + g1.Hersteller);
        Console.WriteLine("Baujahr: " + g1.Baujahr);
        Console.WriteLine("AlterJahre: " + g1.AlterJahre);

        Console.WriteLine("Seriennummer: " + g2.Seriennummer);
        Console.WriteLine("Hersteller: " + g2.Hersteller);
        Console.WriteLine("Baujahr: " + g2.Baujahr);
        Console.WriteLine("AlterJahre: " + g2.AlterJahre);
    }

    static void Aufgabe1Btest()
    {
        Geraet g1 = new Geraet
        {
            Seriennummer = "SN-001",
            Hersteller = "Bosch",
            Baujahr = 2020
        };

        Geraet g2 = new Geraet
        {
            Seriennummer = "SN-002",
            Hersteller = "Niagra",
            Baujahr = 2014
        };

        Geraet g3 = new Geraet
        {
            Seriennummer = "SN-003",
            Hersteller = "Bosch",
            Baujahr = 2014
        };

        Lagerverwaltung lager = new Lagerverwaltung();
        lager.GeraetHinzufuegen(g1);
        lager.GeraetHinzufuegen(g2);
        lager.GeraetHinzufuegen(g3);

        Geraet gefunden1 = lager.GeraetSuchen("SN-003");
        Geraet gefunden4 = lager.GeraetSuchen("SN-099");
        int gefunden2 = lager.AnzahlProHersteller("Bosch");
        double gefunden3 = lager.DurchschnittsalterJahre();

        Console.WriteLine("ergebnis1: " + gefunden1.Baujahr);
        Console.WriteLine("ergebnis2: " + gefunden2);
        Console.WriteLine($"{gefunden3:F2}");


        Console.WriteLine(gefunden4 == null ? "nichts gefunden" : gefunden4.Seriennummer);
    }

}
