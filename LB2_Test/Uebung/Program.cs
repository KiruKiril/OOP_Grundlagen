namespace Uebung;

internal class Program
{
    static void Main(string[] args)
    {
        Lizenz lizenz = new Lizenz()
        {
            Lizenznummer = "LIC-2026-0417",
            Produkt = "Datenbank Server Enterprise",
            AnzahlPlaetze = 37,
            PreisProPlatzMonat = 18.90m
        };
        
        Console.WriteLine($"Jahreskosten: {lizenz.Jahreskosten:F2} CHF");
        //lizenz.AnzahlPlaetze = 0;
        
    }
    

}
