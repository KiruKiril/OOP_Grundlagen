using Codecrete.SwissQRBill.Generator;

namespace E1_Luca_Kiril.FremdesPaket;

internal class Aufgabe1
{
    // Test-IBAN aus der Spezifikation, kein echtes Konto. Als QR-IBAN verlangt sie eine Referenz.
    private const string TestIban = "CH4431999123000889012";

    // 90 Franken pro Stunde aus G2, eine Fahrstunde dauert 90 Minuten.
    private const int AnzahlFahrstunden = 3;
    private const decimal PreisProFahrstunde = 135.00m;
    private const string Rechnungsnummer = "20260042";

    public static void Ausfuehren()
    {
        Console.WriteLine("=== Aufgabe 1: Fremdes NuGet-Paket nutzen ===");

        Bill rechnung = Rechnung();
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

    private static Bill Rechnung()
    {
        return new Bill
        {
            Account = TestIban,

            Reference = Payments.CreateQRReference(Rechnungsnummer),

            Creditor = new Address
            {
                Name = "Fahrschule Drive Easy",
                Street = "Bahnhofstrasse",
                HouseNo = "12",
                PostalCode = "8001",
                Town = "Zürich",
                CountryCode = "CH"
            },

            Amount = AnzahlFahrstunden * PreisProFahrstunde,
            Currency = "CHF",

            Debtor = new Address
            {
                Name = "Luca Rossi",
                Street = "Seestrasse",
                HouseNo = "44",
                PostalCode = "8700",
                Town = "Küsnacht",
                CountryCode = "CH"
            },

            UnstructuredMessage = $"{AnzahlFahrstunden} Fahrstunden à 90 Minuten, " +
                                  $"Rechnung {Rechnungsnummer}",

            Format = new BillFormat
            {
                Language = Language.DE,
                GraphicsFormat = GraphicsFormat.SVG,
                OutputSize = OutputSize.QrBillOnly
            }
        };
    }
}
