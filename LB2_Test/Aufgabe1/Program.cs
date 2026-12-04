namespace Aufgabe1;

internal class Program
{
    static void Main(string[] args)
    {
        Geraet g1 = new Geraet();
        g1.Seriennummer = "SN-001";
        g1.Hersteller = "Bosch";
        g1.Baujahr = 2020;
        
        Console.WriteLine("Seriennummer: " + g1.Seriennummer);
        Console.WriteLine("Hersteller: " + g1.Hersteller);
        Console.WriteLine("Baujahr: " + g1.Baujahr);
        Console.WriteLine("AlterJahre: " + g1.AlterJahre);
    }
}
