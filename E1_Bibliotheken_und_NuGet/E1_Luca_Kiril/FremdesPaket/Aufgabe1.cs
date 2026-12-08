using Codecrete.SwissQRBill.Generator;

namespace E1_Luca_Kiril.FremdesPaket;

internal class Aufgabe1
{
    // Test-IBAN aus der Spezifikation der Schweizer QR-Rechnung, kein echtes Konto.
    // Es ist eine QR-IBAN (Institut-ID 31999), darum verlangt die Norm eine QR-Referenz.
    private const string TestIban = "CH4431999123000889012";

    // Zahlen aus unserem Fallbeispiel in G2: Marco Bianchi kostet 90 Franken pro
    // Stunde, eine Fahrstunde dauert 90 Minuten, macht 135 Franken pro Stunde.
    private const int AnzahlFahrstunden = 3;
    private const decimal PreisProFahrstunde = 135.00m;
    private const string Rechnungsnummer = "20260042";

    public static void Ausfuehren()
    {
        Console.WriteLine("=== Aufgabe 1: Fremdes NuGet-Paket nutzen ===");
        Console.WriteLine("Paket: Codecrete.SwissQRBill.Core 3.5.1 (MIT)\n");

        Bill rechnung = Rechnung();

        ValidationResult pruefung = QRBill.Validate(rechnung);

        if (!pruefung.IsValid)
        {
            Console.WriteLine("Die Rechnungsdaten sind noch nicht vollständig:");

            foreach (ValidationMessage meldung in pruefung.ValidationMessages)
            {
                Console.WriteLine($"  {meldung.Field}: {meldung.MessageKey}");
            }

            Console.WriteLine();
            return;
        }

        byte[] svg = QRBill.Generate(rechnung);
        string pfad = Path.Combine(AppContext.BaseDirectory, "qr-rechnung.svg");
        File.WriteAllBytes(pfad, svg);

        Console.WriteLine($"Rechnung von {rechnung.Creditor.Name} an {rechnung.Debtor.Name}");
        Console.WriteLine($"Betrag: {rechnung.Amount:N2} {rechnung.Currency}");
        Console.WriteLine($"QR-Referenz: {Payments.FormatQrReferenceNumber(rechnung.Reference)}");
        Console.WriteLine($"Konto: {Payments.FormatIban(rechnung.Account)}");
        Console.WriteLine($"\n{svg.Length} Bytes Einzahlungsschein geschrieben nach");
        Console.WriteLine(pfad);
        Console.WriteLine();
    }

    private static Bill Rechnung()
    {
        return new Bill
        {
            Account = TestIban,

            // Die Prüfziffer der 27-stelligen Referenz rechnet die Bibliothek dazu.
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
