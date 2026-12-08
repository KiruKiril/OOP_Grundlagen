using Codecrete.SwissQRBill.Generator;

namespace E1_Luca_Kiril.FremdesPaket;

internal class Aufgabe1
{
    // Test-IBAN aus der Spezifikation der Schweizer QR-Rechnung, kein echtes Konto.
    private const string TestIban = "CH4431999123000889012";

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

        Console.WriteLine($"QR-Rechnung über {rechnung.Amount:N2} {rechnung.Currency} erstellt.");
        Console.WriteLine($"{svg.Length} Bytes geschrieben nach {pfad}");
        Console.WriteLine();
    }

    private static Bill Rechnung()
    {
        return new Bill
        {
            Account = TestIban,

            // Diese Test-IBAN ist eine QR-IBAN (IID 31999), darum verlangt die Norm
            // zwingend eine QR-Referenz.
            // TODO: entweder Reference mit Payments.CreateQRReference("...") setzen
            //       (bis 26 Ziffern, die Prüfziffer rechnet die Bibliothek dazu),
            //       oder eine normale IBAN nehmen, dann ist die Referenz freiwillig.

            // TODO: Rechnungssteller ergänzen (Name, Street, HouseNo, PostalCode, Town, CountryCode)
            Creditor = new Address
            {
                Name = "",
                CountryCode = "CH"
            },

            // TODO: Betrag der Rechnung setzen
            Amount = 0m,
            Currency = "CHF",

            // TODO: Rechnungsempfänger ergänzen
            Debtor = new Address
            {
                Name = "",
                CountryCode = "CH"
            },

            // TODO: Zahlungszweck ergänzen
            UnstructuredMessage = "",

            Format = new BillFormat
            {
                Language = Language.DE,
                GraphicsFormat = GraphicsFormat.SVG,
                OutputSize = OutputSize.QrBillOnly
            }
        };
    }
}
