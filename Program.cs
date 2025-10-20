using BarcodeApp.Services;
using BarcodeApp.Utils;

namespace BarcodeApp;

internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("📦 Barcode Generator & Reader Application\n");

        string outputDir = FileHelper.GetOutputDirectory();
        var barcodeService = new BarcodeService(outputDir);

        while (true)
        {
            Console.WriteLine("\nChoose an option:");
            Console.WriteLine("1. Generate Barcode");
            Console.WriteLine("2. Read Barcode");
            Console.WriteLine("3. Exit");

            Console.Write("\nEnter choice: ");
            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Enter text to encode: ");
                    string content = Console.ReadLine() ?? "Empty";

                    Console.Write("Enter file name: ");
                    string fileName = Console.ReadLine() ?? "barcode";

                    string filePath = barcodeService.GenerateBarcode(content, fileName);
                    Console.WriteLine($"\n✅ Barcode saved at: {filePath}");
                    break;

                case "2":
                    Console.Write("Enter full file path of barcode to read: ");
                    string path = Console.ReadLine() ?? "";

                    try
                    {
                        string result = barcodeService.ReadBarcode(path);
                        Console.WriteLine($"📖 Decoded text: {result}");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"❌ Error: {ex.Message}");
                    }
                    break;

                case "3":
                    Console.WriteLine("👋 Exiting program...");
                    return;

                default:
                    Console.WriteLine("⚠ Invalid option, please try again.");
                    break;
            }
        }
    }
}