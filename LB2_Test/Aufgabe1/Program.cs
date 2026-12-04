namespace Aufgabe1;

internal class Program
{
    static void Main(string[] args)
    {
        aufgabe1test();
    }

    static void aufgabe1test()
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
}
