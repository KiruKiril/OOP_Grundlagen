using ConsoleTables;

namespace Aufgabe2;

internal class Program
{
    static void Main(string[] args)
    {
        Werkzeugkiste kiste = new Werkzeugkiste();

        kiste.WerkzeugHinzufuegen(new Werkzeug("Schlagbohrmaschine", "Elektrowerkzeug", 189.90m));
        kiste.WerkzeugHinzufuegen(new Werkzeug("Gabelschluessel 13mm", "Handwerkzeug", 12.40m));
        kiste.WerkzeugHinzufuegen(new Werkzeug("Drehmomentschluessel", "Handwerkzeug", 74.50m));

        kiste.AlleAnzeigen();
    }
}
