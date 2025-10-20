namespace BarcodeApp.Utils;

public static class FileHelper
{
    public static string GetOutputDirectory()
    {
        string folder = Path.Combine(Environment.CurrentDirectory, "GeneratedBarcodes");
        if (!Directory.Exists(folder))
            Directory.CreateDirectory(folder);
        return folder;
    }
}