using Codecrete.SwissQRBill.Generator;
using E1_Luca_Kiril.EigeneBibliothek;
using Fahrschule_Bibliothek;

namespace E1_Luca_Kiril.FremdesPaket;

internal class Aufgabe1
{
    // Test-IBAN aus der Spezifikation, kein echtes Konto. Als QR-IBAN verlangt sie eine Referenz.
    private const string TestIban = "CH4431999123000889012";

    private const int AnzahlFahrstunden = 3;
    private const string Rechnungsnummer = "20260042";

    public static void Ausfuehren()
    {
        Console.WriteLine("=== Aufgabe 1: Fremdes NuGet-Paket nutzen ===");

        Fahrschule schule = Beispieldaten.Fahrschule();
        Bill rechnung = Rechnung(schule, schule.Stundenplan()[0]);
        ValidationResult pruefung = QRBill.Validate(rechnung);

        if (!pruefung.IsValid)
        {
            Console.WriteLine("Unvollständige Rechnungsdaten: " +
                              string.Join(", ", pruefung.ValidationMessages.Select(m => m.Field)));
            return;
        }

        byte[] svg = QRBill.Generate(rechnung);
        string pfad = Path.Combine(AppContext.BaseDirectory, "qr-rechnung.svg");
        File.WriteAllBytes(pfad, svg);

        Console.WriteLine($"Rechnung an {rechnung.Debtor.Name} über {rechnung.Amount:N2} " +
                          $"{rechnung.Currency}, Referenz " +
                          $"{Payments.FormatQrReferenceNumber(rechnung.Reference)}");
        Console.WriteLine($"{svg.Length} Bytes Einzahlungsschein: {pfad}");
        Console.WriteLine();
    }

    private static Bill Rechnung(Fahrschule schule, Fahrstunde stunde)
    {
        return new Bill
        {
            Account = TestIban,

            Reference = Payments.CreateQRReference(Rechnungsnummer),

            Creditor = new Address
            {
                Name = schule.Name,
                Street = "Bahnhofstrasse",
                HouseNo = "12",
                PostalCode = "8001",
                Town = "Zürich",
                CountryCode = "CH"
            },

            // Betrag und Dauer rechnet die eigene Bibliothek, nichts davon ist hier notiert.
            Amount = AnzahlFahrstunden * stunde.Kosten() / 100m,
            Currency = "CHF",

            Debtor = new Address
            {
                Name = stunde.Schueler.Name,
                Street = "Seestrasse",
                HouseNo = "44",
                PostalCode = "8700",
                Town = "Küsnacht",
                CountryCode = "CH"
            },

            UnstructuredMessage = $"{AnzahlFahrstunden} Fahrstunden à {stunde.DauerMinuten} " +
                                  $"Minuten, Rechnung {Rechnungsnummer}",

            Format = new BillFormat
            {
                Language = Language.DE,
                GraphicsFormat = GraphicsFormat.SVG,
                OutputSize = OutputSize.QrBillOnly
            }
        };
    }
}
