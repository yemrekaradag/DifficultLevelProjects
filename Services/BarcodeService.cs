using ZXing;
using ZXing.Common;
using System.Drawing;
using System.Drawing.Imaging;

namespace BarcodeApp.Services;

public class BarcodeService
{
    private readonly string _outputDir;

    public BarcodeService(string outputDir)
    {
        _outputDir = outputDir;

        if (!Directory.Exists(_outputDir))
            Directory.CreateDirectory(_outputDir);
    }

    public string GenerateBarcode(string content, string fileName)
    {
        content = NormalizeContent(content);

        string basePath = Path.Combine(_outputDir, fileName);
        string filePath = $"{basePath}.png";
        int counter = 1;

        while (File.Exists(filePath))
        {
            filePath = $"{basePath}_{counter}.png";
            counter++;
        }

        var writer = new BarcodeWriterPixelData
        {
            Format = BarcodeFormat.CODE_128,
            Options = new EncodingOptions
            {
                Height = 100,
                Width = 300,
                Margin = 10
            }
        };

        var pixelData = writer.Write(content);
        using var bitmap = new Bitmap(pixelData.Width, pixelData.Height, PixelFormat.Format32bppArgb);

        var bitmapData = bitmap.LockBits(new Rectangle(0, 0, pixelData.Width, pixelData.Height),
                                         ImageLockMode.WriteOnly,
                                         PixelFormat.Format32bppArgb);

        try
        {
            System.Runtime.InteropServices.Marshal.Copy(pixelData.Pixels, 0, bitmapData.Scan0, pixelData.Pixels.Length);
        }
        finally
        {
            bitmap.UnlockBits(bitmapData);
        }

        bitmap.Save(filePath, ImageFormat.Png);
        return filePath;
    }

    public string ReadBarcode(string filePath)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException("Barcode file not found.");

        using var bitmap = (Bitmap)Image.FromFile(filePath);

        var reader = new BarcodeReader<Bitmap>(bmp =>
        {
            var rect = new Rectangle(0, 0, bmp.Width, bmp.Height);
            var data = bmp.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);

            try
            {
                int length = Math.Abs(data.Stride) * bmp.Height;
                byte[] pixels = new byte[length];
                System.Runtime.InteropServices.Marshal.Copy(data.Scan0, pixels, 0, length);

                return new RGBLuminanceSource(pixels, bmp.Width, bmp.Height, RGBLuminanceSource.BitmapFormat.BGRA32);
            }
            finally
            {
                bmp.UnlockBits(data);
            }
        });

        var result = reader.Decode(bitmap);
        return result?.Text ?? "No barcode detected.";
    }

    private string NormalizeContent(string input)
    {
        string normalized = input
            .Replace('ç', 'c')
            .Replace('Ç', 'C')
            .Replace('ğ', 'g')
            .Replace('Ğ', 'G')
            .Replace('ı', 'i')
            .Replace('İ', 'I')
            .Replace('ö', 'o')
            .Replace('Ö', 'O')
            .Replace('ş', 's')
            .Replace('Ş', 'S')
            .Replace('ü', 'u')
            .Replace('Ü', 'U');

        return normalized;
    }
}