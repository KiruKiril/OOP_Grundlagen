using System.Text;
using E2_Luca_Kiril.Fallbeispiel_Fahrschule;

namespace E2_Luca_Kiril;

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
                    Aufgabe1.Ausfuehren();
                    break;
                case "2":
                    Aufgabe2.Ausfuehren();
                    break;
                case "3":
                    Konto.Aufgabe3.Ausfuehren();
                    break;
                case "4":
                    Aufgabe4.Ausfuehren();
                    break;
                case "5":
                    Aufgabe5.Ausfuehren();
                    break;
                case "6":
                    Aufgabe6.Ausfuehren();
                    break;
                case "7":
                    FrageP14.FrageAusP14.Ausfuehren();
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
        Console.WriteLine("Arbeitsblatt E2 - Vererbung (Grundlagen)");
        Console.WriteLine("----------------------------------------");
        Console.WriteLine("1  Generalisieren");
        Console.WriteLine("2  Konstruktor mit base");
        Console.WriteLine("3  Saubere Vererbung von Grund auf");
        Console.WriteLine("4  protected nutzen");
        Console.WriteLine("5  Eigene Vererbungshierarchie");
        Console.WriteLine("6  Eine Schleife für alle");
        Console.WriteLine("7  Unsere Frage aus P1.4");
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
