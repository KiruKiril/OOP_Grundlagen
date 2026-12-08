using System.Text;

namespace E1_Luca_Kiril;

internal class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;

        bool weiter = true;

        while (weiter)
        {
            MenueAnzeigen();

            string eingabe = Console.ReadLine();
            Console.WriteLine();

            switch (eingabe)
            {
                case "1":
                    FremdesPaket.Aufgabe1.Ausfuehren();
                    break;
                case "2":
                    EigeneBibliothek.Aufgabe2.Ausfuehren();
                    break;
                case "0":
                    weiter = false;
                    break;
                default:
                    Console.WriteLine("Unbekannte Eingabe.\n");
                    break;
            }

            if (weiter)
            {
                Warten();
            }
        }
    }

    private static void MenueAnzeigen()
    {
        Console.WriteLine("Arbeitsblatt E1 - Bibliotheken erstellen & nutzen (NuGet)");
        Console.WriteLine("--------------------------------------------------------");
        Console.WriteLine("1  Fremdes NuGet-Paket nutzen");
        Console.WriteLine("2  Eigene Bibliothek über Projektreferenz");
        Console.WriteLine("0  Beenden");
        Console.Write("\nAuswahl: ");
    }

    private static void Warten()
    {
        Console.WriteLine("Weiter mit einer beliebigen Taste.");

        if (!Console.IsInputRedirected)
        {
            Console.ReadKey(true);
        }

        Console.WriteLine();
    }
}
